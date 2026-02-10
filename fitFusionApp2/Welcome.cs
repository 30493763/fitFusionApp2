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
        // Store original button colors
        private Color btnExitOriginalBackColor;
        private Color btnExitOriginalForeColor;
        private Color btnRegulationOriginalBackColor;
        private Color btnRegulationOriginalForeColor;
        private Color btnSignUpOriginalBackColor;
        private Color btnSignUpOriginalForeColor;

        private FitFusionContext context;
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

        private void Welcome_Load(object sender, EventArgs e)
        {
            context = new FitFusionContext();

        }

        private void btnWelcome_Exit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //*********************************************************************************************************
        // event handlers for button hover effects
        //*********************************************************************************************************
        private void SetupButtonHoverEvents()
        {
            // Store original colors for btnWelcome_Exit
            btnExitOriginalBackColor = btnWelcome_Exit.BackColor;
            btnExitOriginalForeColor = btnWelcome_Exit.ForeColor;
            btnWelcome_Exit.MouseEnter += BtnWelcome_Exit_MouseEnter;
            btnWelcome_Exit.MouseLeave += BtnWelcome_Exit_MouseLeave;

            // Store original colors for btnWelcome_Regulation
            btnRegulationOriginalBackColor = btnWelcome_Regulation.BackColor;
            btnRegulationOriginalForeColor = btnWelcome_Regulation.ForeColor;
            btnWelcome_Regulation.MouseEnter += BtnWelcome_Regulation_MouseEnter;
            btnWelcome_Regulation.MouseLeave += BtnWelcome_Regulation_MouseLeave;

            // Store original colors for btnWelcome_SignUp
            btnSignUpOriginalBackColor = btnWelcome_SignUp.BackColor;
            btnSignUpOriginalForeColor = btnWelcome_SignUp.ForeColor;
            btnWelcome_SignUp.MouseEnter += BtnWelcome_SignUp_MouseEnter;
            btnWelcome_SignUp.MouseLeave += BtnWelcome_SignUp_MouseLeave;
        }

        // btnWelcome_Exit hover events
        private void BtnWelcome_Exit_MouseEnter(object sender, EventArgs e)
        {
            btnWelcome_Exit.BackColor = btnExitOriginalForeColor;
            btnWelcome_Exit.ForeColor = btnExitOriginalBackColor;
        }

        private void BtnWelcome_Exit_MouseLeave(object sender, EventArgs e)
        {
            btnWelcome_Exit.BackColor = btnExitOriginalBackColor;
            btnWelcome_Exit.ForeColor = btnExitOriginalForeColor;
        }

        // btnWelcome_Regulation hover events
        private void BtnWelcome_Regulation_MouseEnter(object sender, EventArgs e)
        {
            btnWelcome_Regulation.BackColor = btnRegulationOriginalForeColor;
            btnWelcome_Regulation.ForeColor = btnRegulationOriginalBackColor;
        }

        private void BtnWelcome_Regulation_MouseLeave(object sender, EventArgs e)
        {
            btnWelcome_Regulation.BackColor = btnRegulationOriginalBackColor;
            btnWelcome_Regulation.ForeColor = btnRegulationOriginalForeColor;
        }

        // btnWelcome_SignUp hover events
        private void BtnWelcome_SignUp_MouseEnter(object sender, EventArgs e)
        {
            btnWelcome_SignUp.BackColor = btnSignUpOriginalForeColor;
            btnWelcome_SignUp.ForeColor = btnSignUpOriginalBackColor;
        }

        private void BtnWelcome_SignUp_MouseLeave(object sender, EventArgs e)
        {
            btnWelcome_SignUp.BackColor = btnSignUpOriginalBackColor;
            btnWelcome_SignUp.ForeColor = btnSignUpOriginalForeColor;
        }

        //private void Welcome_Load_1(object sender, EventArgs e)
        //{
        //    //context = new FitFusionContext();
        //    //btnWelcome_Exit.FlatStyle = FlatStyle.Flat;
        //    //btnWelcome_Exit.FlatAppearance.BorderSize = 0;
        //}
    }
}
