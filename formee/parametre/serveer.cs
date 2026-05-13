using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Getpharmacie.formee.parametre
{
    public partial class serveer : Form
    {
        public serveer()
        {
            InitializeComponent();
        }

       

        private void btn_test_Click(object sender, EventArgs e)
        {
            string con = "Server=" + txb_server.Text +
            ";Database=" + txb_basedonne.Text +
            ";User Id=" + txb_user.Text + ";Password=" + txb_password.Text;

            SqlConnection cn = new SqlConnection(con);
            try
            {
                cn.Open();
                MessageBox.Show("L'opération a été effectuée avec succès.");
                btn_connecter.Enabled=true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                btn_connecter.Enabled = false;
                txb_server.Enabled=false;
                txb_basedonne.Enabled=false;
                txb_password.Enabled=false;
                txb_user.Enabled =false;

            }
            finally
            {
                cn.Close();
            }


        }

        private void btn_connecter_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.server = txb_server.Text.Trim();
            Properties.Settings.Default.Database = txb_basedonne.Text.Trim();
            Properties.Settings.Default.userid = txb_user.Text.Trim();
            Properties.Settings.Default.Password = txb_password.Text.Trim();
            string con = "Server=" + txb_server.Text +
            ";Database=" + txb_basedonne.Text +
            ";User Id=" + txb_user.Text + ";Password=" + txb_password.Text;
            Properties.Settings.Default.connectionstring = con;
            Properties.Settings.Default.Save();
            txb_server.Enabled = true;
            txb_basedonne.Enabled = true;
            txb_password.Enabled = true;
            txb_user.Enabled = true;

            LogService.ecrire_logg( "Changer server !!!!!");


        }

        private void serveer_Load(object sender, EventArgs e)
        {
            txb_server.Text = Properties.Settings.Default.server;
            txb_basedonne.Text = Properties.Settings.Default.Database;
            txb_user.Text = Properties.Settings.Default.userid;
            txb_password.Text=Properties.Settings.Default.Password ;
        }
    }
}
