namespace Prototype_UI_Layer
{
    partial class TestForm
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
            btnExcelExternal = new AntdUI.Button();
            label1 = new AntdUI.Label();
            btnDatabaseDashboard = new AntdUI.Button();
            btnUpdateGeneralInfo = new AntdUI.Button();
            SuspendLayout();
            // 
            // btnExcelExternal
            // 
            btnExcelExternal.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcelExternal.HandCursor = Cursors.Arrow;
            btnExcelExternal.IconSvg = "";
            btnExcelExternal.Location = new Point(297, 137);
            btnExcelExternal.Name = "btnExcelExternal";
            btnExcelExternal.Size = new Size(586, 71);
            btnExcelExternal.TabIndex = 0;
            btnExcelExternal.Text = "استخراج ملف اكسل";
            btnExcelExternal.Click += btnExcelExternal_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(482, 37);
            label1.Name = "label1";
            label1.Size = new Size(233, 67);
            label1.TabIndex = 1;
            label1.Text = "مولد التقارير";
            // 
            // btnDatabaseDashboard
            // 
            btnDatabaseDashboard.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDatabaseDashboard.Location = new Point(297, 254);
            btnDatabaseDashboard.Name = "btnDatabaseDashboard";
            btnDatabaseDashboard.Size = new Size(586, 70);
            btnDatabaseDashboard.TabIndex = 2;
            btnDatabaseDashboard.Text = "توليد ملف من قاعدة البايانات";
            btnDatabaseDashboard.Click += btnDatabaseDashboard_Click;
            // 
            // btnUpdateGeneralInfo
            // 
            btnUpdateGeneralInfo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateGeneralInfo.Location = new Point(297, 371);
            btnUpdateGeneralInfo.Name = "btnUpdateGeneralInfo";
            btnUpdateGeneralInfo.Size = new Size(586, 76);
            btnUpdateGeneralInfo.TabIndex = 3;
            btnUpdateGeneralInfo.Text = "التعديل على المعلومات العامة";
            btnUpdateGeneralInfo.Click += btnUpdateGeneralInfo_Click;
            // 
            // TestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(1148, 526);
            Controls.Add(btnUpdateGeneralInfo);
            Controls.Add(btnDatabaseDashboard);
            Controls.Add(label1);
            Controls.Add(btnExcelExternal);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TestForm";
            Text = "الرئيسية";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Button btnExcelExternal;
        private AntdUI.Label label1;
        private AntdUI.Button btnDatabaseDashboard;
        private AntdUI.Button btnUpdateGeneralInfo;
    }
}