namespace fitFusionApp2
{
    partial class Welcome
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
            this.components = new System.ComponentModel.Container();
            this.btnWelcome_Regulation = new System.Windows.Forms.Button();
            this.btnWelcome_SignUp = new System.Windows.Forms.Button();
            this.btnWelcome_Exit = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // btnWelcome_Regulation
            // 
            this.btnWelcome_Regulation.BackColor = System.Drawing.Color.MediumPurple;
            this.btnWelcome_Regulation.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnWelcome_Regulation.FlatAppearance.BorderSize = 5;
            this.btnWelcome_Regulation.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWelcome_Regulation.ForeColor = System.Drawing.SystemColors.Control;
            this.btnWelcome_Regulation.Location = new System.Drawing.Point(53, 620);
            this.btnWelcome_Regulation.Margin = new System.Windows.Forms.Padding(4);
            this.btnWelcome_Regulation.Name = "btnWelcome_Regulation";
            this.btnWelcome_Regulation.Size = new System.Drawing.Size(267, 60);
            this.btnWelcome_Regulation.TabIndex = 0;
            this.btnWelcome_Regulation.Text = "REGULATION";
            this.btnWelcome_Regulation.UseVisualStyleBackColor = false;
            this.btnWelcome_Regulation.Click += new System.EventHandler(this.btnWelcome_Regulation_Click);
            // 
            // btnWelcome_SignUp
            // 
            this.btnWelcome_SignUp.BackColor = System.Drawing.Color.MediumPurple;
            this.btnWelcome_SignUp.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnWelcome_SignUp.FlatAppearance.BorderSize = 5;
            this.btnWelcome_SignUp.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWelcome_SignUp.ForeColor = System.Drawing.Color.Orange;
            this.btnWelcome_SignUp.Location = new System.Drawing.Point(720, 620);
            this.btnWelcome_SignUp.Margin = new System.Windows.Forms.Padding(4);
            this.btnWelcome_SignUp.Name = "btnWelcome_SignUp";
            this.btnWelcome_SignUp.Size = new System.Drawing.Size(267, 57);
            this.btnWelcome_SignUp.TabIndex = 1;
            this.btnWelcome_SignUp.Text = "SIGN UP";
            this.btnWelcome_SignUp.UseVisualStyleBackColor = false;
            this.btnWelcome_SignUp.Click += new System.EventHandler(this.btnWelcome_SignUp_Click);
            // 
            // btnWelcome_Exit
            // 
            this.btnWelcome_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWelcome_Exit.BackColor = System.Drawing.SystemColors.WindowText;
            this.btnWelcome_Exit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnWelcome_Exit.FlatAppearance.BorderSize = 0;
            this.btnWelcome_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWelcome_Exit.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWelcome_Exit.ForeColor = System.Drawing.SystemColors.Control;
            this.btnWelcome_Exit.Location = new System.Drawing.Point(995, 10);
            this.btnWelcome_Exit.Margin = new System.Windows.Forms.Padding(4);
            this.btnWelcome_Exit.Name = "btnWelcome_Exit";
            this.btnWelcome_Exit.Size = new System.Drawing.Size(30, 30);
            this.btnWelcome_Exit.TabIndex = 2;
            this.btnWelcome_Exit.Text = "X";
            this.btnWelcome_Exit.UseVisualStyleBackColor = false;
            this.btnWelcome_Exit.Click += new System.EventHandler(this.btnWelcome_Exit_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // Welcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = global::fitFusionApp2.Properties.Resources.fitFusionLogoBlackBkg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1045, 690);
            this.Controls.Add(this.btnWelcome_Exit);
            this.Controls.Add(this.btnWelcome_SignUp);
            this.Controls.Add(this.btnWelcome_Regulation);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Welcome";
            this.Text = "WELCOME";
            //this.Load += new System.EventHandler(this.Welcome_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnWelcome_Regulation;
        private System.Windows.Forms.Button btnWelcome_SignUp;
        private System.Windows.Forms.Button btnWelcome_Exit;
        private System.Windows.Forms.ImageList imageList1;
    }
}

