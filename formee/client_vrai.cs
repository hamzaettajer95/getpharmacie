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
    public partial class client_vrai : Form
    {
        public client_vrai()
        {
            InitializeComponent();
        }

        SqlConnection cn = new SqlConnection(Form1.conx);
        void theme_data()
        {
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


        void afficher_client()
        {
            try
            {
                string query = @"SELECT * FROM client";

                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns[0].HeaderText = "ID";
                dataGridView1.Columns[1].HeaderText = "Nom ";
                dataGridView1.Columns[2].HeaderText = "Télèphone";
                dataGridView1.Columns[3].HeaderText = "Crédits";
                theme_data();

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
            }

        }
        private void client_vrai_Load(object sender, EventArgs e)
        {
            afficher_client();
        }

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO client (nom, tele,credit)
                         VALUES (@u, @p,@c)";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@u", txb_nom.Text);
                cmd.Parameters.AddWithValue("@p", txb_tele.Text);
                cmd.Parameters.AddWithValue("@c", Convert.ToDecimal(txb_credit.Text));
                cn.Open();
                cmd.ExecuteNonQuery();

                //Logs  "Ajouter client "+txb_nom.Text
                LogService.ecrire_logg("Ajoute client :"+txb_nom.Text);


                
                MessageBox.Show("Client ajouté avec succès");

            }
            catch (Exception ex)
            {
                LogService.ecrire_logg( ex.Message);
                MessageBox.Show(ex.Message);

            }
            finally
            {
                cn.Close();
                afficher_client();
            }
        }
        int id_client = 0;

        private void btn_supprimer_Click(object sender, EventArgs e)
        {
            if (id_client == 0)
            {
                MessageBox.Show("Veuillez sélectionner un client", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce client ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.No) return;

            try
            {
                string query = "DELETE FROM client WHERE id_client=@id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", id_client);

                cn.Open();
                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Supprimer client : " + txb_nom.Text);
                

                MessageBox.Show("Client supprimé avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // vider champs
                id_client = 0;
                txb_nom.Clear();
                txb_tele.Clear();
                txb_credit.Clear();
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
                afficher_client();
            }
        }

        private void btn_credit_Click(object sender, EventArgs e)
        {
            if (id_client == 0)
            {
                MessageBox.Show("Veuillez sélectionner un client", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"UPDATE client 
                         SET credit=@c 
                         WHERE id_client=@id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@c", Convert.ToDecimal( txb_credit.Text));
                cmd.Parameters.AddWithValue("@id", id_client);

                cn.Open();
                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Modifier client : " + txb_nom.Text);
                

                MessageBox.Show("Client modifié avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
                afficher_client();
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];


           
            id_client = Convert.ToInt32(row.Cells[0].Value);
            txb_nom.Text = row.Cells[1].Value.ToString();
            txb_tele.Text = row.Cells[2].Value.ToString();
            txb_credit.Text = row.Cells[3].Value.ToString();
        }
    }
}
