namespace Prototype_UI_Layer
{
    partial class frmSelectSheets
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
            cbSheets = new ComboBox();
            label1 = new Label();
            btnConfirm = new Button();
            SuspendLayout();
            // 
            // cbSheets
            // 
            cbSheets.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSheets.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbSheets.FormattingEnabled = true;
            cbSheets.Items.AddRange(new object[] { "All" });
            cbSheets.Location = new Point(196, 81);
            cbSheets.Name = "cbSheets";
            cbSheets.Size = new Size(339, 49);
            cbSheets.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 84);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 1;
            label1.Text = "Select a sheet";
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(629, 64);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(116, 60);
            btnConfirm.TabIndex = 2;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // frmSelectSheets
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(773, 188);
            Controls.Add(btnConfirm);
            Controls.Add(label1);
            Controls.Add(cbSheets);
            Name = "frmSelectSheets";
            Text = "frmSelectSheets";
            Load += frmSelectSheets_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbSheets;
        private Label label1;
        private Button btnConfirm;
    }
}