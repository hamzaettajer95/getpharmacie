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
    public partial class ordonnances : Form
    {
        public ordonnances()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);
        void afficher()
        {
            try
            {
                string query = @"SELECT * FROM Ordonnances";

                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                dataGridView1.Columns[0].HeaderText = "ID";
                dataGridView1.Columns[1].HeaderText = "ID Medecins";
                dataGridView1.Columns[2].HeaderText = "Date";
                dataGridView1.Columns[3].HeaderText = "Note";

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

        void charger_medecins()
        {
            try
            {
                string query = "SELECT medecin_id, nom FROM Medecins ORDER BY nom";
                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                combo_medecin.DataSource = dt;
                combo_medecin.DisplayMember = "nom";        
                combo_medecin.ValueMember = "medecin_id";   
                combo_medecin.SelectedIndex = -1;           
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ordonnances_Load(object sender, EventArgs e)
        {
            afficher();
            charger_medecins();
        }

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO Ordonnances (medecin_id, date_ordonnance,notes)
                         VALUES (@u, @p,@c)";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@u", combo_medecin.SelectedValue);
                cmd.Parameters.AddWithValue("@p", guna2DateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@c", txt_remarque.Text);
                cn.Open();
                cmd.ExecuteNonQuery();


                LogService.ecrire_logg("Ajoute Ordonnances :" + combo_medecin.Text);



                MessageBox.Show("Ordonnances ajouté avec succès");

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

        private void btn_modifier_Click(object sender, EventArgs e)
        {
            if (id_ordon == 0)
            {
                MessageBox.Show("Veuillez sélectionner une Ordonnances", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"UPDATE Ordonnances SET medecin_id=@n, date_ordonnance=@s,notes=@t                         
                         WHERE ordonnance_id=@id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@n", combo_medecin.SelectedValue);
                cmd.Parameters.AddWithValue("@s", guna2DateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@t", txt_remarque.Text);
                cmd.Parameters.AddWithValue("@id", id_ordon);

                cn.Open();
                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Modifier  Ordonances : " + id_ordon);


                MessageBox.Show("Ordonnances modifié avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                id_ordon = 0;
                combo_medecin.SelectedIndex=-1;
                txt_remarque.Clear();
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

        private void btn_suprimer_Click(object sender, EventArgs e)
        {

            if (id_ordon == 0)
            {
                MessageBox.Show("Veuillez sélectionner une Ordonnances", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult r = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette Ordonnances ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.No) return;

            try
            {
                string query = "DELETE FROM Ordonnances WHERE ordonnance_id=@id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", id_ordon);

                cn.Open();
                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Supprimer  Ordonnances : " + id_ordon);


                MessageBox.Show(" Ordonnances supprimé avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                id_ordon = 0;
                combo_medecin.SelectedIndex = -1;
                txt_remarque.Clear();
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
        int id_ordon = 0;
        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];


            id_ordon = Convert.ToInt32(row.Cells[0].Value);
            combo_medecin.Text = row.Cells[1].Value.ToString();
            guna2DateTimePicker1.Value = Convert.ToDateTime(row.Cells[2].Value);
            txt_remarque.Text = row.Cells[3].Value.ToString();

            btn_ajouter.Enabled = false;
            btn_modifier.Enabled = true;
            btn_suprimer.Enabled = true;
        }
    }
}
