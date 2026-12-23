using FileConvertionModule;
using FileConvertionModule.Objects;
using FileConvertionModule.Helpers;
using System.ComponentModel;
using static System.Resources.ResXFileRef;
using FileConvertionModule.Modules;
using DataModules.Data;


namespace Prototype_UI_Layer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        ObservationHelper obj_helper = new ObservationHelper();
        string _SelectdSheetName = "";
        clsExcelCoverter obj_Converter = new clsExcelCoverter();

        BindingList<obj_Student> _studentsBinding = new BindingList<obj_Student>();
        public void ShowResult(List<obj_Student> li)
        {
            if (li == null)
            {
                throw new Exception("Something wrong happend at the exporting process");
            }
            _studentsBinding = new BindingList<obj_Student>(li);
            dataGridView1.DataSource = _studentsBinding;
        }

        public void ShowResult(List<Student> li)
        {
            if (li == null)
            {
                throw new Exception("Something wrong happend at the exporting process");
            }
          var  _studentsBinding = new BindingList<Student>(li);
            dataGridView1.DataSource = _studentsBinding;
        }
        private bool _isUpdatingObservation;

        private static readonly HashSet<string> GradeColumns = new(StringComparer.OrdinalIgnoreCase)
{
    nameof(obj_Student.NoteActivites),
    nameof(obj_Student.NoteDevoir),
    nameof(obj_Student.NoteExamen)
};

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
        string _path;
        private void Form1_Load(object sender, EventArgs e)
        {
            btnSaveSheet.Enabled = false;
            btnGenerateExcel.Enabled = false;
        }

        public void OnSheetNameSelected(string sheetName)
        {

            _SelectdSheetName = sheetName;
            if (sheetName == "All")
            {
                List<obj_Student> students = clsExcelReader.ReadAllSheetsInExcelFile(_path);
                ShowResult(students);
            }
            else
            {
                List<obj_Student> s = clsExcelReader.ReadSheet(_path, sheetName);
                ShowResult(s);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {

            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "اختر ملف اكسل",
                Filter = "Excel Files (*.xlsx;*.xls;*.xlsm;*.xlsb)|*.xlsx;*.xls;*.xlsm;*.xlsb",
                FilterIndex = 1,
                RestoreDirectory = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fullPath = openFileDialog.FileName;                  // e.g. C:\Docs\report.pdf
                string fileNameWithExt = Path.GetFileName(fullPath);        // e.g. report.pdf
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fullPath); // e.g. report
                string directoryPath = Path.GetDirectoryName(fullPath);
                _path = fullPath;
                fillSheetList(fullPath);

            }
        }

        private void SaveSheetFile()
        {
            if (obj_Converter.SaveWorkSheet(_SelectdSheetName, GetEditedStudents()) == true)
            {
                btnGenerateExcel.Enabled = true;
                MessageBox.Show("Sheet were saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                liSheetNames.Items.Remove(_SelectdSheetName);
                if (liSheetNames.Items.Contains("All") && liSheetNames.Items.Count <= 2)
                {
                    liSheetNames.Items.Remove("All");
                }
            }
            else
            {
                MessageBox.Show("Sheet saving failed", "failure", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnSaveSheet_Click(object sender, EventArgs e)
        {
            SaveSheetFile();
        }

        private void fillSheetList(string path)
        {
            liSheetNames.Items.Clear();
            liSheetNames.Items.Add("All");
            List<string> list = clsExcelReader.GetSheetNames(path);
            btnSaveSheet.Enabled = list.Count > 0;
            foreach (var item in list)
            {
                liSheetNames.Items.Add(item);
            }
        }

        private void btnGenerateExcel_Click(object sender, EventArgs e)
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

        private void liSheetNames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (liSheetNames.SelectedItem is null)
                return;
            if (liSheetNames.SelectedItem is string sheetName)
            {
                OnSheetNameSelected(sheetName);
            }
        }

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

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            _HandleMakingObservations(e);
        }

        private void btnInsertIntoDB_Click(object sender, EventArgs e)
        {
           
        }

        public void OnClassNameSelected(string ClassName)
        {
         List<Student> students = StudentModule.GetListOfStudnetsByClassName(ClassName);
            
            ShowResult(students);
        }

        private void btnImportFromDataBase_Click(object sender, EventArgs e)
        {
            frmSelectClass frm = new frmSelectClass();
            frm.OnClassSelected += OnClassNameSelected;
            frm.ShowDialog();
        }
    }
}
