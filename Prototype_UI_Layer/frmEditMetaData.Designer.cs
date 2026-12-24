namespace Prototype_UI_Layer
{
    partial class frmEditMetaData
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
            txtInstutuion = new AntdUI.Input();
            label1 = new AntdUI.Label();
            label2 = new AntdUI.Label();
            txtWilaya = new AntdUI.Input();
            label3 = new AntdUI.Label();
            txtSemester = new AntdUI.Input();
            label4 = new AntdUI.Label();
            txtModule = new AntdUI.Input();
            label5 = new AntdUI.Label();
            txtYear = new AntdUI.Input();
            btnSave = new AntdUI.Button();
            label6 = new AntdUI.Label();
            SuspendLayout();
            // 
            // txtInstutuion
            // 
            txtInstutuion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInstutuion.Location = new Point(46, 118);
            txtInstutuion.Name = "txtInstutuion";
            txtInstutuion.Size = new Size(351, 56);
            txtInstutuion.TabIndex = 0;
            txtInstutuion.Text = " ";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(56, 83);
            label1.Name = "label1";
            label1.Size = new Size(181, 29);
            label1.TabIndex = 1;
            label1.Text = "اسم المؤسسة";
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(56, 204);
            label2.Name = "label2";
            label2.Size = new Size(94, 29);
            label2.TabIndex = 3;
            label2.Text = "الولاية";
            // 
            // txtWilaya
            // 
            txtWilaya.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtWilaya.Location = new Point(46, 239);
            txtWilaya.Name = "txtWilaya";
            txtWilaya.Size = new Size(351, 56);
            txtWilaya.TabIndex = 2;
            txtWilaya.Text = " ";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(56, 324);
            label3.Name = "label3";
            label3.Size = new Size(94, 29);
            label3.TabIndex = 5;
            label3.Text = "الفصل";
            // 
            // txtSemester
            // 
            txtSemester.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSemester.Location = new Point(46, 359);
            txtSemester.Name = "txtSemester";
            txtSemester.Size = new Size(351, 56);
            txtSemester.TabIndex = 4;
            txtSemester.Text = " ";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(479, 203);
            label4.Name = "label4";
            label4.Size = new Size(94, 29);
            label4.TabIndex = 9;
            label4.Text = "المادة";
            // 
            // txtModule
            // 
            txtModule.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtModule.Location = new Point(469, 238);
            txtModule.Name = "txtModule";
            txtModule.Size = new Size(351, 56);
            txtModule.TabIndex = 8;
            txtModule.Text = " ";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(479, 83);
            label5.Name = "label5";
            label5.Size = new Size(172, 29);
            label5.TabIndex = 7;
            label5.Text = "السنة الدراسية";
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtYear.Location = new Point(469, 118);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(351, 56);
            txtYear.TabIndex = 6;
            txtYear.Text = " ";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(525, 350);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(312, 65);
            btnSave.TabIndex = 10;
            btnSave.Text = "حفظ المعلومات";
            btnSave.Click += btnSave_Click;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(214, 12);
            label6.Name = "label6";
            label6.Size = new Size(474, 50);
            label6.TabIndex = 11;
            label6.Text = "تعديل المعلومات الدراسية للتقرير";
            // 
            // frmEditMetaData
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 444);
            Controls.Add(label6);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Controls.Add(txtModule);
            Controls.Add(label5);
            Controls.Add(txtYear);
            Controls.Add(label3);
            Controls.Add(txtSemester);
            Controls.Add(label2);
            Controls.Add(txtWilaya);
            Controls.Add(label1);
            Controls.Add(txtInstutuion);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmEditMetaData";
            Text = "تعدبل المعلومات الدراسية للتقرير";
            Load += frmEditMetaData_Load;
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Input txtInstutuion;
        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Input txtWilaya;
        private AntdUI.Label label3;
        private AntdUI.Input txtSemester;
        private AntdUI.Label label4;
        private AntdUI.Input txtModule;
        private AntdUI.Label label5;
        private AntdUI.Input txtYear;
        private AntdUI.Button btnSave;
        private AntdUI.Label label6;
    }
}