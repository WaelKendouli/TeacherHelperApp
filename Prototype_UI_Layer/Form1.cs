using FileConvertionModule;
using FileConvertionModule.Objects;


namespace Prototype_UI_Layer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void ShowResult(List<Student> li)
        {
            if (li == null)
            {
                throw new Exception("Something wrong happend at the exporting process");
            }
            dataGridView1.DataSource = li;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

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
                string directoryPath = Path.GetDirectoryName(fullPath);     // e.g. C:\Docs

                List<Student> students = clsExcelReader.ReadAllSheetsInExcelFile(fullPath);
                ShowResult(students);
            }
        }
    }
}
