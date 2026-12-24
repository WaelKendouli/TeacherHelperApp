
using DocumentFormat.OpenXml.Office2016.Drawing.Command;
using FileConvertionModule.Modules;
using FileConvertionModule.Objects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Prototype_UI_Layer
{
    public partial class frmSelectClass : Form
    {
       
        public event Action<string> OnClassSelected;
        public frmSelectClass()
        {
            InitializeComponent();
           
        }
        HashSet<string> hClassNames = new HashSet<string>();
       
        private void frmSaveSheetToDataBase_Load(object sender, EventArgs e)
        {
            var context = DbContextTools.OpenDbContetx();
            try
            {
                List<string> list = context.Classes.AsNoTracking().Select(s => s.ClassName).ToList();
                foreach (var item in list)
                                {
                            hClassNames.Add(item);
                                }
            }
            catch (Exception ex)
            {

            }
            finally {
                DbContextTools.CloseDbContext(context);
            }
        }

        private void btnSaveToDataBase_Click(object sender, EventArgs e)
        {
            if ( hClassNames.Add(txtInput.Text) == false)
                  {
                MessageBox.Show("اسم القسم موجود من قبل من فضلك اختر اسم غير موجود في قاعدة البيانات", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
              }
                        OnClassSelected?.Invoke(txtInput.Text);
                this.Close();
                
        }
    }
}
