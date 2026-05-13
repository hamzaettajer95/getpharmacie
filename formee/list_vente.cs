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

namespace Getpharmacie.formee
{
    public partial class list_vente : Form
    {
        public list_vente()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);           
        private void btn_annule_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une vente",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool estAnnulee =
                Convert.ToBoolean(dataGridView1.SelectedRows[0]
                .Cells["annulee"].Value);

            if (estAnnulee)
            {
                MessageBox.Show("Cette vente est déjà annulée",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult r = MessageBox.Show(
                "Confirmer l'annulation de cette vente ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r != DialogResult.Yes) return;

            int venteId =
                Convert.ToInt32(dataGridView1.SelectedRows[0]
                .Cells["vente_id"].Value);

            try
            {
                if (cn.State != ConnectionState.Open)
                {
                    cn.Open();
                }


                SqlCommand cmd = new SqlCommand("UPDATE Ventes SET annulee = 1 WHERE vente_id = @id", cn);

                cmd.Parameters.AddWithValue("@id", venteId);
                cmd.ExecuteNonQuery();

               

                //

                decimal montant = Convert.ToDecimal(  dataGridView1.SelectedRows[0].Cells["total_ttc"].Value);

                SqlCommand rec = new SqlCommand(@"INSERT INTO Recette (libele, Totale, utilisateur_id)VALUES (@l, @t, @u)", cn);

                rec.Parameters.AddWithValue("@l",
                    "Annulation vente ID " + venteId);

                rec.Parameters.AddWithValue("@t", -montant); 
                rec.Parameters.AddWithValue("@u", login.id_utilisateur);

                rec.ExecuteNonQuery();

                LogService.ecrire_logg("Annulation vente ID=" + venteId);

                MessageBox.Show("Vente annulée ",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                charger_ventes(chk_annulee.Checked);
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }
        void charger_ventes(bool afficherAnnulees = false)
        {
            try
            {
                if (cn.State != ConnectionState.Open)
                {
                    cn.Open();
                }
                string sql = @"
                SELECT v.vente_id,
               m.nom AS Medicament,
               v.quantite,
               v.total_ttc,
               v.date_vente,
               v.annulee
                FROM Ventes v
                JOIN Medicaments m ON m.medicament_id = v.medicament_id
                WHERE (@a = 1 OR v.annulee = 0)
                 ORDER BY v.date_vente DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@a",
                    afficherAnnulees ? 1 : 0);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                dataGridView1.Columns["annulee"].HeaderText = "Annulée";
                dataGridView1.Columns["total_ttc"].DefaultCellStyle.Format = "0.00 DH";
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }
        private void list_vente_Load(object sender, EventArgs e)
        {
            charger_ventes();
        }

        private void chk_annulee_CheckedChanged(object sender, EventArgs e)
        {
            charger_ventes(chk_annulee.Checked);
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            bool annulee = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells["annulee"].Value);

            if (annulee)
            {
                dataGridView1.Rows[e.RowIndex]
                    .DefaultCellStyle.BackColor = Color.MistyRose;
            }
        }
    }
}
