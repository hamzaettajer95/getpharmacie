using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

using Getpharmacie.formee;

using static System.Collections.Specialized.BitVector32;


namespace Getpharmacie
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Form currentForm = null;

        void OpenForm(Form f)
        {
            if (currentForm != null)
                currentForm.Close();

            currentForm = f;

            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.StartPosition = FormStartPosition.Manual;

            panelMain.Controls.Clear();
            panelMain.Controls.Add(f);

            
            if (f.Width >= panelMain.Width - 50 || f.Height >= panelMain.Height - 50)
            {
                
                f.Dock = DockStyle.Fill;
            }
            else
            {
               
                f.Dock = DockStyle.None;
                f.Location = new Point(
                    (panelMain.Width - f.Width) / 2,
                    (panelMain.Height - f.Height) / 2
                );
            }
           
            f.Show();
        }


       


        public void conecter()
        {
            
            guna2Panel1.Enabled = true;
        }
        private void Form1_Shown(object sender, EventArgs e)
        {
            formee.login login = new formee.login();
            login.ShowDialog();

            
            if (formee.login.logger == true)
            {
                conecter();
                lbl_userName.Text ="User : "+ formee.login.logine;
                lbl_userRole.Text="Role : "+formee.login.role;
            }

            //label13.Text=Application.ProductVersion;

        }

        
       

        


        private void guna2ImageButton3_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.medicament());
        }

        private void btn_acceil_Click(object sender, EventArgs e)
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm = null;
                
            }
            OpenForm(new formee.sat());
        }

        private void btn_fournisseur_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.client());
        }

        private void btn_medecin_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.docteur());
        }

        private void btn_ordonnance_Click_1(object sender, EventArgs e)
        {
            OpenForm(new formee.ordonnances());
        }

        private void btn_setting_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.setting());
        }

        private void btn_statistique_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.statistique());
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.categorie());
        }

        private void guna2ImageButton2_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void btn_vente_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.vente());
        }

        private void btn_alerte_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.list_vente());
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }
        //Server=HAMZA\MSSQLETTAJER;Database=DBpharmacie;User Id=hamza;Password=1008;
        //public static string conxxx = Properties.Settings.Default.connectionstring;

        public static string conx = "Server=" + Properties.Settings.Default.server +
            ";Database=" + Properties.Settings.Default.Database + 
            ";User Id=" + Properties.Settings.Default.userid + ";Password=" + Properties.Settings.Default.Password;
        
        SqlConnection cn = new SqlConnection(conx);
        private void Form1_Load(object sender, EventArgs e)
        {

            OpenForm(new formee.sat());


        }
       

        private void btn_client_vr_Click(object sender, EventArgs e)
        {
            OpenForm(new formee.client_vrai());
        }
       
        

       
    }
}
