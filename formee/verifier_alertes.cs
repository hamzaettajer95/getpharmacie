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
    public partial class verifier_alertes : Form
    {
        public verifier_alertes(int _ID,int _id_medicament,string _typp)
        {
            InitializeComponent();
            id = _ID;
            id_medicament=_id_medicament;
            typp=_typp;
        }
        int id;
        int id_medicament;
        string typp;
        SqlConnection cn = new SqlConnection(Form1.conx);
        private void verifier_alertes_Load(object sender, EventArgs e)
        {
            label1.Text = "Id Alerte : " + id + " & Id medimament : " + id_medicament +" & Type : "+typp;
            if (typp == "Expiration") // date ex
            {
                guna2GroupBox2.Enabled = true;
                

            }
            else //Stock
            {
                guna2GroupBox1.Enabled = true;

                //INSERT INTO Achats
//                (
//                    fournisseur_id,
//                    medicament_id,
//                    quantite,
//                    prix_achat,
//                    date_achat,
//                    total,
//                    utilisateur_id
//                )
//                SELECT
//                      1,
//                       m.medicament_id,
//                       @quantite,
//                       m.prix_achat,
//    GETDATE(),
//    (@quantite * m.prix_achat),
//    @utilisateur_id
//FROM Medicaments m
//WHERE m.medicament_id = @medicament_id;
            }
        }
    }
}
