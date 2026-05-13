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
    public partial class categorie : Form
    {
        public categorie()
        {
            InitializeComponent();
        }

        SqlConnection cn = new SqlConnection(Form1.conx);
        void afficher()
        {

            string query = @"SELECT id, libele, remarque, date_creation FROM categorie";

            SqlDataAdapter da = new SqlDataAdapter(query, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Lbiele";
            dataGridView1.Columns[2].HeaderText = "Remarque";
            dataGridView1.Columns[3].HeaderText = "Date création";
            DataGridView dgv = dataGridView1;

        }

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO categorie (libele, remarque)
                         VALUES (@u, @p)";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@u", txb_libele.Text);
                cmd.Parameters.AddWithValue("@p", txb_remarque.Text);

                cn.Open();
                cmd.ExecuteNonQuery();


                MessageBox.Show("Categorie ajouté avec succès ");

               
                LogService.ecrire_logg("ajoute Categorie : " + txb_libele.Text);
                afficher();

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
                MessageBox.Show("Selectionné une Categorie ا");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

               

                string query = "DELETE FROM categorie WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", id);

                cn.Open();
                cmd.ExecuteNonQuery();


                MessageBox.Show("Categorie supprimé ");

                LogService.ecrire_logg("Supprimer categorie : " + txb_libele.Text);

                afficher();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                LogService.ecrire_logg(ex.Message);
            }
            finally
            {
                cn.Close();
                btn_suprimer.Enabled = false;
            }
        }

        private void categorie_Load(object sender, EventArgs e)
        {
            afficher();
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
