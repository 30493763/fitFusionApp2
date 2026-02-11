using fitFusionApp2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


// aurthor: ching ho, li
// email: 30493763@cityofglacol.ac.uk
// date of last update: 10 Feb 2026
// time of last update: 18:58 pm
// version: 1.0.0
// description: Fit Fusion is a gym management system that allows users to sign up for gym memberships, view regulations, and manage their personal details. The Welcome form serves as the entry point for users, providing options to navigate to different sections of the application, such as signing up for a membership or viewing gym regulations. The form also includes an exit button to close the application. The code handles button click events to facilitate navigation and interaction within the application.
// git hub link: https://github.com/30493763/fitFusionApp2.git


namespace fitFusionApp2
{
    public partial class Welcome : Form
    {
        // Dictionary to store original button colors
        private Dictionary<Button, ColorPair> originalButtonColors = new Dictionary<Button, ColorPair>();

        //private FitFusionContext context;
        public Welcome()
        {
            InitializeComponent();

            // Setup hover events for buttons
            SetupButtonHoverEvents();
        }

        //*********************************************************************************************************
        // CLICK EVENTS FOR BUTTONS
        //*********************************************************************************************************
        private void btnWelcome_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWelcome_Regulation_Click(object sender, EventArgs e)
        {
            Regulations frmRegulations = new Regulations();
            frmRegulations.Show();
            this.Hide();
        }

        private void btnWelcome_SignUp_Click(object sender, EventArgs e)
        {
            PersonalDetails frmPersonalDetails = new PersonalDetails();
            frmPersonalDetails.Show();
            this.Hide();
        }

        //private void Welcome_Load(object sender, EventArgs e)
        //{
        //    context = new FitFusionContext();

        //}

        private void btnWelcome_Exit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //*********************************************************************************************************
        // event handlers for button hover effects
        //*********************************************************************************************************
        private void SetupButtonHoverEvents()
        {
            SetupButtonHover(btnWelcome_Exit);
            SetupButtonHover(btnWelcome_Regulation);
            SetupButtonHover(btnWelcome_SignUp);
        }

        // Setup hover events and store original colors
        private void SetupButtonHover(Button btn)
        {
            originalButtonColors[btn] = new ColorPair
            {
                BackColor = btn.BackColor,
                ForeColor = btn.ForeColor
            };

            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;
        }

        // Mouse hover event handlers
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && originalButtonColors.ContainsKey(btn))
            {
                // Invert colors
                btn.BackColor = originalButtonColors[btn].ForeColor;
                btn.ForeColor = originalButtonColors[btn].BackColor;
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && originalButtonColors.ContainsKey(btn))
            {
                // Restore original colors
                btn.BackColor = originalButtonColors[btn].BackColor;
                btn.ForeColor = originalButtonColors[btn].ForeColor;
            }
        }

        // Helper class to store color pairs
        private class ColorPair
        {
            public Color BackColor { get; set; }
            public Color ForeColor { get; set; }
        }

        //private void Welcome_Load_1(object sender, EventArgs e)
        //{
        //    //context = new FitFusionContext();
        //    //btnWelcome_Exit.FlatStyle = FlatStyle.Flat;
        //    //btnWelcome_Exit.FlatAppearance.BorderSize = 0;
        //}
    }
}
