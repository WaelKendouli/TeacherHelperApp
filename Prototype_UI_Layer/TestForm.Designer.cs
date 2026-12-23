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
            button1 = new AntdUI.Button();
            label1 = new AntdUI.Label();
            button2 = new AntdUI.Button();
            button3 = new AntdUI.Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.HandCursor = Cursors.Arrow;
            button1.IconSvg = "";
            button1.Location = new Point(297, 137);
            button1.Name = "button1";
            button1.Size = new Size(586, 71);
            button1.TabIndex = 0;
            button1.Text = "استخراج ملف اكسل";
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
            // button2
            // 
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(297, 254);
            button2.Name = "button2";
            button2.Size = new Size(586, 70);
            button2.TabIndex = 2;
            button2.Text = "توليد ملف من قاعدة البايانات";
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(297, 371);
            button3.Name = "button3";
            button3.Size = new Size(586, 76);
            button3.TabIndex = 3;
            button3.Text = "التعديل على المعلومات العامة";
            // 
            // TestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(1148, 526);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "TestForm";
            Text = "الرئيسية";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Button button1;
        private AntdUI.Label label1;
        private AntdUI.Button button2;
        private AntdUI.Button button3;
    }
}