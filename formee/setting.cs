using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Getpharmacie.formee.parametre;

namespace Getpharmacie.formee
{
    public partial class setting : Form
    {
        public setting()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formee.parametre.activation ac = new formee.parametre.activation();
            ac.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formee.parametre.utilisateur ac = new formee.parametre.utilisateur();
            ac.ShowDialog();
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formee.parametre.serveer ac = new formee.parametre.serveer();
            ac.ShowDialog();
        }

        private void linkLabel8_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string currentVersion = Application.ProductVersion;

            

            string versionUrl = "https://raw.githubusercontent.com/hamzaettajer95/GetPharmacie/main/verssion.txt";
            WebClient wcp = new WebClient();
            string onlineVersion=wcp.DownloadString(versionUrl).Trim();
            MessageBox.Show("fichier verssion est telecharger ");

            Version local = new Version(currentVersion);
            Version online = new Version(onlineVersion);
            if (online > local)
            {
                MessageBox.Show(                   
                    "Votre verssion :" + local +
                    "\n dernier verssion :: " + online
                );
                //string zipUrl = "https://github.com/hamzaettajer95/GetPharmacie/raw/refs/heads/main/myAppUpdate.zip" + "?ts=" + DateTime.Now.Ticks;
                //string savePath = Path.Combine(Application.StartupPath, "update.zip");

                //wcp.DownloadFile(zipUrl, savePath);
                //MessageBox.Show("fichier .ZIP est telecharger ");
                DialogResult result = MessageBox.Show("Mise à jour ? ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {

                        string newApp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "updateGetPharmacie.exe");


                        if (!File.Exists(newApp))
                        {
                            MessageBox.Show("No existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }


                        Process.Start(newApp);

                        Application.Exit();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                
            }


        
            else
            {
                MessageBox.Show("votre logiciel est mise a jour");
            }

        }

        private void setting_Load(object sender, EventArgs e)
        {
            //gdgd
            label1.Text = login.logine;
            label6.Text = Application.ProductVersion;

            label2.Text = Properties.Settings.Default.server;
        }

        private void linkLabel7_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            formee.parametre.devloppeur dev = new formee.parametre.devloppeur();
            dev.ShowDialog();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void linkLabel9_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            logs l = new logs();
            l.ShowDialog();
        }
    }
}
