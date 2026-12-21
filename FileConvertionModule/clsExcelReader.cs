using ClosedXML.Excel;
using FileConvertionModule.Objects;
using FileConvertionModule.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FileConvertionModule
{
    partial class clsExcelReader
    {
        static double? ReadNumber(IXLCell cell)
        {
            if (cell.IsEmpty()) return null;
            if (cell.DataType == XLDataType.Number) return cell.GetDouble();
            // fallback: try parse text
            return double.TryParse(cell.GetString().Trim(),
                NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : (double?)null;
        }
        public static List<Student> ReadSheet(string filePath, string sheetName)
        {
            try {
                var results = new List<Student>();

                using var workbook = new XLWorkbook(filePath);
                var ws = workbook.Worksheet(sheetName);

                var headerRow = ws.CellsUsed()
                    .FirstOrDefault(c =>
                    {
                        var text = ArabicFontsHelper.NormalizeArabic(c.GetString());
                        return text == "matricule"
                            || text == ArabicFontsHelper.NormalizeArabic("رقم التعريف");
                    })?
                    .Address.RowNumber
                    ?? throw new InvalidOperationException("Header not found");

                // Data starts after the Arabic header row (headerRow + 2)
                var lastRow = ws.LastRowUsed()?.RowNumber() ?? headerRow;

                for (int row = headerRow + 2; row <= lastRow; row++)
                {
                    var matricule = ws.Cell(row, 1).GetString().Trim();
                    if (string.IsNullOrEmpty(matricule)) continue;

                    results.Add(new Student
                    {
                        Matricule = matricule,
                        Nom = ws.Cell(row, 2).GetString().Trim(),
                        Prenom = ws.Cell(row, 3).GetString().Trim(),
                        DateNaissance = ws.Cell(row, 4).GetString().Trim(),
                        NoteActivites = ReadNumber(ws.Cell(row, 5)),
                        NoteDevoir = ReadNumber(ws.Cell(row, 6)),
                        NoteExamen = ReadNumber(ws.Cell(row, 7)),
                        Observation = ws.Cell(row, 8).GetString().Trim()
                    });
                }

                return results;
            }
            catch (Exception e)
            {
                return null;
            }
        }


    }
}
   
