using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Getpharmacie.formee
{
    public partial class Alerte : Form
    {
        public Alerte()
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
        void afficher()
        {
            try
            {
                cn.Open();
               
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Alertes where vue = 0", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                theme_data();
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

        private void Alerte_Load(object sender, EventArgs e)
        {
            afficher();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            
        }
        int id;
        public static int id_medicament_alert =-1;

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                id = Convert.ToInt32(row.Cells[0].Value);
                id_medicament_alert= Convert.ToInt32(row.Cells[2].Value);

            }
        }

        private void btn_vu_Click(object sender, EventArgs e)
        {
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                                    "UPDATE Alertes SET vue=1 WHERE alerte_id=@id", cn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Alertes Vu avec succès");
                LogService.ecrire_logg("Vu Alertes NR : " + id);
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

        private void btn_verifier_Click(object sender, EventArgs e)
        {
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                                    "UPDATE Alertes SET vue=1 WHERE alerte_id=@id", cn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                LogService.ecrire_logg("Vu Alertes NR : " + id);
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

            medicament f = new medicament();
            f.ShowDialog();
            
        }
    }
}
