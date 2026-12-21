using FileConvertionModule;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prototype_UI_Layer
{
    public partial class frmSelectSheets : Form
    {
        string FilePath;
        public frmSelectSheets(string FilePath)
        {
            InitializeComponent();
            this.FilePath = FilePath;
        }
        public event Action<string> SelectedSheet;
        private void frmSelectSheets_Load(object sender, EventArgs e)
        {
            List<string> sheetsNames = clsExcelReader.GetSheetNames(this.FilePath);
            foreach (var item in sheetsNames)
            {
                cbSheets.Items.Add(item);
            }

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cbSheets.SelectedText != "Worksheet")
            {
                if (cbSheets.SelectedItem is string sheetName)
                {
                    SelectedSheet?.Invoke(sheetName);
                }
            }
            this.Close();
        }
    }
}
