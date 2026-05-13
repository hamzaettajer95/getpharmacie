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
    public partial class activation : Form
    {
        public activation()
        {
            InitializeComponent();
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {
            if (txt1.Text.Length == 5)
                txt2.Focus();
        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {
            if (txt2.Text.Length == 5)
                txt3.Focus();
        }

        private void txt3_TextChanged(object sender, EventArgs e)
        {
            if (txt3.Text.Length == 5)
                txt4.Focus();
        }

        private void txt4_TextChanged(object sender, EventArgs e)
        {
            if (txt4.Text.Length == 5)
                btn_enregistrer.Focus();
        }
    }
}
