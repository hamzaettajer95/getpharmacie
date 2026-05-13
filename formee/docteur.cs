using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Getpharmacie.formee
{
    public partial class docteur : Form
    {
        public docteur()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);
        void afficher()
        {
            try
            {
                string query = @"SELECT * FROM Medecins";

                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns[0].HeaderText = "ID";
                dataGridView1.Columns[1].HeaderText = "Nom ";
                dataGridView1.Columns[2].HeaderText = "specialite"; 
                dataGridView1.Columns[3].HeaderText = "Télèphone";
                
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
        private void docteur_Load(object sender, EventArgs e)
        {
            afficher();
        }

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO Medecins (nom, specialite,telephone)
                         VALUES (@u, @p,@c)";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@u", txb_nom.Text);
                cmd.Parameters.AddWithValue("@p", txb_special.Text);
                cmd.Parameters.AddWithValue("@c", txb_tele.Text);
                cn.Open();
                cmd.ExecuteNonQuery();

                
                LogService.ecrire_logg("Ajoute Medecins :" + txb_nom.Text);


                
                MessageBox.Show("Medecins ajouté avec succès");

            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);

            }
            finally
            {
                cn.Close();
                afficher();
            }
        }
        int id_medecins= 0;
        private void btn_suprimer_Click(object sender, EventArgs e)
        {
            if (id_medecins == 0)
            {
                MessageBox.Show("Veuillez sélectionner un  Medecins", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce  Medecins ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.No) return;

            try
            {
                string query = "DELETE FROM Medecins WHERE medecin_id=@id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", id_medecins);

                cn.Open();
                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Supprimer  Medecins : " + txb_nom.Text);
                

                MessageBox.Show(" Medecins supprimé avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // vider champs
                id_medecins = 0;
                txb_nom.Clear();
                txb_tele.Clear();
                txb_special.Clear();
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
                afficher();
                btn_ajouter.Enabled = true;
                btn_modifier.Enabled = false;
                btn_suprimer.Enabled = false;
            }
        }

        private void btn_modifier_Click(object sender, EventArgs e)
        {

            if (id_medecins == 0)
            {
                MessageBox.Show("Veuillez sélectionner un Medecins", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"UPDATE Medecins SET nom=@n, specialite=@s,telephone=@t                         
                         WHERE medecin_id=@id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@n", txb_nom.Text);
                cmd.Parameters.AddWithValue("@s", txb_special.Text);
                cmd.Parameters.AddWithValue("@t", txb_tele.Text);
                cmd.Parameters.AddWithValue("@id", id_medecins);

                cn.Open();
                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Modifier  Medecins : " + txb_nom.Text);
                

                MessageBox.Show(" Medecins modifié avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                id_medecins = 0;
                txb_nom.Clear();
                txb_tele.Clear();
                txb_special.Clear();
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
                afficher();
                btn_ajouter.Enabled = true;
                btn_modifier.Enabled = false;
                btn_suprimer.Enabled = false;
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];



            id_medecins= Convert.ToInt32(row.Cells[0].Value);
            txb_nom.Text = row.Cells[1].Value.ToString();
            txb_special.Text = row.Cells[2].Value.ToString();
            txb_tele.Text = row.Cells[3].Value.ToString();

            btn_ajouter.Enabled = false;
            btn_modifier.Enabled = true;
            btn_suprimer.Enabled = true;
        }
    }
}
