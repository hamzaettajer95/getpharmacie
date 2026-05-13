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
    public partial class vente : Form
    {
        public vente()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);
        void remplir_client()
        {
            try
            {
                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
            "SELECT id_client, nom FROM client", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cbx_client.DataSource = dt;
                cbx_client.DisplayMember = "nom";
                cbx_client.ValueMember = "id_client";
                cbx_client.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
            
        }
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
        decimal prixVente = 0;
        int stockDisponible = 0;
        void remplir_medicament()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
            "SELECT medicament_id, nom, prix_vente, stock FROM Medicaments", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cbx_produit.DataSource = dt;
                cbx_produit.SelectedIndex = -1;
                cbx_produit.DisplayMember = "nom";
                cbx_produit.ValueMember = "medicament_id";
                cbx_produit.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
            
        }
        private void vente_Load(object sender, EventArgs e)
        {
            theme_data();
            
            remplir_medicament();
            remplir_client();
            
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            formee.client_vrai cli = new client_vrai();
            cli.ShowDialog();
        }

        private void btn_ajouter_Click(object sender, EventArgs e)
        {

            //dataGridView1.Rows.Add(cbx_produit.Text, txb_quantite.Text, prixVente,(Convert.ToInt16(txb_quantite.Text)*prixVente));
            if (cbx_produit.SelectedIndex == -1)
                return;

            int qte = int.Parse(txb_quantite.Text);
            if (qte > stockDisponible)
            {
                MessageBox.Show("Stock insuffisant", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idMed = Convert.ToInt32(cbx_produit.SelectedValue);

            
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                if (Convert.ToInt32(r.Cells[0].Value) == idMed)
                {
                    r.Cells[2].Value = Convert.ToInt32(r.Cells[2].Value) + qte;
                    r.Cells[4].Value =
                        Convert.ToInt32(r.Cells[2].Value) * prixVente;
                    calculer_total();
                    return;
                }
            }

            dataGridView1.Rows.Add(idMed, cbx_produit.Text, qte,prixVente, qte * prixVente);

            calculer_total();
        }

        decimal totalGeneral = 0;

        void calculer_total()
        {
            totalGeneral = 0;

            foreach (DataGridViewRow r in dataGridView1.Rows)
                totalGeneral += Convert.ToDecimal(r.Cells[4].Value);

            label_totale.Text = totalGeneral.ToString("0.00") + " DH";
        }


        private void btn_suprimer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Sélectionnez une ligne à supprimer",
                                "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cbx_produit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_produit.SelectedIndex == -1) return;

            DataRowView row = (DataRowView)cbx_produit.SelectedItem;

            prixVente = Convert.ToDecimal(row["prix_vente"]);
            stockDisponible = Convert.ToInt32(row["stock"]);

            label5.Text = "Prix : "+prixVente.ToString("0.00");
            label6.Text = "Stock : " + stockDisponible;
        }

        private void btn_enregistrer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
                return;

            cn.Open();
            SqlTransaction tr = cn.BeginTransaction();

            try
            {
                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Ventes
                    (medicament_id, quantite, total_ttc, mode_paiement, utilisateur_id)
                    VALUES
                    (@m, @q, @t, @mode, @u)", cn, tr);

                    cmd.Parameters.AddWithValue("@m", r.Cells[0].Value);
                    cmd.Parameters.AddWithValue("@q", r.Cells[2].Value);
                    cmd.Parameters.AddWithValue("@t", r.Cells[4].Value);
                    cmd.Parameters.AddWithValue("@mode",
                        radioButton1.Checked ? "Espèce" : "Carte");
                    cmd.Parameters.AddWithValue("@u", login.id_utilisateur);

                    cmd.ExecuteNonQuery();
                }

                
                SqlCommand rec = new SqlCommand(@"
                INSERT INTO Recette (libele, Totale, utilisateur_id)
                VALUES ('Vente pharmacie', @t, @u)", cn, tr);

                rec.Parameters.AddWithValue("@t", totalGeneral);
                rec.Parameters.AddWithValue("@u", login.id_utilisateur);
                rec.ExecuteNonQuery();

                tr.Commit();

                MessageBox.Show("Vente enregistrée ✔",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dataGridView1.Rows.Clear();
                calculer_total();
            }
            catch (Exception ex)
            {
                tr.Rollback();
                LogService.ecrire_logg(ex.Message);
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }

        private void btn_totale_Click(object sender, EventArgs e)
        {
            calculer_total();
        }
    }
}
