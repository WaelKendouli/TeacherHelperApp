using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileConvertionModule.Modules
{
    public class ClassModule
    {
        public static List<string> GetAllClasesNames()
        {
            var contx = DbContextTools.OpenDbContetx();
            try
            {
                List<string> list = contx.Classes.Select(c => c.ClassName).AsNoTracking().ToList();
                if (list == null)
                   {
                    return null;   
                   }
                return list;
            }
            catch (Exception e)
            {
                return null;
            }
            finally {
                DbContextTools.CloseDbContext(contx);
            }
        }
    }
}
