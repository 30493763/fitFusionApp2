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
using System.Data.Entity;


namespace fitFusionApp2
{
    public partial class Confirmation : Form
    {

        private FitFusionContext context;
        private Member member;

        public Confirmation(Member partialMember)
        {
            InitializeComponent();
            this.member = partialMember;
            context = new FitFusionContext();

            // Set fixed width for additional perks label
            lblConfirmation_AdditionalPerks_Selected.Width = 200;

            // Store original colors and attach hover events
            SetupButtonHoverEvents();


            // Populate member info
            PopulateMemberInfo(member);
        }

        //*********************************************************************************************************
        // CLICK EVENTS FOR BUTTONS
        //*********************************************************************************************************

        private void btnWelcome_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAmend_Click(object sender, EventArgs e)
        {
            PersonalDetails frmPersonalDetails = new PersonalDetails();
            frmPersonalDetails.Show();
            frmPersonalDetails.PopulateFormWithMemberData(member);
            this.Close();

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Is all the information correct?",
                "Confirm Sign Up",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    context.Members.Add(member);
                    context.SaveChanges();

                    MessageBox.Show(
                        "Registration successful! Welcome to FitFusion!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh the grid to show the new member
                    LoadMembersFromContext();

                    // Navigate to welcome screen or close form
                    //Welcome welcome = new Welcome();
                    //welcome.Show();
                    //this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error saving member information: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnConfirmation_BackToMain_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Close();
        }

        //*********************************************************************************************************
        // helper methods
        //*********************************************************************************************************

        private void PopulateMemberInfo(Member member)
        {
            lblConfirmation_Title.Text = member.Title;
            lblConfirmation_name.Text = member.Forename + " " + member.Surname;
            lblConfirmation_Email.Text = member.Email;

            lblConfirmation_MemberShipType_Selected.Text = member.MemberShipType;
            lblConfirmation_MonthlyCost_Amount.Text = "£" + member.TotalPaymentAmount.ToString("F2");
            lblConfirmation_AdditionalPerks_Selected.Text = member.AdditionalPerks;
            //}
        }

        //*********************************************************************************************************
        // event handler for form load - loads data into the datasets for the members tables (if needed for any reason)
        //*********************************************************************************************************
        private void Confirmation_Load(object sender, EventArgs e)
        {
            // Load members from Entity Framework context instead of TableAdapters
            LoadMembersFromContext();
        }

        private void LoadMembersFromContext()
        {
            try
            {
                // Load members from the database using Entity Framework, ordered by most recent first
                var members = context.Members
                    .OrderByDescending(m => m.MemberID)
                    .ToList();
                
                // Unbind from the old DataSet binding sources
                dataGridView1.DataSource = null;
                
                // Bind directly to the Entity Framework data
                dataGridView1.DataSource = members;
                
                // Optional: Customize column headers or visibility
                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["memberIDDataGridViewTextBoxColumn"].HeaderText = "Member ID";
                    dataGridView1.Columns["memberShipTypeDataGridViewTextBoxColumn"].HeaderText = "Membership Type";
                    dataGridView1.Columns["totalPaymentAmountDataGridViewTextBoxColumn"].HeaderText = "Monthly Cost";
                    dataGridView1.Columns["totalPaymentAmountDataGridViewTextBoxColumn"].DefaultCellStyle.Format = "C2"; // Currency format
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading member data: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //*********************************************************************************************************
        // event handlers for button hover effects
        //*********************************************************************************************************

        private void SetupButtonHoverEvents()
        {
            SetupButtonHover(btnWelcome_Exit);
            SetupButtonHover(btnConfirm);
            SetupButtonHover(btnAmend);
            SetupButtonHover(btnConfirmation_BackToMain);
        }
        private void SetupButtonHover(Button btn)
        {
            GlobalVariables.originalButtonColors[btn] = new ColorPair
            {
                BackColor = btn.BackColor,
                ForeColor = btn.ForeColor
            };

            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;

        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && GlobalVariables.originalButtonColors.ContainsKey(btn))
            {
                // Invert colors
                btn.BackColor = GlobalVariables.originalButtonColors[btn].ForeColor;
                btn.ForeColor = GlobalVariables.originalButtonColors[btn].BackColor;
                btn.Cursor = Cursors.Hand;
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && GlobalVariables.originalButtonColors.ContainsKey(btn))
            {
                // Restore original colors
                btn.BackColor = GlobalVariables.originalButtonColors[btn].BackColor;
                btn.ForeColor = GlobalVariables.originalButtonColors[btn].ForeColor;
                btn.Cursor = Cursors.Default;
            }

        }

    }
}
