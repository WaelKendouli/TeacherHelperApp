using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prototype_UI_Layer
{
    public partial class TestForm : Form
    {
        public TestForm()
        {
            InitializeComponent();
        }

        private void btnExcelExternal_Click(object sender, EventArgs e)
        {
            frmExternalExcelImports frm = new frmExternalExcelImports();
            frm.ShowDialog();
        }

        private void btnDatabaseDashboard_Click(object sender, EventArgs e)
        {
            FrmDataBase frm = new FrmDataBase();
            frm.ShowDialog();
        }

        private void btnUpdateGeneralInfo_Click(object sender, EventArgs e)
        {
            frmEditMetaData frm = new frmEditMetaData();
            frm.ShowDialog();
        }
    }
}
