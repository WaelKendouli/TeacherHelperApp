namespace Prototype_UI_Layer
{
    partial class frmSelectClass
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
            label1 = new Label();
            btnSaveToDataBase = new Button();
            txtInput = new AntdUI.Input();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 31);
            label1.Name = "label1";
            label1.Size = new Size(168, 31);
            label1.TabIndex = 1;
            label1.Text = "ادخل اسم القسم";
            // 
            // btnSaveToDataBase
            // 
            btnSaveToDataBase.Location = new Point(537, 18);
            btnSaveToDataBase.Name = "btnSaveToDataBase";
            btnSaveToDataBase.Size = new Size(218, 64);
            btnSaveToDataBase.TabIndex = 2;
            btnSaveToDataBase.Text = "Select";
            btnSaveToDataBase.UseVisualStyleBackColor = true;
            btnSaveToDataBase.Click += btnSaveToDataBase_Click;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(221, 13);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(279, 59);
            txtInput.TabIndex = 5;
            // 
            // frmSelectClass
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 113);
            Controls.Add(txtInput);
            Controls.Add(btnSaveToDataBase);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSelectClass";
            Text = "frmSaveSheetToDataBase";
            Load += frmSaveSheetToDataBase_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnSaveToDataBase;
        private AntdUI.Input txtInput;
    }
}