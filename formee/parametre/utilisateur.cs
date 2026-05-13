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

namespace Getpharmacie.formee.parametre
{
    public partial class utilisateur : Form
    {
        public utilisateur()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);
        void LoadUtilisateurs()
        {
           
                string query = @"SELECT utilisateur_id, username, rolee, date_creation FROM Utilisateurs";

                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Nom d'utilisateur";
            dataGridView1.Columns[2].HeaderText = "Rôle";
            dataGridView1.Columns[3].HeaderText = "Date création";
            DataGridView dgv = dataGridView1;

            
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;

            // Header
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Rows
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

            // Behavior
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;



        }
        private void utilisateur_Load(object sender, EventArgs e)
        {
            LoadUtilisateurs();
        }

        void ClearFields()
        {
            txb_login.Clear();
            txb_password.Clear();
            guna2ComboBox1.SelectedIndex = -1;
        }

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            if (txb_login.Text == "" || txb_password.Text == "" || guna2ComboBox1.Text == "")
            {
                MessageBox.Show("Remplir tous les champs ! ");
                return;
            }
            try
            {
                string query = @"INSERT INTO Utilisateurs (username, pasword, rolee)
                         VALUES (@u, @p, @r)";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@u", txb_login.Text);
                cmd.Parameters.AddWithValue("@p", txb_password.Text);
                cmd.Parameters.AddWithValue("@r", guna2ComboBox1.Text);

                cn.Open();
                cmd.ExecuteNonQuery();


                MessageBox.Show("Utilisateur ajouté avec succès ");


                LogService.ecrire_logg("ajoute utilisateur : " + txb_login.Text);
                LoadUtilisateurs();
                ClearFields();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                LogService.ecrire_logg(ex.Message);
            }
            finally
            {
                cn.Close();
            }


            
        }

        private void btn_suprimer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectionné un utilissateurا");
                return;
            }

            try
            {
                int id = Convert.ToInt32( dataGridView1.SelectedRows[0].Cells["utilisateur_id"].Value);

                DialogResult r = MessageBox.Show(
                    "voulez vous supprime l'utilisateur",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (r == DialogResult.No) return;


                string query = "DELETE FROM Utilisateurs WHERE utilisateur_id = @id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", id);

                cn.Open();
                cmd.ExecuteNonQuery();


                MessageBox.Show("Utilisateur supprimé ");

                LogService.ecrire_logg("Supprimer Utilisateur : " + id);

                LoadUtilisateurs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                LogService.ecrire_logg(ex.Message);
            }
            finally
            {
                cn.Close();
                btn_suprimer.Enabled=false;
            }
            
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 0)
            {
                btn_suprimer.Enabled = true;
            }
        }
    }
    
    
}
