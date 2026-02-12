using fitFusionApp2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fitFusionApp2.Models
{
    public static class CommonMethods
    {
        public static void SetupButtonHover(Button btn)
        {
            GlobalVariables.originalButtonColors[btn] = new ColorPair
            {
                BackColor = btn.BackColor,
                ForeColor = btn.ForeColor
            };

            btn.MouseEnter += Button_MouseEnter;
            btn.MouseLeave += Button_MouseLeave;
        }// end of public static void SetupButtonHover(Button btn)

        private static void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && GlobalVariables.originalButtonColors.ContainsKey(btn))
            {
                // Invert colors
                btn.BackColor = GlobalVariables.originalButtonColors[btn].ForeColor;
                btn.ForeColor = GlobalVariables.originalButtonColors[btn].BackColor;
                btn.Cursor = Cursors.Hand;
            }
        }// end of Button_MouseEnter

        private static void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && GlobalVariables.originalButtonColors.ContainsKey(btn))
            {
                // Restore original colors
                btn.BackColor = GlobalVariables.originalButtonColors[btn].BackColor;
                btn.ForeColor = GlobalVariables.originalButtonColors[btn].ForeColor;
                btn.Cursor = Cursors.Default;
            }
        } // end of Button_MouseLeave

    } // end of public static class CommonMethods
}
