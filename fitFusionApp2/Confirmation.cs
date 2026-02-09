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
        public Confirmation(  )
        {
            InitializeComponent();
        }

        private void Confirmation_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'fitFusionConnectionv2DataSet.Members' table. You can move, or remove it, as needed.
            this.membersTableAdapter1.Fill(this.fitFusionConnectionv2DataSet.Members);
            // TODO: This line of code loads data into the 'fitFusionDBv2DataSet.Members' table. You can move, or remove it, as needed.
            this.membersTableAdapter.Fill(this.fitFusionDBv2DataSet.Members);

        }

        private void btnWelcome_Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
