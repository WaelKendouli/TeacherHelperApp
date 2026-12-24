namespace Prototype_UI_Layer
{
    partial class FrmDataBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnGenerateExcel = new AntdUI.Button();
            groupBox1 = new GroupBox();
            liClassses = new ListBox();
            btnSaveSheet = new AntdUI.Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(30, 75);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1016, 596);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // btnGenerateExcel
            // 
            btnGenerateExcel.Enabled = false;
            btnGenerateExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateExcel.Location = new Point(705, 9);
            btnGenerateExcel.Name = "btnGenerateExcel";
            btnGenerateExcel.Size = new Size(304, 60);
            btnGenerateExcel.TabIndex = 1;
            btnGenerateExcel.Text = "توليد ملف اكسل";
            btnGenerateExcel.Click += btnGenerateExcel_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(liClassses);
            groupBox1.Location = new Point(1064, 9);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(243, 662);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "اقسامي";
            // 
            // liClassses
            // 
            liClassses.FormattingEnabled = true;
            liClassses.Location = new Point(20, 69);
            liClassses.Name = "liClassses";
            liClassses.Size = new Size(217, 564);
            liClassses.TabIndex = 0;
            liClassses.SelectedIndexChanged += liClassses_SelectedIndexChanged;
            // 
            // btnSaveSheet
            // 
            btnSaveSheet.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveSheet.Location = new Point(368, 9);
            btnSaveSheet.Name = "btnSaveSheet";
            btnSaveSheet.Size = new Size(312, 60);
            btnSaveSheet.TabIndex = 4;
            btnSaveSheet.Text = "حفظ البيانات في الملف";
            btnSaveSheet.Click += btnSaveSheet_Click;
            // 
            // FrmDataBase
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1319, 683);
            Controls.Add(btnSaveSheet);
            Controls.Add(groupBox1);
            Controls.Add(btnGenerateExcel);
            Controls.Add(dataGridView1);
            Name = "FrmDataBase";
            Text = "FrmDataBase";
            Load += FrmDataBase_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private AntdUI.Button btnGenerateExcel;
        private GroupBox groupBox1;
        private ListBox liClassses;
        private AntdUI.Button btnSaveSheet;
    }
}