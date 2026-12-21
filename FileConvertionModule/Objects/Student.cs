using System;
using System.Collections.Generic;
using System.Text;

namespace FileConvertionModule.Objects
{
    public class Student
    {
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string DateNaissance { get; set; }
        public double? NoteActivites { get; set; }
        public double? NoteDevoir { get; set; }
        public double? NoteExamen { get; set; }
        public string Observation { get; set; }


        public Student()
        {
            

        }
    }
}