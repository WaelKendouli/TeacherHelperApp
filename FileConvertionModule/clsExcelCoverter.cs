using ClosedXML;
using ClosedXML.Excel;
using DataModules.Data;
using FileConvertionModule.Modules;
using FileConvertionModule.Objects;
namespace FileConvertionModule
{
    public class clsExcelCoverter
    {
        private XLWorkbook wb = new XLWorkbook();
        HashSet<string> hsCheck = new HashSet<string>();
        public clsExcelCoverter()
        {
           
        }

        private static void SetNullableScore(IXLCell cell, double? score)
        {
            if (score.HasValue)
            {
                cell.Value = score.Value;
                cell.Style.NumberFormat.Format = "0.00";
            }
        }
        private static string SanitizeSheetName(XLWorkbook workbook, string desiredName)
        {
            string cleaned = string.IsNullOrWhiteSpace(desiredName) ? "Sheet" : desiredName.Trim();

            // Excel forbids: \ / ? * : [ ]
            char[] invalidChars = ['\\', '/', '?', '*', ':', '[', ']'];
            foreach (char c in invalidChars)
                cleaned = cleaned.Replace(c, '_');

            if (cleaned.Length > 31)
                cleaned = cleaned[..31];

            string candidate = cleaned;
            int counter = 1;
            while (workbook.Worksheets.Any(w =>
                string.Equals(w.Name, candidate, StringComparison.OrdinalIgnoreCase)))
            {
                string suffix = $"_{counter++}";
                int maxLen = Math.Max(1, 31 - suffix.Length);
                candidate = cleaned[..Math.Min(cleaned.Length, maxLen)] + suffix;
            }

            return candidate;
        }

