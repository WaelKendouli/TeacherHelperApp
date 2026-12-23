
using DocumentFormat.OpenXml.Office2016.Drawing.Command;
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
    public partial class frmSaveSheetToDataBase : Form
    {
        List<Student> _list = new List<Student>(); 
        public frmSaveSheetToDataBase(List<Student> list)
        {
            InitializeComponent();
            _list = list;
        }

        private void frmSaveSheetToDataBase_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveToDataBase_Click(object sender, EventArgs e)
        {
            if (StudentModule.InsertStudentToClass(_list, txtClassName.Text, "1ere"))
              {
                MessageBox.Show("Saved to data base successfully" ,"Success" , MessageBoxButtons.OK , MessageBoxIcon.Information);
              }
            else
                        {
                MessageBox.Show("Saved to data base successfully" ,"Success" , MessageBoxButtons.OK , MessageBoxIcon.Information);

            }
        }
    }
}
