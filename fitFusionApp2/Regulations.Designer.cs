namespace fitFusionApp2
{
    partial class Regulations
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
            this.btnRegulation_Exit = new System.Windows.Forms.Button();
            this.btnBackToTop = new System.Windows.Forms.Button();
            this.btnRegulation_Close = new System.Windows.Forms.Button();
            this.txtRegulation_Scroll = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnRegulation_Exit
            // 
            this.btnRegulation_Exit.BackColor = System.Drawing.SystemColors.WindowText;
            this.btnRegulation_Exit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnRegulation_Exit.FlatAppearance.BorderSize = 0;
            this.btnRegulation_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegulation_Exit.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10F);
            this.btnRegulation_Exit.ForeColor = System.Drawing.SystemColors.Control;
            this.btnRegulation_Exit.Location = new System.Drawing.Point(995, 10);
            this.btnRegulation_Exit.Margin = new System.Windows.Forms.Padding(4);
            this.btnRegulation_Exit.Name = "btnRegulation_Exit";
            this.btnRegulation_Exit.Size = new System.Drawing.Size(30, 30);
            this.btnRegulation_Exit.TabIndex = 5;
            this.btnRegulation_Exit.Text = "X";
            this.btnRegulation_Exit.UseVisualStyleBackColor = false;
            this.btnRegulation_Exit.Click += new System.EventHandler(this.btnRegulation_Exit_Click);
            // 
            // btnBackToTop
            // 
            this.btnBackToTop.BackColor = System.Drawing.Color.MediumPurple;
            this.btnBackToTop.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToTop.ForeColor = System.Drawing.SystemColors.Control;
            this.btnBackToTop.Location = new System.Drawing.Point(720, 620);
            this.btnBackToTop.Margin = new System.Windows.Forms.Padding(4);
            this.btnBackToTop.Name = "btnBackToTop";
            this.btnBackToTop.Size = new System.Drawing.Size(267, 57);
            this.btnBackToTop.TabIndex = 4;
            this.btnBackToTop.Text = "BACK TO TOP";
            this.btnBackToTop.UseVisualStyleBackColor = false;
            this.btnBackToTop.Click += new System.EventHandler(this.btnBackToTop_Click);
            // 
            // btnRegulation_Close
            // 
            this.btnRegulation_Close.BackColor = System.Drawing.Color.MediumPurple;
            this.btnRegulation_Close.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnRegulation_Close.FlatAppearance.BorderSize = 5;
            this.btnRegulation_Close.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegulation_Close.ForeColor = System.Drawing.SystemColors.Control;
            this.btnRegulation_Close.Location = new System.Drawing.Point(53, 620);
            this.btnRegulation_Close.Margin = new System.Windows.Forms.Padding(4);
            this.btnRegulation_Close.Name = "btnRegulation_Close";
            this.btnRegulation_Close.Size = new System.Drawing.Size(267, 60);
            this.btnRegulation_Close.TabIndex = 3;
            this.btnRegulation_Close.Text = "BACK TO MAIN";
            this.btnRegulation_Close.UseVisualStyleBackColor = false;
            this.btnRegulation_Close.Click += new System.EventHandler(this.btnRegulation_Close_Click);
            // 
            // txtRegulation_Scroll
            // 
            this.txtRegulation_Scroll.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegulation_Scroll.Location = new System.Drawing.Point(53, 23);
            this.txtRegulation_Scroll.Multiline = true;
            this.txtRegulation_Scroll.Name = "txtRegulation_Scroll";
            this.txtRegulation_Scroll.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRegulation_Scroll.Size = new System.Drawing.Size(934, 590);
            this.txtRegulation_Scroll.TabIndex = 7;
            // 
            // Regulations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1045, 690);
            this.Controls.Add(this.txtRegulation_Scroll);
            this.Controls.Add(this.btnRegulation_Exit);
            this.Controls.Add(this.btnBackToTop);
            this.Controls.Add(this.btnRegulation_Close);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Regulations";
            this.Text = "REGULATIONS";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnRegulation_Exit;
        private System.Windows.Forms.Button btnBackToTop;
        private System.Windows.Forms.Button btnRegulation_Close;
        private System.Windows.Forms.TextBox txtRegulation_Scroll;
    }
}