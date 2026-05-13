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
using System.Windows.Forms.DataVisualization.Charting;

namespace Getpharmacie.formee
{
    public partial class sat : Form
    {
        public sat()
        {
            InitializeComponent();
        }
        SqlConnection cn = new SqlConnection(Form1.conx);
        object ExecuteScalar(string query)
        {
            SqlCommand cmd = new SqlCommand(query, cn);
            if (cn.State == ConnectionState.Closed)
                cn.Open();

            object result = cmd.ExecuteScalar();
            cn.Close();

            return result;
        }
        void chargerStatistiques()
        {
            lbl_totalMed.Text = ExecuteScalar("SELECT COUNT(*) FROM Medicaments").ToString();

            lbl_stockCritique.Text = ExecuteScalar("SELECT COUNT(*) FROM Medicaments WHERE stock <= 5").ToString();

            lbl_venteJour.Text = ExecuteScalar(@"SELECT ISNULL(SUM(total_ttc),0)FROM Ventes WHERE CAST(date_vente AS DATE)=CAST(GETDATE() AS DATE)").ToString() + " DH";

            lbl_venteMois.Text = ExecuteScalar(@"SELECT ISNULL(SUM(total_ttc),0) FROM Ventes WHERE MONTH(date_vente)=MONTH(GETDATE()) AND YEAR(date_vente)=YEAR(GETDATE())").ToString() + " DH";
        }
        void chargerGraphFinance()
        {
            chartFinance.Series.Clear();
            chartFinance.ChartAreas.Clear();
            chartFinance.Legends.Clear();

            ChartArea area = new ChartArea();
            chartFinance.ChartAreas.Add(area);

            Legend lg = new Legend();
            lg.Docking = Docking.Right;
            chartFinance.Legends.Add(lg);

            Series s = new Series("Finance");
            s.ChartType = SeriesChartType.Doughnut;

            s.IsValueShownAsLabel = true;

            chartFinance.Series.Add(s);

            double recettes = Convert.ToDouble(
                ExecuteScalar("SELECT ISNULL(SUM(Totale),0) FROM Recette")
            );

            double depences = Convert.ToDouble(
                ExecuteScalar("SELECT ISNULL(SUM(Totale),0) FROM Depence")
            );

            s.Points.AddXY("Recettes", recettes);
            s.Points.AddXY("Dépences", depences);


            s.Label = "#VALX\n#VAL DH\n(#PERCENT{P0})";
        }
        private void T_Tick(object sender, EventArgs e)
        {
            lbl_heure.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        Timer t = new Timer();
        private void sat_Load(object sender, EventArgs e)
        {
            chargerAlerts();
            chargerStatistiques();
            chargerGraphFinance();
            lbl_date.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lbl_heure.Text = DateTime.Now.ToString("HH:mm");
            t.Interval = 1000; // 1000ms = 1 ثانية
            t.Tick += T_Tick;   // تابع الدالة اللي كتحدّث الساعة
            t.Start();
        }
        void chargerAlerts()
        {
            int expire = Convert.ToInt32(
                ExecuteScalar(
                    "SELECT COUNT(*) FROM Medicaments WHERE date_expiration < GETDATE()"));

            int procheExpire = Convert.ToInt32(
                ExecuteScalar(
                    @"SELECT COUNT(*) FROM Medicaments 
              WHERE date_expiration BETWEEN GETDATE() AND DATEADD(DAY,30,GETDATE())"
                )
            );

            int stockCritique = Convert.ToInt32(
                ExecuteScalar(
                    "SELECT COUNT(*) FROM Medicaments WHERE stock <= stock_min"
                )
            );

            lbl_expire.Text = $"🔴 {expire} médicaments expirés";
            lbl_procheExpire.Text = $"🟠 {procheExpire} proches d'expiration";
            lbl_stockCritiqueAlert.Text = $"⚠️ {stockCritique} stocks critiques";

            lbl_expire.ForeColor = Color.Red;
            lbl_procheExpire.ForeColor = Color.Orange;
            lbl_stockCritiqueAlert.ForeColor = Color.DarkOrange;
        }

        private void btn_alerts_Click(object sender, EventArgs e)
        {
            Alerte a = new Alerte();
            a.ShowDialog();
        }
    }
}
