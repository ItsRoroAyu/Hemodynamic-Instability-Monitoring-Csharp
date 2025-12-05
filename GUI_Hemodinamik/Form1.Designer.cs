namespace GUI_Hemodinamik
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
            label1 = new Label();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox5 = new CheckBox();
            checkBox6 = new CheckBox();
            checkBox7 = new CheckBox();
            checkBox8 = new CheckBox();
            checkBox9 = new CheckBox();
            button1 = new Button();
            lblHasil = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(470, 188);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 1;
            // 
            // checkBox1
            // 
            checkBox1.AccessibleName = "HR Rendah (< 60)";
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(12, 58);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(149, 24);
            checkBox1.TabIndex = 2;
            checkBox1.Text = "HR Rendah (< 60)";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(12, 77);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(141, 24);
            checkBox2.TabIndex = 3;
            checkBox2.Text = "HR Tinggi (> 99)";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(12, 98);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(162, 24);
            checkBox3.TabIndex = 4;
            checkBox3.Text = "SBP Rendah (< 120)";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(12, 119);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(154, 24);
            checkBox4.TabIndex = 5;
            checkBox4.Text = "SBP Tinggi (> 160)";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(12, 139);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(177, 24);
            checkBox5.TabIndex = 6;
            checkBox5.Text = "SpO2 Rendah (< 91%)";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(12, 159);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(119, 24);
            checkBox6.TabIndex = 7;
            checkBox6.Text = "RR Abnormal";
            checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            checkBox7.AutoSize = true;
            checkBox7.Location = new Point(12, 179);
            checkBox7.Name = "checkBox7";
            checkBox7.Size = new Size(117, 24);
            checkBox7.TabIndex = 8;
            checkBox7.Text = "Laktat Tinggi";
            checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            checkBox8.AutoSize = true;
            checkBox8.Location = new Point(12, 199);
            checkBox8.Name = "checkBox8";
            checkBox8.Size = new Size(109, 24);
            checkBox8.TabIndex = 9;
            checkBox8.Text = "Suhu Tinggi";
            checkBox8.UseVisualStyleBackColor = true;
            // 
            // checkBox9
            // 
            checkBox9.AutoSize = true;
            checkBox9.Location = new Point(12, 218);
            checkBox9.Name = "checkBox9";
            checkBox9.Size = new Size(117, 24);
            checkBox9.TabIndex = 10;
            checkBox9.Text = "Suhu Rendah";
            checkBox9.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(470, 387);
            button1.Name = "button1";
            button1.Size = new Size(290, 29);
            button1.TabIndex = 11;
            button1.Text = "CEK KONDISI PASIEN";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblHasil
            // 
            lblHasil.AutoSize = true;
            lblHasil.Location = new Point(5, 387);
            lblHasil.Name = "lblHasil";
            lblHasil.Size = new Size(148, 20);
            lblHasil.TabIndex = 12;
            lblHasil.Text = "Status: MENUNGGU...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblHasil);
            Controls.Add(button1);
            Controls.Add(checkBox9);
            Controls.Add(checkBox8);
            Controls.Add(checkBox7);
            Controls.Add(checkBox6);
            Controls.Add(checkBox5);
            Controls.Add(checkBox4);
            Controls.Add(checkBox3);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private CheckBox checkBox5;
        private CheckBox checkBox6;
        private CheckBox checkBox7;
        private CheckBox checkBox8;
        private CheckBox checkBox9;
        private Button button1;
        private Label lblHasil;
    }
}