        public bool SaveWorkSheet(string sheetName, List<obj_Student> data)
        {
            try
            {
                if (hsCheck.Add(sheetName) == false)
                {
                    throw new Exception("Repaeted sheetnames are not allowed");
                }
                if (GenerateWorkSheet(sheetName, data) != null)
                    return true;
                else
                    return false;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        /// <summary>
        /// this function geneerates a work sheet and saves it to the output file .
        /// </summary>
        ///
        /// <param name="sheetName"></param>
        /// <param name="data">List<obj_Student> is for imported files which were imorted and editid this function attach sheets to the out put file on the fly</param>
        /// <returns>IXLWorksheet</returns>
        private IXLWorksheet GenerateWorkSheet(string sheetName, List<obj_Student> data)
        {
            try
            {
                string safeName = SanitizeSheetName(this.wb, sheetName);
                IXLWorksheet ws = this.wb.Worksheets.Add(safeName);

                // Match the original Arabic sheet direction (right-to-left)
                ws.RightToLeft = true;

                string[] headers =
                [
                    "رقم التعريف",
            "اللقب",
            "الاسم",
            "تاريخ الميلاد",
            "معدل تقويم النشاطات / 20",
            "الفرض / 20",
            "الإختبار / 20",
            "التقديرات"
                ];

                int totalCols = headers.Length;

                // 1. Fetch metadata via EF
                EductionalMetaDatum meta = MetaDataModule.GetEduationalMetaData();
                if (meta==null)
                                {
                    throw new Exception("Metadata is null");     
                                }

                string wilaya = meta?.Wilaya ?? string.Empty;
                string institution = meta?.InstutionName ?? string.Empty;
                string semester = meta?.Semester ?? string.Empty;
                string year = meta?.Year ?? string.Empty;
                string subject = meta?.Subject ?? string.Empty;

                // 2. Write metadata rows (Rows 1 to 5)
                // Row 1: Republic header
                var r1 = ws.Range(1, 1, 1, totalCols).Merge();
                r1.Value = "الجمهورية الجزائرية الديمقراطية الشعبية";
                r1.Style.Font.Bold = true;
                r1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                r1.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Row 2: Ministry header (with gray fill matching screenshot)
                var r2 = ws.Range(2, 1, 2, totalCols).Merge();
                r2.Value = "وزارة التربية الوطنية";
                r2.Style.Font.Bold = true;
                r2.Style.Fill.BackgroundColor = XLColor.LightGray; // remove if that was only row selection
                r2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                r2.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Row 3: Directorate of Education
                var r3 = ws.Range(3, 1, 3, totalCols).Merge();
                r3.Value = $"مديرية التربية لولاية {wilaya}";
                r3.Style.Font.Bold = true;
                r3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                r3.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Row 4: Institution name (aligned to the right edge in RTL)
                var r4 = ws.Range(4, 1, 4, totalCols).Merge();
                r4.Value = institution;
                r4.Style.Font.Bold = true;
                r4.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                r4.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Row 5: Document info line
                var r5 = ws.Range(5, 1, 5, totalCols).Merge();
                r5.Value = $"وثيقة حجز النقاط  الخاصة بـ: {semester}    السنة الدراسية : {year}    الفوج التربوي :     مادة : {subject}";
                r5.Style.Font.Bold = true;
                r5.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                r5.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                // Optional: adjust row heights slightly for cleaner spacing
                ws.Rows(1, 5).Height = 24;

                // 3. Write table headers starting at Row 6
                int headerRow = 6;
                for (int col = 0; col < totalCols; col++)
                {
                    var cell = ws.Cell(headerRow, col + 1);
                    cell.Value = headers[col];
                    cell.Style.Font.Bold = true;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                // 4. Write student data starting at Row 7
                int row = headerRow + 1;
                foreach (obj_Student student in data ?? [])
                {
                    ws.Cell(row, 1).Value = student.Matricule ?? string.Empty;
                    ws.Cell(row, 2).Value = student.Nom ?? string.Empty;
                    ws.Cell(row, 3).Value = student.Prenom ?? string.Empty;
                    ws.Cell(row, 4).Value = student.DateNaissance ?? string.Empty;

                    SetNullableScore(ws.Cell(row, 5), student.NoteActivites);
                    SetNullableScore(ws.Cell(row, 6), student.NoteDevoir);
                    SetNullableScore(ws.Cell(row, 7), student.NoteExamen);

                    ws.Cell(row, 8).Value = student.Observation ?? string.Empty;
                    row++;
                }

                // 5. Apply borders only to the data table (from headerRow down)
                if (row > headerRow + 1)
                {
                    var tableRange = ws.Range(headerRow, 1, row - 1, totalCols);
                    tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                }

                // 6. Freeze metadata + table header rows
                ws.SheetView.FreezeRows(headerRow);
                ws.Columns().AdjustToContents();

                return ws;
            }
            catch (Exception e)
            {
                return null;
            }
        }
        /// <summary>
        /// this function generates an excel sheet and saves it to the output file .
        /// </summary>
        /// 
        /// <param name="sheetName"></param>
        /// <param name="data">List<Student> is for imported data from the database this function attach sheets to the out put file on the fly</param>
        /// <returns>IXLWorksheet</returns>
        private IXLWorksheet GenerateWorkSheet(string sheetName, List<Student> data)
        {
            try
            {
                string safeName = SanitizeSheetName(this.wb, sheetName);
                IXLWorksheet ws = this.wb.Worksheets.Add(safeName);

                // Match the original Arabic sheet direction (right-to-left)
                ws.RightToLeft = true;

                string[] headers =
                [
                    "رقم التعريف",
        "اللقب",
        "الاسم",
        "تاريخ الميلاد",
        "معدل تقويم النشاطات / 20",
        "الفرض / 20",
        "الإختبار / 20",
        "التقديرات"
                ];

                for (int col = 0; col < headers.Length; col++)
                {
                    var cell = ws.Cell(1, col + 1);
                    cell.Value = headers[col];
                    cell.Style.Font.Bold = true;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                int row = 2;
                foreach (var student in data ?? [])
                {
                    ws.Cell(row, 1).Value = student.IdentificationNumber ?? string.Empty;
                    ws.Cell(row, 2).Value = student.FirstName ?? string.Empty;
                    ws.Cell(row, 3).Value = student.LastName ?? string.Empty;
                    ws.Cell(row, 4).Value = student.DateOfBirth.ToShortDateString() ?? string.Empty;

                    SetNullableScore(ws.Cell(row, 5), student.ActivityEvaluationAvg);
                    SetNullableScore(ws.Cell(row, 6), student.TestMark);
                    SetNullableScore(ws.Cell(row, 7), student.ExamMark);

                    ws.Cell(row, 8).Value = student.Estimates ?? string.Empty;
                    row++;
                }

                if (row > 2)
                {
                    var tableRange = ws.Range(1, 1, row - 1, headers.Length);
                    tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                }

                ws.SheetView.FreezeRows(1);
                ws.Columns().AdjustToContents();

                return ws;
            }
            catch (Exception e)
            {
                return null;
            }
        }


        public bool ExportToFile(string outputPath, out string? errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                errorMessage = "Output path is required.";
                return false;
            }

            if (this.wb.Worksheets.Count == 0)
            {
                errorMessage = "No worksheets have been saved to export.";
                return false;
            }

            try
            {
                string? directory = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Ensure .xlsx extension if missing
                string finalPath = Path.HasExtension(outputPath)
                    ? outputPath
                    : outputPath + ".xlsx";

                this.wb.SaveAs(finalPath);
                return true;
            }
            catch (IOException ex)
            {
                errorMessage = $"Could not write the Excel file (it may be open in Excel): {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Export failed: {ex.Message}";
                return false;
            }
        }




        public void Reset()
        {
            this.wb.Dispose();
            this.wb = new XLWorkbook();
            this.hsCheck.Clear();
        }
    }
}
