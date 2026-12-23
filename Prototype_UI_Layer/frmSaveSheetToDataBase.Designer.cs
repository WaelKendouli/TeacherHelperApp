namespace Prototype_UI_Layer
{
    partial class frmSaveSheetToDataBase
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
            txtClassName = new TextBox();
            label1 = new Label();
            btnSaveToDataBase = new Button();
            SuspendLayout();
            // 
            // txtClassName
            // 
            txtClassName.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClassName.Location = new Point(35, 97);
            txtClassName.Name = "txtClassName";
            txtClassName.Size = new Size(391, 43);
            txtClassName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 45);
            label1.Name = "label1";
            label1.Size = new Size(168, 31);
            label1.TabIndex = 1;
            label1.Text = "ادخل اسم القسم";
            // 
            // btnSaveToDataBase
            // 
            btnSaveToDataBase.Location = new Point(515, 76);
            btnSaveToDataBase.Name = "btnSaveToDataBase";
            btnSaveToDataBase.Size = new Size(218, 64);
            btnSaveToDataBase.TabIndex = 2;
            btnSaveToDataBase.Text = "Save To DB";
            btnSaveToDataBase.UseVisualStyleBackColor = true;
            btnSaveToDataBase.Click += btnSaveToDataBase_Click;
            // 
            // frmSaveSheetToDataBase
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 167);
            Controls.Add(btnSaveToDataBase);
            Controls.Add(label1);
            Controls.Add(txtClassName);
            Name = "frmSaveSheetToDataBase";
            Text = "frmSaveSheetToDataBase";
            Load += frmSaveSheetToDataBase_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtClassName;
        private Label label1;
        private Button btnSaveToDataBase;
    }
}