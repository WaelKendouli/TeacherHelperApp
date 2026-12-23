using DataModules.Data;
using FileConvertionModule.Objects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace FileConvertionModule.Modules
{
    public class StudentModule
    {
        public static bool InsertStudentToClass(
    List<FileConvertionModule.Objects.obj_Student> students,
    string className,
    string level = "")
        {
            if (students is null || students.Count == 0)
                return false;

            using var dbContext = DbContextTools.OpenDbContetx();
            using var transaction = dbContext.Database.BeginTransaction();

            try
            {
                var targetClass = dbContext.Classes
                    .FirstOrDefault(c => c.ClassName == className);

                if (targetClass is null)
                {
                    targetClass = new Class
                    {
                        ClassName = className,
                        Level = level
                    };
                    dbContext.Classes.Add(targetClass);
                    dbContext.SaveChanges(); // populates auto-incremented targetClass.Id
                }

                foreach (var item in students)
                {
                    DateTime.TryParse(
        item.DateNaissance,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateTime birthDate);

                    var newStudent = new DataModules.Data.Student
                    {
                        IdentificationNumber = item.Matricule,
                        FirstName = item.Prenom,
                        LastName = item.Nom,
                        ExamMark = item.NoteExamen ?? 0,
                        TestMark = item.NoteDevoir ?? 0,
                        DateOfBirth = birthDate,
                        Estimates = item.Observation,
                        ClassId = targetClass.Id,
                        ActivityEvaluationAvg = item.NoteActivites ?? 0
                    };

                    dbContext.Students.Add(newStudent);
                }

                dbContext.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                try { transaction.Rollback(); } catch { /* ignore rollback errors */ }
                return false;
            }
        }

        public static List<Student> GetListOfStudnetsByClassName(string className)
        {
            using var dbContext = DbContextTools.OpenDbContetx();
            
            try
            {
                if (string.IsNullOrEmpty(className))
                 {
                    throw new Exception("class name shouldn't be null");                
                 }


                var queryResult = dbContext.Students.Where(s => s.Class.ClassName == className).ToList();
                if (queryResult == null)
                  {
                    throw new Exception("Retriving student failed");                  
                  }
                return queryResult;
            }
            catch (Exception e)
            {
                return null;
            }
            finally {
                DbContextTools.CloseDbContext(dbContext);
            }
        }

    }


}
