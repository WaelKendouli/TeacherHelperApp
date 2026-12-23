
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

       
        private void frmSaveSheetToDataBase_Load(object sender, EventArgs e)
        {
            var context = DbContextTools.OpenDbContetx();
            try
            {
                List<string> list = context.Classes.AsNoTracking().Select(s => s.ClassName).ToList();
                foreach (var item in list)
                                {
                    cbItems.Items.Add(item); 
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
            if (cbItems.SelectedItem is string Name)
                       {
                OnClassSelected?.Invoke(Name);
                this.Close();
                       }
        }
    }
}
