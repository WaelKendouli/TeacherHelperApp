using DataModules.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using FileConvertionModule;
using FileConvertionModule.Helpers;
using FileConvertionModule.Modules;
using FileConvertionModule.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prototype_UI_Layer
{
    public partial class FrmDataBase : Form
    {
        public FrmDataBase()
        {
            InitializeComponent();
        }

        clsExcelCoverter obj_Converter = new clsExcelCoverter();
        ObservationHelper obj_helper = new ObservationHelper();

        BindingList<obj_Student> _studentsBinding = new BindingList<obj_Student>();

        List<obj_Student> liCurrentData = new List<obj_Student>();

        private static readonly HashSet<string> GradeColumns = new(StringComparer.OrdinalIgnoreCase)
{
    nameof(obj_Student.NoteActivites),
    nameof(obj_Student.NoteDevoir),
    nameof(obj_Student.NoteExamen)
};

        private void _LoadAllMyClasses()
        {
            List<string> list = ClassModule.GetAllClasesNames();
            foreach (var item in list)
            {
                liClassses.Items.Add(item);
            }

        }


        public List<obj_Student> GetEditedStudents()
        {
            dataGridView1.EndEdit();
            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);


            var result = new List<obj_Student>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.DataBoundItem is obj_Student s)
                    result.Add(CloneStudent(s));
            }
            return result;
        }

        private static obj_Student CloneStudent(obj_Student s) => new(
    s.Matricule,
    s.Nom,
    s.Prenom,
    s.DateNaissance,
    s.NoteActivites,
    s.NoteDevoir,
    s.NoteExamen,
    s.Observation
);

        public void ShowResult(List<obj_Student> li)
        {
            if (li == null)
            {
                throw new Exception("Something wrong happend at the exporting process");
            }

            _studentsBinding = new BindingList<obj_Student>(li);
            dataGridView1.DataSource = _studentsBinding;
        }
        private void GenerateExcel()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                FileName = $"{Guid.NewGuid().ToString()}.xlsx"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (obj_Converter.ExportToFile(dialog.FileName, out string? error))
            {
                MessageBox.Show("Exported successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                obj_Converter.Reset();
            }
            else
            {
                MessageBox.Show(error ?? "Export failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SaveSheetFile()
        {
            if (obj_Converter.SaveWorkSheet(Guid.NewGuid().ToString(), GetEditedStudents()) == true)
            {
                btnGenerateExcel.Enabled = true;
                MessageBox.Show("تم حفظ الصفحة الى الملف الذي سيتم انتاجه بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("فشل في حفظ الصفحة", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FrmDataBase_Load(object sender, EventArgs e)
        {
            _LoadAllMyClasses();
        }

        private void SelectDataByClassName()
        {
            if (liClassses.SelectedItem is string ClassName)
            {
                List<Student> students = StudentModule.GetListOfStudnetsByClassName(ClassName);
                List<obj_Student> s = new List<obj_Student>();
                foreach (var i in students)
                {
                    var st = new obj_Student
                    {
                        Matricule = i.IdentificationNumber,
                        NoteDevoir = i.TestMark,
                        NoteActivites = i.ActivityEvaluationAvg,
                        NoteExamen = i.ExamMark,
                        DateNaissance = i.DateOfBirth.ToShortDateString(),
                        Observation = i.Estimates,
                        Prenom = i.FirstName,
                        Nom = i.LastName
                    };
                    s.Add(st);
                }
                liCurrentData = s;
                ShowResult(s);
            }
        }
        bool _isUpdatingObservation;
        private void _HandleMakingObservations(DataGridViewCellEventArgs e)
        {
            if (_isUpdatingObservation || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (!GradeColumns.Contains(columnName))
                return;

            var row = dataGridView1.Rows[e.RowIndex];
            if (row.IsNewRow || row.DataBoundItem is not obj_Student student)
                return;

            // Map Student properties to MakeObservation(TestMark, ExamMark, ActivitesMark)
            double testMark = Convert.ToDouble(student.NoteDevoir);
            double examMark = Convert.ToDouble(student.NoteExamen);
            double activitiesMark = Convert.ToDouble(student.NoteActivites);

            string observation = obj_helper.MakeObservation(testMark, examMark, activitiesMark);

            if (string.Equals(student.Observation, observation, StringComparison.Ordinal))
                return;

            try
            {
                _isUpdatingObservation = true;
                student.Observation = observation;

                if (_studentsBinding != null && e.RowIndex >= 0 && e.RowIndex < _studentsBinding.Count)
                {
                    _studentsBinding.ResetItem(e.RowIndex);
                }
                else
                {
                    dataGridView1.InvalidateRow(e.RowIndex);
                    dataGridView1.Refresh();
                }
            }
            finally
            {
                _isUpdatingObservation = false;
            }
        }



        private void liClassses_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectDataByClassName();
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            _HandleMakingObservations(e);
            HandleEditingStudent();
        }


        private void btnSaveSheet_Click(object sender, EventArgs e)
        {
            SaveSheetFile();
        }

        private void btnGenerateExcel_Click(object sender, EventArgs e)
        {
            GenerateExcel();
        }
        private obj_Student? GetSelectedStudent()
        {
            DataGridViewRow? row = dataGridView1.CurrentRow;
            if (row == null || row.IsNewRow)
                return null;

            // 1. Already an obj_Student -> return a clone (matches your GetEditedStudents pattern)
            if (row.DataBoundItem is obj_Student objStudent)
                return CloneStudent(objStudent);

            // 2. Bound to a DB Student -> map to obj_Student
            if (row.DataBoundItem is Student dbStudent)
            {
                return new obj_Student
                {
                    Matricule = dbStudent.IdentificationNumber,
                    Nom = dbStudent.LastName,
                    Prenom = dbStudent.FirstName,
                    DateNaissance = dbStudent.DateOfBirth.ToShortDateString(),
                    NoteActivites = dbStudent.ActivityEvaluationAvg,
                    NoteDevoir = dbStudent.TestMark,
                    NoteExamen = dbStudent.ExamMark,
                    Observation = dbStudent.Estimates
                };
            }

            // 3. Fallback: read from grid cells (safe if DataSource is unbound/DataTable)
            string GetCell(string propOrName)
            {
                DataGridViewColumn? col = dataGridView1.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(c =>
                        string.Equals(c.Name, propOrName, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(c.DataPropertyName, propOrName, StringComparison.OrdinalIgnoreCase));

                return col == null ? string.Empty : row.Cells[col.Index].Value?.ToString() ?? string.Empty;
            }

            static double ParseDouble(string value) =>
                double.TryParse(value, out double d) ? d : 0d;

            return new obj_Student
            {
                Matricule = GetCell(nameof(obj_Student.Matricule)),
                Nom = GetCell(nameof(obj_Student.Nom)),
                Prenom = GetCell(nameof(obj_Student.Prenom)),
                DateNaissance = GetCell(nameof(obj_Student.DateNaissance)),
                NoteActivites = ParseDouble(GetCell(nameof(obj_Student.NoteActivites))),
                NoteDevoir = ParseDouble(GetCell(nameof(obj_Student.NoteDevoir))),
                NoteExamen = ParseDouble(GetCell(nameof(obj_Student.NoteExamen))),
                Observation = GetCell(nameof(obj_Student.Observation))
            };
        }

        private void HandleEditingStudent()
        {
            var editedStudent = GetSelectedStudent();
            if (editedStudent == null)
              {
                return;
              }
            if (StudentModule.UpdateStudnet(editedStudent)==false)
                        {
                MessageBox.Show("فشل في حفظ معلومات الطالب في قاعدة البيانات", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
