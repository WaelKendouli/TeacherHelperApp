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
            liSheetNames = new ListBox();
            label1 = new Label();
            btnInsertIntoDB = new Button();
            btnImportFromDataBase = new Button();
            label2 = new Label();
            listBox1 = new ListBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(41, 112);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(948, 565);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(41, 32);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(151, 53);
            btnExport.TabIndex = 1;
            btnExport.Text = "Import";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnSaveSheet
            // 
            btnSaveSheet.Location = new Point(603, 27);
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
            btnGenerateExcel.Location = new Point(740, 26);
            btnGenerateExcel.Name = "btnGenerateExcel";
            btnGenerateExcel.Size = new Size(213, 59);
            btnGenerateExcel.TabIndex = 3;
            btnGenerateExcel.Text = "GenerateExcelFile";
            btnGenerateExcel.UseVisualStyleBackColor = false;
            btnGenerateExcel.Click += btnGenerateExcel_Click;
            // 
            // liSheetNames
            // 
            liSheetNames.FormattingEnabled = true;
            liSheetNames.Location = new Point(1004, 191);
            liSheetNames.Name = "liSheetNames";
            liSheetNames.Size = new Size(251, 164);
            liSheetNames.TabIndex = 4;
            liSheetNames.SelectedIndexChanged += liSheetNames_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1013, 142);
            label1.Name = "label1";
            label1.Size = new Size(126, 28);
            label1.TabIndex = 5;
            label1.Text = "Select sheet";
            // 
            // btnInsertIntoDB
            // 
            btnInsertIntoDB.BackColor = Color.FromArgb(0, 0, 192);
            btnInsertIntoDB.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertIntoDB.ForeColor = Color.White;
            btnInsertIntoDB.Location = new Point(959, 28);
            btnInsertIntoDB.Name = "btnInsertIntoDB";
            btnInsertIntoDB.Size = new Size(286, 57);
            btnInsertIntoDB.TabIndex = 6;
            btnInsertIntoDB.Text = "Insert this sheet into Database";
            btnInsertIntoDB.UseMnemonic = false;
            btnInsertIntoDB.UseVisualStyleBackColor = false;
            btnInsertIntoDB.Click += btnInsertIntoDB_Click;
            // 
            // btnImportFromDataBase
            // 
            btnImportFromDataBase.Location = new Point(224, 32);
            btnImportFromDataBase.Name = "btnImportFromDataBase";
            btnImportFromDataBase.Size = new Size(181, 54);
            btnImportFromDataBase.TabIndex = 7;
            btnImportFromDataBase.Text = "Import from Database";
            btnImportFromDataBase.UseVisualStyleBackColor = true;
            btnImportFromDataBase.Click += btnImportFromDataBase_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(1004, 379);
            label2.Name = "label2";
            label2.Size = new Size(113, 28);
            label2.TabIndex = 9;
            label2.Text = "My classes";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(1004, 433);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(251, 244);
            listBox1.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 689);
            Controls.Add(label2);
            Controls.Add(listBox1);
            Controls.Add(btnImportFromDataBase);
            Controls.Add(btnInsertIntoDB);
            Controls.Add(label1);
            Controls.Add(liSheetNames);
            Controls.Add(btnGenerateExcel);
            Controls.Add(btnSaveSheet);
            Controls.Add(btnExport);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnExport;
        private Button btnSaveSheet;
        private Button btnGenerateExcel;
        private ListBox liSheetNames;
        private Label label1;
        private Button btnInsertIntoDB;
        private Button btnImportFromDataBase;
        private Label label2;
        private ListBox listBox1;
    }
}
