namespace Modul3_update_103082400008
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
            this.label_pertanyaan = new System.Windows.Forms.Label();
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.labelJawaban = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label_pertanyaan
            // 
            this.label_pertanyaan.AutoSize = true;
            this.label_pertanyaan.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_pertanyaan.Location = new System.Drawing.Point(144, 60);
            this.label_pertanyaan.Name = "label_pertanyaan";
            this.label_pertanyaan.Size = new System.Drawing.Size(530, 25);
            this.label_pertanyaan.TabIndex = 0;
            this.label_pertanyaan.Text = "APA BRAND MOBIL YANG BERASAL DARI JEPANG?";
            this.label_pertanyaan.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnA
            // 
            this.btnA.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnA.Location = new System.Drawing.Point(36, 170);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(146, 96);
            this.btnA.TabIndex = 1;
            this.btnA.Text = "A. LEXUS";
            this.btnA.UseVisualStyleBackColor = true;
            this.btnA.Click += new System.EventHandler(this.btnA_Click);
            // 
            // btnB
            // 
            this.btnB.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnB.Location = new System.Drawing.Point(230, 170);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(146, 96);
            this.btnB.TabIndex = 2;
            this.btnB.Text = "B. MERCY";
            this.btnB.UseVisualStyleBackColor = true;
            this.btnB.Click += new System.EventHandler(this.btnB_Click);
            // 
            // btnC
            // 
            this.btnC.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC.Location = new System.Drawing.Point(420, 170);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(146, 96);
            this.btnC.TabIndex = 3;
            this.btnC.Text = "C. FORD";
            this.btnC.UseVisualStyleBackColor = true;
            this.btnC.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnD
            // 
            this.btnD.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnD.Location = new System.Drawing.Point(615, 170);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(146, 96);
            this.btnD.TabIndex = 4;
            this.btnD.Text = "D. VOLVO";
            this.btnD.UseVisualStyleBackColor = true;
            this.btnD.Click += new System.EventHandler(this.btnD_Click);
            // 
            // labelJawaban
            // 
            this.labelJawaban.AutoSize = true;
            this.labelJawaban.BackColor = System.Drawing.SystemColors.ControlLight;
            this.labelJawaban.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelJawaban.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.labelJawaban.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelJawaban.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelJawaban.Location = new System.Drawing.Point(318, 335);
            this.labelJawaban.Name = "labelJawaban";
            this.labelJawaban.Size = new System.Drawing.Size(162, 27);
            this.labelJawaban.TabIndex = 5;
            this.labelJawaban.Text = "Benar / Salah ?";
            this.labelJawaban.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelJawaban);
            this.Controls.Add(this.btnD);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.btnA);
            this.Controls.Add(this.label_pertanyaan);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_pertanyaan;
        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Label labelJawaban;
    }
}

