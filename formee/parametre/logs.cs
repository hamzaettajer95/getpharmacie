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

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Getpharmacie.formee.parametre
{
    public partial class logs : Form
    {
        public logs()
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
        void combo()
        {
            comboBox_annee.SelectedIndex = 0;
            comboBox_mois.SelectedIndex = 0;
            comboBox_jour.SelectedIndex = 0;

        }

        void remplire()
        {
            comboBox_jour.DropDownHeight = 200;  
            comboBox_jour.Font = new Font("Segoe UI", 10);
            comboBox_mois.DropDownHeight = 200;
            comboBox_mois.Font = new Font("Segoe UI", 10);
            comboBox_annee.DropDownHeight = 200;
            comboBox_annee.Font = new Font("Segoe UI", 10);
            string query = @"
        SELECT *
        FROM Logs
        WHERE
        (@annee IS NULL OR YEAR(date_action) = @annee)
        AND
        (@mois IS NULL OR MONTH(date_action) = @mois)
        AND
        (@jour IS NULL OR DAY(date_action) = @jour)
        ORDER BY date_action DESC";

            SqlCommand cmd = new SqlCommand(query, cn);

            // ANNEE
            if (comboBox_annee.Text == "Tous")
                cmd.Parameters.AddWithValue("@annee", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@annee", int.Parse(comboBox_annee.Text));

            // MOIS
            if (comboBox_mois.Text == "Tous")
                cmd.Parameters.AddWithValue("@mois", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@mois", int.Parse(comboBox_mois.SelectedIndex.ToString()));

            // JOUR
            if (comboBox_jour.Text == "Tous")
                cmd.Parameters.AddWithValue("@jour", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@jour", int.Parse(comboBox_jour.Text));

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            theme_data();
        }
        private void logs_Load(object sender, EventArgs e)
        {
            combo();
            remplire();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            remplire();
        }
    }
}
