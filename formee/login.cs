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

using Guna.UI2.WinForms;

namespace Getpharmacie.formee
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        
        SqlConnection cn = new SqlConnection(Form1.conx);
        public static bool logger = false;
        public static int id_utilisateur = -1;
        public static string role = "";
        public static string logine = "";

        private void guna2Button1_Click(object sender, EventArgs e)
        {

            try
            {
                cn.Open();
                string query = @"select utilisateur_id,rolee from Utilisateurs where username=@username and pasword =@password";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@username", guna2TextBox1.Text);
                cmd.Parameters.AddWithValue("@password", guna2TextBox2.Text);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    id_utilisateur = Convert.ToInt32(dr["utilisateur_id"]);
                    role = dr["rolee"].ToString();
                    logine = guna2TextBox1.Text;
                    logger = true;
                    
                    this.Close();
                }
                else
                {
                    guna2TextBox1.Clear();
                    guna2TextBox1.Focus();
                    guna2TextBox2.Clear();
                    MessageBox.Show("Username ou mot de passe incorrect");
                     return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
            }
            
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            guna2TextBox2.UseSystemPasswordChar = !guna2CheckBox1.Checked;
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            //Application.Exit();
            logger = true;
            this.Close();
        }

        private void login_Load(object sender, EventArgs e)
        {
            this.AcceptButton = guna2Button1;
        }

        private void guna2TextBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                guna2Button1.PerformClick();
                e.SuppressKeyPress = true; 
            }
        }
    }
}
