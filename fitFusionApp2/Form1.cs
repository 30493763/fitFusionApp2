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
    public partial class Form1 : Form
    {
        private FitFusionContext context;
        public Form1()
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
            Confirmation frmConfirmation = new Confirmation();
            frmConfirmation.Show();
            this.Hide();
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            context= new FitFusionContext();
                
            

        }
    }
}
