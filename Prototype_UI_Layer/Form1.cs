using FileConvertionModule;
using FileConvertionModule.Objects;
using System.ComponentModel;
using static System.Resources.ResXFileRef;


namespace Prototype_UI_Layer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        string _SelectdSheetName = "";
        clsExcelCoverter obj_Converter = new clsExcelCoverter();
        public void ShowResult(List<Student> li)
        {
            if (li == null)
            {
                throw new Exception("Something wrong happend at the exporting process");
            }
            var _studentsBinding = new BindingList<Student>(li);
            dataGridView1.DataSource = _studentsBinding;
        }
        public List<Student> GetEditedStudents()
        {
            dataGridView1.EndEdit();
            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);


            var result = new List<Student>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.DataBoundItem is Student s)
                    result.Add(CloneStudent(s));
            }
            return result;
        }

        private static Student CloneStudent(Student s) => new(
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
            btnSaveSheet.Enabled = true;
            _SelectdSheetName = sheetName;
            if (sheetName == "All")
            {
                List<Student> students = clsExcelReader.ReadAllSheetsInExcelFile(_path);
                ShowResult(students);
            }
            else
            {
                List<Student> s = clsExcelReader.ReadSheet(_path, sheetName);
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
                frmSelectSheets frm = new frmSelectSheets(fullPath);
                frm.SelectedSheet += OnSheetNameSelected;
                frm.ShowDialog();

            }
        }

        private void SaveSheetFile()
        {
            if (obj_Converter.SaveWorkSheet(_SelectdSheetName, GetEditedStudents()) == true)
            {
                btnGenerateExcel.Enabled = true;
                MessageBox.Show("Sheet were saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
