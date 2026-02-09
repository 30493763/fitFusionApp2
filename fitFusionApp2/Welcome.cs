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

namespace fitFusionApp2
{
    public partial class Welcome : Form
    {
        private FitFusionContext context;
        public Welcome()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Member mem = new Member()
            //{
            //    Name = "dana"
            //};

            //Member mem1 = new Member()
            //{
            //    Name = "METHEW"
            //};

            //context.Members.Add(mem);
            //context.Members.Add(mem1);
            //context.SaveChanges();


            //Confirmation frmConfirmation = new Confirmation();
            //frmConfirmation.Show();
            //this.Hide();

            //PersonalDetails frmPersonalDetails = new PersonalDetails();
            //frmPersonalDetails.Show();
            //this.Hide();
        }



        private void btnWelcome_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWelcome_Regulation_Click(object sender, EventArgs e)
        {
            //frmRegulation regulation = new frmRegulation();
            //regulation.ShowDialog();
            //this.Hide();
            Regulations frmRegulations = new Regulations();
            frmRegulations.Show();
            this.Hide();
        }

        private void btnWelcome_SignUp_Click(object sender, EventArgs e)
        {
            //frmSignUp signUp = new frmSignUp();
            //signUp.ShowDialog();
            //this.Hide();

            //Confirmation frmConfirmation = new Confirmation();
            //frmConfirmation.Show();
            //this.Hide();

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

        private void Welcome_Load_1(object sender, EventArgs e)
        {
            context = new FitFusionContext();
            btnWelcome_Exit.FlatStyle = FlatStyle.Flat;
            btnWelcome_Exit.FlatAppearance.BorderSize = 0;
        }
    }
}
