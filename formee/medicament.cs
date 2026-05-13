using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Getpharmacie.formee
{
    public partial class medicament : Form
    {
        public medicament()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);
        string photoPath = "";
        int currentMedicamentId = 0;


       

        void vide_champ()
        {
           
            
            currentMedicamentId = 0;
            txb_cod.Text = "";
            txb_cod.ReadOnly = false;
            txb_nom.Text = "";
            guna2ComboBox1.SelectedIndex = -1;
            txb_prix_achat.Text = "";
            txb_prix_vente.Text = "";
            txb_tva.Text = "";
            txb_stock.Text = "";
            txb_stock_min.Text = "";
            guna2DateTimePicker1.Value = DateTime.Now;
            txb_lot.Text = "";
            pictureBox1.Image = null;
            photoPath = "";
        }
        private void RemplirComboCategorie()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT id, libele FROM categorie", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

              
                List<string> categories = new List<string>();
                foreach (DataRow r in dt.Rows)
                {
                    categories.Add(r["libele"].ToString());
                }

                guna2ComboBox1.DataSource = categories; 
                guna2ComboBox1.SelectedIndex = -1;
                guna2ComboBox1.DropDownHeight = 150; 
                guna2ComboBox1.Font = new Font("Segoe UI", 10);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }
        private void RemplirCombofournisseur()
        {
            try
            {
                cn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT fournisseur_id, nom FROM Fournisseurs", cn);               
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    txb_fournisseur.DataSource = dt;
                    txb_fournisseur.DisplayMember = "nom";
                    txb_fournisseur.ValueMember = "fournisseur_id";
                    txb_fournisseur.SelectedIndex = -1;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }

        void afficher()
        {
            try
            {
                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Medicaments ORDER BY medicament_id DESC", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

                // Headers
                dataGridView1.Columns[0].HeaderText = "ID";
                dataGridView1.Columns[1].HeaderText = "Code barre";
                dataGridView1.Columns[2].HeaderText = "Nom";
                dataGridView1.Columns[3].HeaderText = "Catégorie";
                dataGridView1.Columns[4].HeaderText = "Prix achat";
                dataGridView1.Columns[5].HeaderText = "Prix vente";
                dataGridView1.Columns[6].HeaderText = "TVA";
                dataGridView1.Columns[7].HeaderText = "Stock";
                dataGridView1.Columns[8].HeaderText = "Stock minimum";
                dataGridView1.Columns[9].HeaderText = "Date expiration";
                dataGridView1.Columns[10].HeaderText = "Lot";
                dataGridView1.Columns[11].HeaderText = "Photo";

                ApplyTheme();

                
                if (Alerte.id_medicament_alert != -1 && dataGridView1.Rows.Count > 0)
                {
                    int idd = Alerte.id_medicament_alert;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        if (row.Cells[0].Value != null && Convert.ToInt32(row.Cells[0].Value) == idd)
                        {
                            row.Selected = true;
                            row.DefaultCellStyle.BackColor = Color.Red;
                            row.DefaultCellStyle.ForeColor = Color.White;

                            dataGridView1.CurrentCell = row.Cells[0];
                            if (row.Index < dataGridView1.RowCount)
                                dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;

                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }

        void ApplyTheme()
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
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215); 
            dgv.DefaultCellStyle.SelectionForeColor = Color.White; 


            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

            // Behavior
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            //if (btn_ajouter.Text == "Ajouter")
            //{
            //    groupBox2.Visible = true;
            //    btn_ajouter.Text = "Enregistrer";

            //}
            //else
            //{
                try
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Medicaments
                        (code_barre, nom, categorie, prix_achat, prix_vente, tva, stock, stock_min, date_expiration, lot, photo)
                        VALUES (@cb,@n,@c,@pa,@pv,@t,@s,@sm,@d,@l,@photo)", cn);

                    cmd.Parameters.AddWithValue("@cb", txb_cod.Text);
                    cmd.Parameters.AddWithValue("@n", txb_nom.Text);
                    cmd.Parameters.AddWithValue("@c", guna2ComboBox1.Text);
                    cmd.Parameters.AddWithValue("@pa", txb_prix_achat.Text);
                    cmd.Parameters.AddWithValue("@pv", txb_prix_vente.Text);
                    cmd.Parameters.AddWithValue("@t", txb_tva.Text);
                    cmd.Parameters.AddWithValue("@s", txb_stock.Text);
                    cmd.Parameters.AddWithValue("@sm", txb_stock_min.Text);
                    cmd.Parameters.AddWithValue("@d", guna2DateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@l", txb_lot.Text);
                    cmd.Parameters.AddWithValue("@photo", photoPath);
                    //cmd.Parameters.AddWithValue("@fo", txb_fournisseur.SelectedValue);
                    cmd.ExecuteNonQuery();


                    MessageBox.Show("Ajouté avec succès");
                    LogService.ecrire_logg("Ajoute Medicament :" + txb_nom.Text);



                }
                catch (Exception ex)
                {
                    LogService.ecrire_logg(ex.Message);
                    MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                finally
                {

                    cn.Close();
                    afficher();
                    groupBox2.Visible = false;
                }

                //try
                //{
                //    cn.Open();

                //    SqlCommand cmd = new SqlCommand("sp_AddMedicament_WithAchat", cn);
                //    cmd.CommandType = CommandType.StoredProcedure;

                //    cmd.Parameters.AddWithValue("@code_barre", txb_cod.Text);
                //    cmd.Parameters.AddWithValue("@nom", txb_nom.Text);
                //    cmd.Parameters.AddWithValue("@categorie", guna2ComboBox1.Text);
                //    cmd.Parameters.AddWithValue("@prix_achat", decimal.Parse(txb_prix_achat.Text));
                //    cmd.Parameters.AddWithValue("@prix_vente", decimal.Parse(txb_prix_vente.Text));
                //    cmd.Parameters.AddWithValue("@tva", decimal.Parse(txb_tva.Text));
                //    cmd.Parameters.AddWithValue("@stock", int.Parse(txb_stock.Text));
                //    cmd.Parameters.AddWithValue("@stock_min", int.Parse(txb_stock_min.Text));
                //    cmd.Parameters.AddWithValue("@date_expiration", guna2DateTimePicker1.Value);
                //    cmd.Parameters.AddWithValue("@lot", txb_lot.Text);
                //    cmd.Parameters.AddWithValue("@photo", photoPath);
                //    cmd.Parameters.AddWithValue("@id_fournisseur", int.Parse(txb_fournisseur.Text));


                //    cmd.Parameters.AddWithValue("@utilisateur_id", login.id_utilisateur);

                //    cmd.ExecuteNonQuery();

                //    MessageBox.Show("Médicament ajouté avec succès ");
                //    LogService.ecrire_logg("Ajout Medicament : " + txb_nom.Text);
                //}
                //catch (Exception ex)
                //{
                //    LogService.ecrire_logg(ex.Message);
                //    MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
                //finally
                //{
                //    cn.Close();
                //    afficher();
                //    groupBox2.Visible = false;
                //}

        }


        

        private void btn_modifier_Click(object sender, EventArgs e)
        {
            if (txb_cod.Text == "")
            {
                MessageBox.Show("Sélectionnez un médicament");
                return;
            }

            try
            {
                
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                @"UPDATE Medicaments SET
                code_barre=@cb,
                nom=@n,
                categorie=@c,
                prix_achat=@pa,
                prix_vente=@pv,
                tva=@t,
                stock=@s,
                    stock_min=@sm,
                date_expiration=@d,
                lot=@l,
                photo=@photo
                WHERE medicament_id=@id", cn);

                cmd.Parameters.AddWithValue("@id", currentMedicamentId);
                cmd.Parameters.AddWithValue("@cb", txb_cod.Text);
                cmd.Parameters.AddWithValue("@n", txb_nom.Text);
                cmd.Parameters.AddWithValue("@c", guna2ComboBox1.Text);
                cmd.Parameters.AddWithValue("@pa", Convert.ToDecimal( txb_prix_achat.Text));
                cmd.Parameters.AddWithValue("@pv", Convert.ToDecimal(txb_prix_vente.Text));
                cmd.Parameters.AddWithValue("@t", Convert.ToDecimal(txb_tva.Text));
                cmd.Parameters.AddWithValue("@s", Convert.ToInt16(txb_stock.Text));
                cmd.Parameters.AddWithValue("@sm", Convert.ToInt16(txb_stock_min.Text));
                cmd.Parameters.AddWithValue("@d", guna2DateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@l", txb_lot.Text);
                cmd.Parameters.AddWithValue("@photo", photoPath);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Modifié avec succès");
                LogService.ecrire_logg("Modifier Medicament :" + txb_nom.Text);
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
                afficher();
                btn_ajouter.Enabled = true;
                btn_modifier.Enabled = false;
                btn_suprimer.Enabled = false;
                groupBox2.Visible = false;
                txb_cod.Enabled = true;
                btn_achat.Enabled = false;
                txb_stock.Enabled = false;
                btn_anuller.Visible = false;
            }
        }

        private void medicament_Load(object sender, EventArgs e)
        {
            afficher();
            RemplirComboCategorie();
            RemplirCombofournisseur();
        }

        private void btn_suprimer_Click(object sender, EventArgs e)
        {
            if (txb_cod.Text == "")
            {
                MessageBox.Show("Sélectionnez un médicament");
                return;
            }

            if (MessageBox.Show("Supprimer ce médicament ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Medicaments WHERE medicament_id=@id", cn);

                cmd.Parameters.AddWithValue("@id", currentMedicamentId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Supprimé avec succès");
                LogService.ecrire_logg("Supprimer Medicament :" + txb_nom.Text);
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
                afficher();
                btn_ajouter.Enabled = true;
                btn_modifier.Enabled = false;
                btn_suprimer.Enabled = false;
                groupBox2.Visible = false;
                txb_cod.Enabled = true;
                btn_achat.Enabled = false;
                txb_stock.Enabled = false;
                btn_anuller.Visible = false;
            }
        }

        private void btn_openFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                photoPath = ofd.FileName;
                pictureBox1.Image = Image.FromFile(photoPath);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];

          
            currentMedicamentId = Convert.ToInt32(row.Cells[0].Value);
        
            txb_cod.Text = row.Cells[1].Value.ToString();               // code_barre
            txb_nom.Text = row.Cells[2].Value.ToString();               // nom
            guna2ComboBox1.Text = row.Cells[3].Value.ToString();        // categorie
            txb_prix_achat.Text = row.Cells[4].Value.ToString();        // prix_achat
            txb_prix_vente.Text = row.Cells[5].Value.ToString();        // prix_vente
            txb_tva.Text = row.Cells[6].Value.ToString();               // tva
            txb_stock.Text = row.Cells[7].Value.ToString();             // stock
            txb_stock_min.Text = row.Cells[8].Value.ToString();         // stock_min
            guna2DateTimePicker1.Value = Convert.ToDateTime(row.Cells[9].Value); // date_expiration
            txb_lot.Text = row.Cells[10].Value.ToString();              // lot
            photoPath = row.Cells[11].Value.ToString();                 // photo
            

          
            if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
            {
                pictureBox1.Image = Image.FromFile(photoPath);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pictureBox1.Image = null;
            }

          
            btn_ajouter.Enabled = false;
            btn_modifier.Enabled = true;
            btn_suprimer.Enabled = true;
            groupBox2.Visible = true;
            btn_anuller.Visible = true;
            txb_cod.Enabled = false;
            btn_achat.Enabled = true;
            txb_stock.Enabled = true;

        }

        private void btn_anuller_Click(object sender, EventArgs e)
        {
            vide_champ();
            btn_ajouter.Enabled = true;
            btn_modifier.Enabled = false;
            btn_suprimer.Enabled = false;
            groupBox2.Visible = false;
            btn_anuller.Visible=false;
            txb_cod.Enabled = true;
            txb_stock.Enabled = false;
            btn_achat.Enabled = false;
        }

        private void btn_achat_Click(object sender, EventArgs e)
        {
            try
            {
                cn.Open();

                int quantite = int.Parse(txb_stock.Text);
                decimal prix = decimal.Parse(txb_prix_achat.Text);
                decimal total = quantite * prix;

                string sql = @"INSERT INTO Achats
                (fournisseur_id, medicament_id, quantite, prix_achat, date_achat, total, utilisateur_id)
                VALUES
                (@f, @m, @q, @p, @d, @t, @u)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@f", txb_fournisseur.SelectedValue);
                cmd.Parameters.AddWithValue("@m", currentMedicamentId);
                cmd.Parameters.AddWithValue("@q", quantite);
                cmd.Parameters.AddWithValue("@p", prix);
                cmd.Parameters.AddWithValue("@d", guna2DateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@t", total);
                cmd.Parameters.AddWithValue("@u", formee.login.id_utilisateur);

                cmd.ExecuteNonQuery();
                cn.Close();
                LogService.ecrire_logg("Achat Medicament :" + txb_nom.Text);

                MessageBox.Show("Achat ajouté avec succès", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

               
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
                afficher();
                btn_ajouter.Enabled = true;
                btn_modifier.Enabled = false;
                btn_suprimer.Enabled = false;
                groupBox2.Visible = false;
                txb_cod.Enabled = true;
                btn_achat.Enabled = false;
                txb_stock.Enabled = false;
                btn_anuller.Visible = false;

            }
        }
    }
}
