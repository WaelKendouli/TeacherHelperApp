using DataModules.Data;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileConvertionModule.Modules
{
    public class MetaDataModule
    {
        public static bool UpdateMetaData(EductionalMetaDatum NewData)
        {
            var context = DbContextTools.OpenDbContetx();
            try
            {
                var MetaData = context.EductionalMetaData.OrderByDescending(x => x.Id).FirstOrDefault();
                if (MetaData == null)
                    throw new Exception("Meta data object is null");

                
                MetaData.InstutionName = NewData.InstutionName;
                MetaData.Semester = NewData.Semester;
                MetaData.Subject = NewData.Subject;
                MetaData.Wilaya = NewData.Wilaya;
                MetaData.Year = NewData.Year;
                return context.SaveChanges() > 0;
            }
            catch (Exception e)
            {
                return false;
            }
            finally {
                DbContextTools.CloseDbContext(context);
            }
        }

        public static EductionalMetaDatum GetEduationalMetaData()
        {
            var context = DbContextTools.OpenDbContetx();
            try
            {
                var MetaData = context.EductionalMetaData.OrderByDescending(x => x.Id).FirstOrDefault();
                if (MetaData == null)
                    throw new Exception("Meta data object is null");
                return MetaData;
            }
            catch (Exception e)
            {
                return null;
            }
            finally
            {
                DbContextTools.CloseDbContext(context);
            }
        }

    }
}
