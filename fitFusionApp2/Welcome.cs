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
// date of last update: 12 Feb 2026
// time of last update: 11:32AM
// version: 1.0.1
// description: Fit Fusion is a gym management system that allows users to sign up for gym memberships, view regulations, and manage their personal details. The Welcome form serves as the entry point for users, providing options to navigate to different sections of the application, such as signing up for a membership or viewing gym regulations. The form also includes an exit button to close the application. The code handles button click events to facilitate navigation and interaction within the application.
// git hub link: https://github.com/30493763/fitFusionApp2.git


namespace fitFusionApp2
{
    public partial class Welcome : Form
    {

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

        private void btnWelcome_Exit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //*********************************************************************************************************
        // event handlers for button hover effects
        //*********************************************************************************************************

        // Setup hover events and store original colors
        private void SetupButtonHoverEvents()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button)
                {
                    CommonMethods.SetupButtonHover((Button)control);
                }
            }
        }
    }
}
