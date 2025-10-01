namespace SimpleCalculator
{
    partial class Form1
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.calculateBtn = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.additionRdBtn = new System.Windows.Forms.RadioButton();
            this.subtractRdBtn = new System.Windows.Forms.RadioButton();
            this.multRdBtn = new System.Windows.Forms.RadioButton();
            this.divideRdBtn = new System.Windows.Forms.RadioButton();
            this.powerRdBtn = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(241, 98);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(145, 20);
            this.textBox1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(109, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Please enter first number:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(90, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Please enter second number:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(241, 147);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(145, 20);
            this.textBox2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(195, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Result:";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(241, 195);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(145, 20);
            this.textBox3.TabIndex = 4;
            // 
            // calculateBtn
            // 
            this.calculateBtn.BackColor = System.Drawing.SystemColors.Highlight;
            this.calculateBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.calculateBtn.Location = new System.Drawing.Point(150, 267);
            this.calculateBtn.Name = "calculateBtn";
            this.calculateBtn.Size = new System.Drawing.Size(206, 68);
            this.calculateBtn.TabIndex = 6;
            this.calculateBtn.Text = "Calculate";
            this.calculateBtn.UseVisualStyleBackColor = false;
            this.calculateBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.powerRdBtn);
            this.groupBox1.Controls.Add(this.divideRdBtn);
            this.groupBox1.Controls.Add(this.multRdBtn);
            this.groupBox1.Controls.Add(this.subtractRdBtn);
            this.groupBox1.Controls.Add(this.additionRdBtn);
            this.groupBox1.Location = new System.Drawing.Point(469, 91);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 243);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Functions";
            // 
            // additionRdBtn
            // 
            this.additionRdBtn.AutoSize = true;
            this.additionRdBtn.Location = new System.Drawing.Point(21, 46);
            this.additionRdBtn.Name = "additionRdBtn";
            this.additionRdBtn.Size = new System.Drawing.Size(63, 17);
            this.additionRdBtn.TabIndex = 0;
            this.additionRdBtn.TabStop = true;
            this.additionRdBtn.Text = "Addition";
            this.additionRdBtn.UseVisualStyleBackColor = true;
            // 
            // subtractRdBtn
            // 
            this.subtractRdBtn.AutoSize = true;
            this.subtractRdBtn.Location = new System.Drawing.Point(21, 88);
            this.subtractRdBtn.Name = "subtractRdBtn";
            this.subtractRdBtn.Size = new System.Drawing.Size(65, 17);
            this.subtractRdBtn.TabIndex = 1;
            this.subtractRdBtn.TabStop = true;
            this.subtractRdBtn.Text = "Subtract";
            this.subtractRdBtn.UseVisualStyleBackColor = false;
            this.subtractRdBtn.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // multRdBtn
            // 
            this.multRdBtn.AutoSize = true;
            this.multRdBtn.Location = new System.Drawing.Point(21, 129);
            this.multRdBtn.Name = "multRdBtn";
            this.multRdBtn.Size = new System.Drawing.Size(60, 17);
            this.multRdBtn.TabIndex = 2;
            this.multRdBtn.TabStop = true;
            this.multRdBtn.Text = "Multiply";
            this.multRdBtn.UseVisualStyleBackColor = true;
            // 
            // divideRdBtn
            // 
            this.divideRdBtn.AutoSize = true;
            this.divideRdBtn.Location = new System.Drawing.Point(21, 166);
            this.divideRdBtn.Name = "divideRdBtn";
            this.divideRdBtn.Size = new System.Drawing.Size(55, 17);
            this.divideRdBtn.TabIndex = 3;
            this.divideRdBtn.TabStop = true;
            this.divideRdBtn.Text = "Divide";
            this.divideRdBtn.UseVisualStyleBackColor = true;
            // 
            // powerRdBtn
            // 
            this.powerRdBtn.AutoSize = true;
            this.powerRdBtn.Location = new System.Drawing.Point(21, 202);
            this.powerRdBtn.Name = "powerRdBtn";
            this.powerRdBtn.Size = new System.Drawing.Size(55, 17);
            this.powerRdBtn.TabIndex = 4;
            this.powerRdBtn.TabStop = true;
            this.powerRdBtn.Text = "Power";
            this.powerRdBtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.calculateBtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button calculateBtn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton powerRdBtn;
        private System.Windows.Forms.RadioButton divideRdBtn;
        private System.Windows.Forms.RadioButton multRdBtn;
        private System.Windows.Forms.RadioButton subtractRdBtn;
        private System.Windows.Forms.RadioButton additionRdBtn;
    }
}

