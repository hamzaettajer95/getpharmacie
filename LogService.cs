using System;
using System.Data.SqlClient;
using System.Windows.Forms;

using Getpharmacie;
using Getpharmacie.formee;

public static class LogService
{
    static SqlConnection cn = new SqlConnection(Form1.conx);

    public static void ecrire_logg(string action)
    {
        try
        {
            if (cn.State == System.Data.ConnectionState.Closed)
                cn.Open();

            string logs = @"INSERT INTO Logs (utilisateur_id, actioon)
                            VALUES (@u, @p)";

            using (SqlCommand cmd = new SqlCommand(logs, cn))
            {
                cmd.Parameters.AddWithValue("@u", login.id_utilisateur);
                cmd.Parameters.AddWithValue("@p", action);
                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur Log",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            cn.Close();
        }
    }
}
