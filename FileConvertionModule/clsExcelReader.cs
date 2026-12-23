using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using FileConvertionModule.Helpers;
using FileConvertionModule.Objects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FileConvertionModule
{
    public class clsExcelReader
    {
        static double? ReadNumber(IXLCell cell)
        {
            if (cell.IsEmpty()) return null;
            if (cell.DataType == XLDataType.Number) return cell.GetDouble();
            // fallback: try parse text
            return double.TryParse(cell.GetString().Trim(),
                NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : (double?)null;
        }
        public static List<string> GetSheetNames(string fileName)
        {
            using (XLWorkbook wb = new XLWorkbook(fileName))
            {
                return wb.Worksheets.Where(ws => ws.Name != "Worksheet").Select(ws => ws.Name).ToList();
            }
        }

        public static List<obj_Student> ReadSheet(string path , string sheetName)
        {
            try
            {
                using (XLWorkbook wb = new XLWorkbook(path))
                {
                    IXLWorksheet ws = wb.Worksheet(sheetName);
                    List<obj_Student> results = new List<obj_Student>();
                    // Skip empty/template tabs if needed, or check for the header row
                    var headerCell = ws.CellsUsed().FirstOrDefault(c =>
                    {
                        var text = ArabicFontsHelper.NormalizeArabic(c.GetString());
                        return text == "matricule"
                            || text == ArabicFontsHelper.NormalizeArabic("رقم التعريف");
                    });

                    if (headerCell == null) return null;

                    int headerRow = headerCell.Address.RowNumber;
                    int lastRow = ws.LastRowUsed()?.RowNumber() ?? headerRow;

                    for (int row = headerRow + 2; row <= lastRow; row++)
                    {
                        var matricule = ws.Cell(row, 1).GetString().Trim();
                        if (string.IsNullOrEmpty(matricule)) continue;

                        results.Add(new obj_Student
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
                
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public static List<obj_Student> ReadAllSheetsInExcelFile(string filePath)
        {
            try {
                var results = new List<obj_Student>();
                using var workbook = new XLWorkbook(filePath);

                foreach (var ws in workbook.Worksheets)
                {
                    // Skip empty/template tabs if needed, or check for the header row
                    var headerCell = ws.CellsUsed().FirstOrDefault(c =>
                    {
                        var text = ArabicFontsHelper.NormalizeArabic(c.GetString());
                        return text == "matricule"
                            || text == ArabicFontsHelper.NormalizeArabic("رقم التعريف");
                    });

                    if (headerCell == null) continue;

                    int headerRow = headerCell.Address.RowNumber;
                    int lastRow = ws.LastRowUsed()?.RowNumber() ?? headerRow;

                    for (int row = headerRow + 2; row <= lastRow; row++)
                    {
                        var matricule = ws.Cell(row, 1).GetString().Trim();
                        if (string.IsNullOrEmpty(matricule)) continue;

                        results.Add(new obj_Student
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
   
