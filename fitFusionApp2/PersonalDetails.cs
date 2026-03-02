using fitFusionApp2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fitFusionApp2
{
    public partial class PersonalDetails : Form
    {
        public PersonalDetails()
        {
            InitializeComponent();

            // Wire up hover events for buttons
            SetupButtonHoverEvents();
 

            // Wire up event handlers for radio buttons in membership type group
            foreach (Control control in grpMemberShipType.Controls)
            {
                if (control is RadioButton)
                {
                    ((RadioButton)control).CheckedChanged += RadioButton_CheckedChanged;
                }
            }

            // Wire up event handlers for radio buttons in payment method group
            foreach (Control control in grpPaymentMethod.Controls)
            {
                if (control is RadioButton)
                {
                    ((RadioButton)control).CheckedChanged += RadioButton_CheckedChanged;
                }
            }

            // Wire up event handler for checked list box
            chkBoxAdditionalPerks.ItemCheck += chkBoxAdditionalPerks_ItemCheck;

            updateTotalCost();

            // If in edit mode, populate form with fakeMember data
            if (GlobalVariables.editMode && GlobalVariables.fakeMember != null)
            {
                PopulateFormWithMemberData(GlobalVariables.fakeMember);
            }
        }


        //*********************************************************************************************************
        //  EVENTS HANDLERS FOR RADIO BUTTONS AND CHECKED LIST BOX
        //*********************************************************************************************************

        // Event handler for radio button changes
        public void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            updateTotalCost();
        }

        // Event handler for checked list box item changes
        public void chkBoxAdditionalPerks_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Use BeginInvoke to update after the check state has changed
            //this.BeginInvoke(new Action(() => updateTotalCost()));

            // Only use BeginInvoke if the form handle has been created
            if (this.IsHandleCreated)
            {
                this.BeginInvoke(new Action(() => updateTotalCost()));
            }
            else
            {
                // If handle not created yet, we're in initialization - just call directly
                updateTotalCost();
            }
        }

        //*********************************************************************************************************
        // CLICK EVENTS FOR BUTTONS
        //*********************************************************************************************************
        private void btnWelcome_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                else if (control is ComboBox)
                {
                    ((ComboBox)control).SelectedIndex = -1;
                }
                // Handle textboxes inside containers (GroupBox, Panel, etc.)
                else if (control.HasChildren)
                {
                    ClearTextBoxes(control);
                }
            }// end of foreach

            // Reset all radio button options to default
            ResetRadioButtonOptions();
            // Uncheck all additional perks
            ClearAdditionalPerks();

        }
        private void btnWelcome_SignUp_Click(object sender, EventArgs e)
        {
            //   all inputs is not Empty
            if (ValidateInputsIsNotEmpty() && !GlobalVariables.editMode)
            {

                if (!ValidateForename(txtForename.Text) || !ValidateSurname(txtSurName.Text) || !ValidatePhoneNumber(txtTelephone.Text) || !ValidateAge(txtAge.Text) || !ValidatePostCode(txtPostCode.Text) || !ValidateHouseNumber(txtHouseNumber.Text) || !ValidateEmail(txtEmail.Text))
                    return; // Exit if age/ phone number/ postcode/ email verification fails


                Member member = new Member()
                {
                    Forename = txtForename.Text.Trim(),
                    Surname = txtSurName.Text.ToUpper().Trim(),
                    Title = cmbTitle.SelectedItem.ToString(),
                    Age = int.Parse(txtAge.Text.Trim()),
                    PhoneNumber = txtTelephone.Text.Trim(),
                    HouseNumber = txtHouseNumber.Text.Trim(),
                    Street = txtStreet.Text.Trim(),
                    TownCity = txtTownCity.Text.Trim(),
                    PostCode = txtPostCode.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MemberShipType = grpMemberShipType.Controls.OfType<RadioButton>()
                                        .FirstOrDefault(r => r.Checked)?.Text,
                    AdditionalPerks = string.Join(", ", chkBoxAdditionalPerks.CheckedItems.Cast<string>()),
                    PaymentMethod = grpPaymentMethod.Controls.OfType<RadioButton>()
                                        .FirstOrDefault(r => r.Checked)?.Text,
                    TotalPaymentAmount = CalculateMonthlyCost()

                };

                //MessageBox.Show("Member information captured successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // If validation passes, proceed to confirmation form

                Confirmation frmConfirmation = new Confirmation(member);
                frmConfirmation.Show();
                this.Hide();
            }
            else if (GlobalVariables.editMode)
            {
                // Validate inputs before proceeding
                if (!ValidateForename(txtForename.Text) || !ValidateSurname(txtSurName.Text) || 
                    !ValidatePhoneNumber(txtTelephone.Text) || !ValidateAge(txtAge.Text) || 
                    !ValidatePostCode(txtPostCode.Text) || !ValidateHouseNumber(txtHouseNumber.Text) || 
                    !ValidateEmail(txtEmail.Text))
                    return;

                // Create updated member with values from form inputs
                Member updatedMember = new Member()
                {
                    MemberID = GlobalVariables.fakeMember.MemberID, // Preserve the member ID
                    Forename = txtForename.Text.Trim(),
                    Surname = txtSurName.Text.ToUpper().Trim(),
                    Title = cmbTitle.SelectedItem.ToString(),
                    Age = int.Parse(txtAge.Text.Trim()),
                    PhoneNumber = txtTelephone.Text.Trim(),
                    HouseNumber = txtHouseNumber.Text.Trim(),
                    Street = txtStreet.Text.Trim(),
                    TownCity = txtTownCity.Text.Trim(),
                    PostCode = txtPostCode.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    MemberShipType = grpMemberShipType.Controls.OfType<RadioButton>()
                                        .FirstOrDefault(r => r.Checked)?.Text,
                    AdditionalPerks = string.Join(", ", chkBoxAdditionalPerks.CheckedItems.Cast<string>()),
                    PaymentMethod = grpPaymentMethod.Controls.OfType<RadioButton>()
                                        .FirstOrDefault(r => r.Checked)?.Text,
                    TotalPaymentAmount = CalculateMonthlyCost()
                };

                Confirmation frmConfirmation = new Confirmation(updatedMember);
                frmConfirmation.Show();
                this.Hide();
            }
        }


        //*********************************************************************************************************
        // Validation Methods
        //*********************************************************************************************************

        //Method to validate that all required inputs are not empty
        private bool ValidateInputsIsNotEmpty()
        {
            // Validate title combo box
            if (cmbTitle.SelectedIndex == -1)
            {
                ShowErrorMessage("Please select a title.");
                cmbTitle.Focus();
                return false;
            }

            // Get all text boxes and validate
            List<TextBox> textBoxes = GetAllTextBoxes(this);

            foreach (TextBox textBox in textBoxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    string fieldName = GetFieldName(textBox.Name);
                    ShowErrorMessage($"Please enter {fieldName}.");
                    textBox.Focus();
                    return false;
                }
            }

            // Additional validation: Check if at least one radio button is selected in each group
            if (!HasRadioButtonSelected(grpMemberShipType))
            {
                ShowErrorMessage("Please select a membership type.");
                return false;
            }

            if (!HasRadioButtonSelected(grpPaymentMethod))
            {
                ShowErrorMessage("Please select a payment method.");
                return false;
            }

            // All validations passed
            return true;
        }

        // validation for forename - using Regex to ensure only alphabetic characters and spaces are allowed
        private bool ValidateForename(string forenameInput)
        {
            // Forename regex pattern - only letters and spaces allowed
            string forenamePattern = @"^[a-zA-Z\s]+$";

            string forename = forenameInput.Trim();

            if (string.IsNullOrWhiteSpace(forename))
            {
                ShowErrorMessage("Please enter a forename.");
                txtForename.Focus();
                return false;
            }

            if (!Regex.IsMatch(forename, forenamePattern))
            {
                ShowErrorMessage("Please enter a valid forename (letters and spaces only, no numbers or special characters).");
                txtForename.Focus();
                return false;
            }
            return true;
        }

        // validation for surname - using Regex to ensure only alphabetic characters and spaces are allowed, and must be all uppercase
        private bool ValidateSurname(string surnameInput)
        {
            // Surname regex pattern - only letters and spaces allowed
            string surnamePattern = @"^[a-zA-Z\s]+$";

            string surname = surnameInput.Trim();

            if (string.IsNullOrWhiteSpace(surname))
            {
                ShowErrorMessage("Please enter a surname.");
                txtSurName.Focus();
                return false;
            }

            if (!Regex.IsMatch(surname, surnamePattern))
            {
                ShowErrorMessage("Please enter a valid surname (letters and spaces only, no numbers or special characters).");
                txtSurName.Focus();
                return false;
            }

            if (surname != surname.ToUpper())
            {
                ShowErrorMessage("Please enter surname in capital letters only.");
                txtSurName.Focus();
                return false;
            }

            return true;
        }

        // validation for telephone number - using Regex to ensure must be exactly 10 digits
        // no letters, spaces, or special characters allowed
        private bool ValidatePhoneNumber(string phoneInput)
        {
            // Phone number regex pattern - exactly 10 digits
            string phonePattern = @"^\d{10}$";

            string phoneNumber = phoneInput.Trim();

            if (!Regex.IsMatch(phoneNumber, phonePattern))
            {
                ShowErrorMessage("Please enter a valid 10-digit phone number (e.g., 0123456789).");
                txtTelephone.Focus();
                return false;
            }

            return true;
        }

        // validation for age with regex to ensure only numeric values are entered, and age must be between 18 and 199
        private bool ValidateAge(string ageInput)
        {
            // Age regex pattern - 1 to 3 digits
            string agePattern = @"^\d{1,3}$";

            string age = ageInput.Trim();

            if (!Regex.IsMatch(age, agePattern))
            {
                ShowErrorMessage("Please enter a valid age (numeric value only).");
                txtAge.Focus();
                return false;
            }

            // Parse and check if age is less than GlobalVariables.maxAge
            if (int.TryParse(age, out int ageValue))
            {
                if (ageValue < GlobalVariables.minAge)
                {
                    ShowErrorMessage($"Age must be at least {GlobalVariables.minAge}.");
                    txtAge.Focus();
                    return false;
                }

                if (ageValue >= GlobalVariables.maxAge)
                {
                    ShowErrorMessage($"Please enter a valid age (must be less than {GlobalVariables.maxAge}).");
                    txtAge.Focus();
                    return false;
                }
            }
            else
            {
                ShowErrorMessage("Please enter a valid numeric age.");
                txtAge.Focus();
                return false;
            }

            return true;
        }

        // validation for house number - using Regex to ensure only numeric values are allowed
        private bool ValidateHouseNumber(string houseNumberInput)
        {
            // House number regex pattern - only digits allowed
            string houseNumberPattern = @"^\d+$";

            string houseNumber = houseNumberInput.Trim();

            if (string.IsNullOrWhiteSpace(houseNumber))
            {
                ShowErrorMessage("Please enter a house number.");
                txtHouseNumber.Focus();
                return false;
            }

            if (!Regex.IsMatch(houseNumber, houseNumberPattern))
            {
                ShowErrorMessage("Please enter a valid house number (numbers only, no letters or special characters).");
                txtHouseNumber.Focus();
                return false;
            }

            return true;
        }

        // validation for email address
        private bool ValidateEmail(string emailInput)
        {
            // Email regex pattern
            // Format: username@domain.extension
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            string email = emailInput.Trim();

            if (!Regex.IsMatch(email, emailPattern))
            {
                ShowErrorMessage("Please enter a valid email address (e.g., example@email.com).");
                txtEmail.Focus();
                return false;
            }

            return true;

        }


        //validation for UK postcode
        private bool ValidatePostCode(string postcodeInput)
        {
            // UK postcode regex pattern
            // Format: A9 9AA, A99 9AA, A9A 9AA, AA9 9AA, AA99 9AA, AA9A 9AA
            string postCodePattern = @"^[A-Z]{1,2}\d{1,2}[A-Z]?\s?\d[A-Z]{2}$";

            string postCode = postcodeInput.Trim().ToUpper();

            if (!Regex.IsMatch(postCode, postCodePattern))
            {
                ShowErrorMessage("Please enter a valid UK postcode (e.g., SW1A 1AA, M1 1AE, B33 8TH).");
                txtPostCode.Focus();
                return false;
            }

            return true;
        }

        //Helper method to get all text boxes recursively from the form and its child controls
        private List<TextBox> GetAllTextBoxes(Control parentControl)
        {
            List<TextBox> textBoxes = new List<TextBox>();

            foreach (Control control in parentControl.Controls)
            {
                if (control is TextBox)
                {
                    textBoxes.Add((TextBox)control);
                }
                else if (control.HasChildren)
                {
                    textBoxes.AddRange(GetAllTextBoxes(control));
                }
            }

            return textBoxes;
        }

        // Helper method to check if at least one radio button is selected in a given group box
        private bool HasRadioButtonSelected(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is RadioButton && ((RadioButton)control).Checked)
                {
                    return true;
                }
            }
            return false;
        }

        //Helper method to convert control name to friendly field name for error messages
        private string GetFieldName(string controlName)
        {
            // Convert control name to friendly field name
            // Example: txtForename -> "Forename"
            if (controlName.StartsWith("txt"))
            {
                string fieldName = controlName.Substring(3);
                // Add space before capital letters
                return System.Text.RegularExpressions.Regex.Replace(fieldName, "([A-Z])", " $1").Trim();
            }
            return "this field";
        }

        //*********************************************************************************************************
        // Helper Methods
        //*********************************************************************************************************


        // method to clear textboxes recursively
        private void ClearTextBoxes(Control parentControl)
        {
            foreach (Control control in parentControl.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                else if (control.HasChildren)
                {
                    ClearTextBoxes(control);
                }
            }
        }

        // method to reset membership type to peak
        private void ResetRadioButtonOptions()
        {
            foreach (Control control in grpMemberShipType.Controls)
            {
                if (control is RadioButton)
                {
                    RadioButton radio = (RadioButton)control;
                    // Check if this is the peak radio button (adjust the name/text as needed)
                    if (radio.Text.ToLower().Contains("peak") && !radio.Text.ToLower().Contains("off"))
                    {
                        radio.Checked = true;
                    }
                }
            }

            foreach (Control control in grpPaymentMethod.Controls)
            {
                if (control is RadioButton)
                {
                    RadioButton radio = (RadioButton)control;
                    // Check if this is the cash radio button
                    if (radio.Text.ToLower().Contains("cash"))
                    {
                        radio.Checked = true;
                    }
                }
            }
        }

        // method to uncheck all additional perks
        private void ClearAdditionalPerks()
        {
            for (int i = 0; i < chkBoxAdditionalPerks.Items.Count; i++)
            {
                chkBoxAdditionalPerks.SetItemChecked(i, false);
            }
        }

        // method to show error message
        private void ShowErrorMessage(string message, Control controlToFocus = null)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (controlToFocus != null)
            {
                controlToFocus.Focus();
            }

        }
        // method to calculate monthly cost
        private decimal CalculateMonthlyCost()
        {
            decimal totalCost = 0m;

            // Calculate base membership cost
            foreach (Control control in grpMemberShipType.Controls)
            {
                if (control is RadioButton)
                {
                    RadioButton radio = (RadioButton)control;
                    if (radio.Checked)
                    {
                        if (radio.Name == "rdbPeak")
                        {
                            totalCost += GlobalVariables.costPeak;
                        }
                        else if (radio.Name == "rdbOffPeak")
                        { 
                            totalCost += GlobalVariables.costOffPeak;
                        }
                        else if (radio.Name == "rdbStudent")
                        {
                            totalCost+= GlobalVariables.costStudent;
                        }
                        break;
                    }
                }
            }

            // Add additional perks cost
            foreach (int index in chkBoxAdditionalPerks.CheckedIndices)
            {
                string perkName = chkBoxAdditionalPerks.Items[index].ToString().ToLower();

                // Adjust these costs based on your actual perk prices
                if (perkName.Contains("Personal") || perkName.Contains("Trainers") || perkName.Equals("personal trainer"))
                {
                    totalCost += GlobalVariables.personalTrainer;
                }
                else if (perkName.Contains("Spa") || perkName.Contains("Treatments") || perkName.Equals("spa treatments"))
                {
                    totalCost += GlobalVariables.spa;
                }
                else if (perkName.Contains("Guest") || perkName.Contains("Allocation") || perkName.Equals("Guest allocation"))
                {
                    totalCost += GlobalVariables.guestAllocation;
                }
                else if (perkName.Contains("Locker") || perkName.Contains("ON-site") || perkName.Equals("on-site locker"))
                {
                    totalCost += GlobalVariables.onSiteLocker;
                }
                else
                {
                    // Default additional perk cost
                    totalCost += GlobalVariables.defaultPerkCost;
                }
            }

            // Apply direct debit discount
            foreach (Control control in grpPaymentMethod.Controls)
            {
                if (control is RadioButton)
                {
                    RadioButton radio = (RadioButton)control;
                    if (radio.Checked && radio.Name == "rdbDirectDebit")
                    {
                        totalCost = totalCost * GlobalVariables.directDebitDiscount; 
                        break;
                    }
                }
            }

            return totalCost;
        } // end of private decimal CalculateMonthlyCost()
        // method to update the total cost display
        private void updateTotalCost()
        {
            decimal monthlyCost = CalculateMonthlyCost();
            lblMonthlyCost_Result.Text = "£" + monthlyCost.ToString("F2");
        }
        // method to populate form with member data for editing
        public void PopulateFormWithMemberData(Member populatedMember)
        {
            if (populatedMember == null)
                return;

            // Populate title combo box
            if (!string.IsNullOrEmpty(populatedMember.Title))
            {
                int titleIndex = cmbTitle.FindStringExact(populatedMember.Title);
                if (titleIndex != -1)
                    cmbTitle.SelectedIndex = titleIndex;
            }

            // Populate text boxes
            txtForename.Text = populatedMember.Forename ?? string.Empty;
            txtSurName.Text = populatedMember.Surname ?? string.Empty;
            txtAge.Text = populatedMember.Age.ToString();
            txtEmail.Text = populatedMember.Email ?? string.Empty;
            txtTelephone.Text = populatedMember.PhoneNumber ?? string.Empty;
            txtHouseNumber.Text = populatedMember.HouseNumber ?? string.Empty;
            txtStreet.Text = populatedMember.Street ?? string.Empty;
            txtTownCity.Text = populatedMember.TownCity ?? string.Empty;
            txtPostCode.Text = populatedMember.PostCode ?? string.Empty;

            // Select membership type radio button
            if (!string.IsNullOrEmpty(populatedMember.MemberShipType))
            {
                foreach (Control control in grpMemberShipType.Controls)
                {
                    if (control is RadioButton)
                    {
                        RadioButton radio = (RadioButton)control;
                        if (radio.Text.Equals(populatedMember.MemberShipType, StringComparison.OrdinalIgnoreCase))
                        {
                            radio.Checked = true;
                            break;
                        }
                    }
                }
            }

            // Select payment method radio button
            if (!string.IsNullOrEmpty(populatedMember.PaymentMethod))
            {
                foreach (Control control in grpPaymentMethod.Controls)
                {
                    if (control is RadioButton)
                    {
                        RadioButton radio = (RadioButton)control;
                        if (radio.Text.Equals(populatedMember.PaymentMethod, StringComparison.OrdinalIgnoreCase))
                        {
                            radio.Checked = true;
                            break;
                        }
                    }
                }
            }

            // Check additional perks in the checked list box
            if (!string.IsNullOrEmpty(populatedMember.AdditionalPerks))
            {
                // Split the comma-separated perks string
                string[] perks = populatedMember.AdditionalPerks.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string perk in perks)
                {
                    // Find and check matching items in the checked list box
                    for (int i = 0; i < chkBoxAdditionalPerks.Items.Count; i++)
                    {
                        if (chkBoxAdditionalPerks.Items[i].ToString().Equals(perk.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            chkBoxAdditionalPerks.SetItemChecked(i, true);
                        }
                    }
                }
            }

            // Update the total cost display
            updateTotalCost();
        }

        //*********************************************************************************************************
        // button hover Methods
        //*********************************************************************************************************


        // method to setup hover events for all buttons on the form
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

    }// end of  PersonalDetails : Form
}
