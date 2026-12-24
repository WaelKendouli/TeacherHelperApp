using DataModules.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using FileConvertionModule.Modules;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prototype_UI_Layer
{
    public partial class frmEditMetaData : Form
    {
        public frmEditMetaData()
        {
            InitializeComponent();
        }
        private void InitializeData()
        {
            var MetaData = MetaDataModule.GetEduationalMetaData();
            if (MetaData == null)
            {
                return;
            }
            txtInstutuion.Text = MetaData.InstutionName;
            txtModule.Text = MetaData.Subject;
            txtSemester.Text = MetaData.Semester;
            txtWilaya.Text = MetaData.Wilaya;
            txtYear.Text = MetaData.Year;
        }
        private void frmEditMetaData_Load(object sender, EventArgs e)
        {
            InitializeData();
        }
        private void SaveEducationalData()
        {
            EductionalMetaDatum metaData = new EductionalMetaDatum
            { Id = 0,
                InstutionName = txtInstutuion.Text.Trim(),
                Subject = txtModule.Text.Trim(),
                Semester = txtSemester.Text.Trim(),
                Wilaya = txtWilaya.Text.Trim(),
                Year = txtYear.Text.Trim(),
                DefaultExportNameFile = "نتيجة.xlsx" // required by NOT NULL in SQLite if not set elsewhere
            };
           
            if (MetaDataModule.UpdateMetaData(metaData) == true)
                        {
                MessageBox.Show("تم حفظ المعلومات بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
            else
                        {
                MessageBox.Show("حدث خطا اثناء حفظ البيانات", "تم", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveEducationalData();
        }
    }
}
