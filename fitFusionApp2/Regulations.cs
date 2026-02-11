using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using fitFusionApp2.Models;

namespace fitFusionApp2
{
    public partial class Regulations : Form
    {

        // Helper class to store color pairs
        //private class ColorPair
        //{
        //    public Color BackColor { get; set; }
        //    public Color ForeColor { get; set; }
        //}

        // Dictionary to store original button colors
        private Dictionary<Button, ColorPair> originalButtonColors = new Dictionary<Button, ColorPair>();

        public Regulations()
        {
            InitializeComponent();

            // Setup hover events for buttons

            SetupButtonHoverEvents();
            // Wire up hover events for buttons


            try
            {
                string filePath = Path.Combine(Application.StartupPath, "regulations.txt");
                if (File.Exists(filePath))
                {
                    string fitFusionRegulations = File.ReadAllText(filePath);
                    string formattedRegulations = AddBulletPoints(fitFusionRegulations);

                    txtRegulation_Scroll.Text = formattedRegulations;
                }
                else
                {
                    MessageBox.Show("Regulations file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading regulations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        //*********************************************************************************************************
        // button click events
        //*********************************************************************************************************


        private void btnRegulation_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegulation_Close_Click(object sender, EventArgs e)
        {
            Welcome welcome = new Welcome();
            welcome.Show();
            this.Hide();
        }

        private void btnBackToTop_Click(object sender, EventArgs e)
        {
            txtRegulation_Scroll.SelectionStart = 0;
            txtRegulation_Scroll.SelectionLength = 0;
            txtRegulation_Scroll.ScrollToCaret();

        }

        //*********************************************************************************************************
        // helper methods
        //*********************************************************************************************************

        private string AddBulletPoints(string text)
        {
            // Split the text into separate lines
            string[] lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            StringBuilder formattedText = new StringBuilder();

            foreach (string line in lines)
            {
                // Skip empty lines or preserve section headers (lines without numbers)
                if (string.IsNullOrWhiteSpace(line))
                {
                    formattedText.AppendLine(line);

                }
                else if (line.TrimStart().Length > 0 && char.IsDigit(line.TrimStart()[0]))
                {
                    // Add bullet point to numbered regulation lines
                    formattedText.AppendLine("• " + line);
                }
                else
                {
                    // Keep headers and other lines without modification
                    formattedText.AppendLine(line);
                }
            }

            return formattedText.ToString();
        }

        //*********************************************************************************************************
        // hover effect methods
        //*********************************************************************************************************

        // Setup hover events and store original colors

        private void SetupButtonHoverEvents()
        {
            SetupButtonHover(btnRegulation_Exit);
            SetupButtonHover(btnRegulation_Close);
            SetupButtonHover(btnBackToTop);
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

        // Mouse hover event handlers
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



    }
}
