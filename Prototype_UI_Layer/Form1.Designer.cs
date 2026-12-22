namespace Prototype_UI_Layer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnExport = new Button();
            btnSaveSheet = new Button();
            btnGenerateExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(41, 112);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1197, 404);
            dataGridView1.TabIndex = 0;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(41, 32);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(151, 53);
            btnExport.TabIndex = 1;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnSaveSheet
            // 
            btnSaveSheet.Location = new Point(249, 28);
            btnSaveSheet.Name = "btnSaveSheet";
            btnSaveSheet.Size = new Size(131, 57);
            btnSaveSheet.TabIndex = 2;
            btnSaveSheet.Text = "Save sheet";
            btnSaveSheet.UseVisualStyleBackColor = true;
            btnSaveSheet.Click += btnSaveSheet_Click;
            // 
            // btnGenerateExcel
            // 
            btnGenerateExcel.BackColor = Color.Green;
            btnGenerateExcel.ForeColor = Color.White;
            btnGenerateExcel.Location = new Point(434, 26);
            btnGenerateExcel.Name = "btnGenerateExcel";
            btnGenerateExcel.Size = new Size(213, 59);
            btnGenerateExcel.TabIndex = 3;
            btnGenerateExcel.Text = "GenerateExcelFile";
            btnGenerateExcel.UseVisualStyleBackColor = false;
            btnGenerateExcel.Click += btnGenerateExcel_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 545);
            Controls.Add(btnGenerateExcel);
            Controls.Add(btnSaveSheet);
            Controls.Add(btnExport);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnExport;
        private Button btnSaveSheet;
        private Button btnGenerateExcel;
    }
}
