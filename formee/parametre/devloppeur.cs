using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Getpharmacie.formee.parametre
{
    public partial class devloppeur : Form
    {
        public devloppeur()
        {
            InitializeComponent();
        }

        //"L'opération a été effectuée avec succès."

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult result = MessageBox.Show("Êtes-vous développeur ?", "Question", MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                textBox1.Visible = true;
            }
           

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (textBox1.Text == "1008")
                {

                }
                else
                    textBox1.Visible=false;

                textBox1.Visible = false;

            }
        }
    }
}
