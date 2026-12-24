namespace Prototype_UI_Layer
{
    partial class frmExternalExcelImports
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
            AntdUI.HyperlinkLabel.LinkAppearance linkAppearance1 = new AntdUI.HyperlinkLabel.LinkAppearance();
            AntdUI.HyperlinkLabel.LinkAppearance linkAppearance2 = new AntdUI.HyperlinkLabel.LinkAppearance();
            dataGridView1 = new DataGridView();
            btnExport = new Button();
            btnSaveSheet = new Button();
            btnGenerateExcel = new Button();
            liSheetNames = new ListBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            hyperlinkLabel1 = new AntdUI.HyperlinkLabel();
            button1 = new AntdUI.Button();
            btnSaveSheetToDatabase = new AntdUI.Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            hyperlinkLabel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(41, 112);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1060, 627);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.Green;
            btnExport.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(41, 4);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(232, 53);
            btnExport.TabIndex = 1;
            btnExport.Text = "استخرج ملف اكسل من هنا";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnSaveSheet
            // 
            btnSaveSheet.Location = new Point(685, 27);
            btnSaveSheet.Name = "btnSaveSheet";
            btnSaveSheet.Size = new Size(194, 57);
            btnSaveSheet.TabIndex = 2;
            btnSaveSheet.Text = "حفظ تغييرات الصفحة";
            btnSaveSheet.UseVisualStyleBackColor = true;
            btnSaveSheet.Click += btnSaveSheet_Click;
            // 
            // btnGenerateExcel
            // 
            btnGenerateExcel.BackColor = Color.ForestGreen;
            btnGenerateExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateExcel.ForeColor = Color.White;
            btnGenerateExcel.Location = new Point(885, 26);
            btnGenerateExcel.Name = "btnGenerateExcel";
            btnGenerateExcel.Size = new Size(213, 59);
            btnGenerateExcel.TabIndex = 3;
            btnGenerateExcel.Text = "توليد ملف الاكسل";
            btnGenerateExcel.UseVisualStyleBackColor = false;
            btnGenerateExcel.Click += btnGenerateExcel_Click;
            // 
            // liSheetNames
            // 
            liSheetNames.FormattingEnabled = true;
            liSheetNames.Location = new Point(6, 74);
            liSheetNames.Name = "liSheetNames";
            liSheetNames.Size = new Size(245, 604);
            liSheetNames.TabIndex = 4;
            liSheetNames.SelectedIndexChanged += liSheetNames_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 34);
            label1.Name = "label1";
            label1.Size = new Size(150, 23);
            label1.TabIndex = 5;
            label1.Text = "حدد صفحة بالضغط";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(liSheetNames);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Location = new Point(1107, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 751);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "صفحات الملف";
            // 
            // hyperlinkLabel1
            // 
            hyperlinkLabel1.Controls.Add(button1);
            hyperlinkLabel1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            hyperlinkLabel1.HoverStyle = linkAppearance1;
            hyperlinkLabel1.Location = new Point(305, 6);
            hyperlinkLabel1.Name = "hyperlinkLabel1";
            hyperlinkLabel1.NormalStyle = linkAppearance2;
            hyperlinkLabel1.Size = new Size(351, 79);
            hyperlinkLabel1.TabIndex = 9;
            hyperlinkLabel1.Text = "الرجاء عدم فتح الملف الذي تريد استخدامه في برنامج الاكسل حتى انتهاء حفظ البيانات هنا";
            hyperlinkLabel1.LinkClicked += hyperlinkLabel1_LinkClicked;
            // 
            // button1
            // 
            button1.Location = new Point(84, 74);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "button1";
            // 
            // btnSaveSheetToDatabase
            // 
            btnSaveSheetToDatabase.Enabled = false;
            btnSaveSheetToDatabase.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveSheetToDatabase.Location = new Point(41, 58);
            btnSaveSheetToDatabase.Name = "btnSaveSheetToDatabase";
            btnSaveSheetToDatabase.Size = new Size(232, 51);
            btnSaveSheetToDatabase.TabIndex = 10;
            btnSaveSheetToDatabase.Text = "حفظ الى قاعدة البيانات";
            btnSaveSheetToDatabase.Click += btnSaveSheetToDatabase_Click;
            // 
            // frmExternalExcelImports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1357, 751);
            Controls.Add(btnSaveSheetToDatabase);
            Controls.Add(hyperlinkLabel1);
            Controls.Add(groupBox1);
            Controls.Add(btnGenerateExcel);
            Controls.Add(btnSaveSheet);
            Controls.Add(btnExport);
            Controls.Add(dataGridView1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmExternalExcelImports";
            Text = "توليد ملف";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            hyperlinkLabel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnExport;
        private Button btnSaveSheet;
        private Button btnGenerateExcel;
        private ListBox liSheetNames;
        private Label label1;
        private GroupBox groupBox1;
        private AntdUI.HyperlinkLabel hyperlinkLabel1;
        private AntdUI.Button button1;
        private AntdUI.Button btnSaveSheetToDatabase;
    }
}
