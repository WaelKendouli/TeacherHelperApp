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
            cbItems = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 76);
            label1.Name = "label1";
            label1.Size = new Size(168, 31);
            label1.TabIndex = 1;
            label1.Text = "ادخل اسم القسم";
            // 
            // btnSaveToDataBase
            // 
            btnSaveToDataBase.Location = new Point(570, 76);
            btnSaveToDataBase.Name = "btnSaveToDataBase";
            btnSaveToDataBase.Size = new Size(218, 64);
            btnSaveToDataBase.TabIndex = 2;
            btnSaveToDataBase.Text = "Select";
            btnSaveToDataBase.UseVisualStyleBackColor = true;
            btnSaveToDataBase.Click += btnSaveToDataBase_Click;
            // 
            // cbItems
            // 
            cbItems.DropDownStyle = ComboBoxStyle.DropDownList;
            cbItems.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbItems.FormattingEnabled = true;
            cbItems.Location = new Point(209, 76);
            cbItems.Name = "cbItems";
            cbItems.Size = new Size(318, 36);
            cbItems.TabIndex = 3;
            // 
            // frmSelectClass
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 231);
            Controls.Add(cbItems);
            Controls.Add(btnSaveToDataBase);
            Controls.Add(label1);
            Name = "frmSelectClass";
            Text = "frmSaveSheetToDataBase";
            Load += frmSaveSheetToDataBase_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnSaveToDataBase;
        private ComboBox cbItems;
    }
}