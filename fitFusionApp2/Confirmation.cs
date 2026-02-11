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

        // Helper class to store color pairs
        //private class ColorPair
        //{
        //    public Color BackColor { get; set; }
        //    public Color ForeColor { get; set; }

        //}

        // Dictionary to store original button colors
        private Dictionary<Button, ColorPair> originalButtonColors = new Dictionary<Button, ColorPair>();

        // Store original button colors
        private Color btnExitOriginalBackColor;
        private Color btnExitOriginalForeColor;
        private Color btnConfirmOriginalBackColor;
        private Color btnConfirmOriginalForeColor;
        private Color btnAmendOriginalBackColor;
        private Color btnAmendOriginalForeColor;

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
            originalButtonColors[btn] = new ColorPair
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
            if (btn != null && originalButtonColors.ContainsKey(btn))
            {
                // Invert colors
                btn.BackColor = originalButtonColors[btn].ForeColor;
                btn.ForeColor = originalButtonColors[btn].BackColor;
                btn.Cursor = Cursors.Hand;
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
                btn.Cursor = Cursors.Default;
            }

        }
        //private void SetupButtonHoverEvents()
        //{
        //    // Store original colors for btnWelcome_Exit
        //    btnExitOriginalBackColor = btnWelcome_Exit.BackColor;
        //    btnExitOriginalForeColor = btnWelcome_Exit.ForeColor;
        //    btnWelcome_Exit.MouseEnter += BtnWelcome_Exit_MouseEnter;
        //    btnWelcome_Exit.MouseLeave += BtnWelcome_Exit_MouseLeave;

        //    // Store original colors for btnConfirm
        //    btnConfirmOriginalBackColor = btnConfirm.BackColor;
        //    btnConfirmOriginalForeColor = btnConfirm.ForeColor;
        //    btnConfirm.MouseEnter += BtnConfirm_MouseEnter;
        //    btnConfirm.MouseLeave += BtnConfirm_MouseLeave;

        //    // Store original colors for btnAmend
        //    btnAmendOriginalBackColor = btnAmend.BackColor;
        //    btnAmendOriginalForeColor = btnAmend.ForeColor;
        //    btnAmend.MouseEnter += BtnAmend_MouseEnter;
        //    btnAmend.MouseLeave += BtnAmend_MouseLeave;
        //}

        //// btnWelcome_Exit hover events
        //private void BtnWelcome_Exit_MouseEnter(object sender, EventArgs e)
        //{
        //    btnWelcome_Exit.BackColor = btnExitOriginalForeColor;
        //    btnWelcome_Exit.ForeColor = btnExitOriginalBackColor;
        //}

        //private void BtnWelcome_Exit_MouseLeave(object sender, EventArgs e)
        //{
        //    btnWelcome_Exit.BackColor = btnExitOriginalBackColor;
        //    btnWelcome_Exit.ForeColor = btnExitOriginalForeColor;
        //}

        //// btnConfirm hover events
        //private void BtnConfirm_MouseEnter(object sender, EventArgs e)
        //{
        //    btnConfirm.BackColor = btnConfirmOriginalForeColor;
        //    btnConfirm.ForeColor = btnConfirmOriginalBackColor;
        //}

        //private void BtnConfirm_MouseLeave(object sender, EventArgs e)
        //{
        //    btnConfirm.BackColor = btnConfirmOriginalBackColor;
        //    btnConfirm.ForeColor = btnConfirmOriginalForeColor;
        //}

        //// btnAmend hover events
        //private void BtnAmend_MouseEnter(object sender, EventArgs e)
        //{
        //    btnAmend.BackColor = btnAmendOriginalForeColor;
        //    btnAmend.ForeColor = btnAmendOriginalBackColor;
        //}

        //private void BtnAmend_MouseLeave(object sender, EventArgs e)
        //{
        //    btnAmend.BackColor = btnAmendOriginalBackColor;
        //    btnAmend.ForeColor = btnAmendOriginalForeColor;
        //}


    }
}
