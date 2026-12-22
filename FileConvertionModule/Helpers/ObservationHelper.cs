using System;
using System.Collections.Generic;
using System.Text;

namespace FileConvertionModule.Helpers
{
    public class ObservationHelper
    {
        public  Dictionary<int, string> ObservationTool = new Dictionary<int, string>();

        private void _IntializeHelper()
        {
            ObservationTool.Add(7, "نتائج ضعيفة جداً");
            ObservationTool.Add(10, "دون المتوسط");
            ObservationTool.Add(12, "متوسط");
            ObservationTool.Add(14, "حسن");
            ObservationTool.Add(16, "جيد");
            ObservationTool.Add(18, "جيد جداً");
            ObservationTool.Add(20, "ممتاز");

        }
        public ObservationHelper()
        {
            _IntializeHelper();
        }

        public  string MakeObservation(double TestMark , double ExamMark , double ActivitesMark)
        {
            double Avg = Math.Floor((TestMark + ExamMark + ActivitesMark) / 3);
            foreach (var item in ObservationTool)
                        {
                        if (Avg < item.Key)
                        {
                    return item.Value;
                        }

                     }
            return "ممتاز";
        }
    }
}
