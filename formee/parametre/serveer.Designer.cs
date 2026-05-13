namespace Getpharmacie.formee.parametre
{
    partial class serveer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_test = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btn_connecter = new Guna.UI2.WinForms.Guna2GradientButton();
            this.txb_server = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_basedonne = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_user = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_password = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_test
            // 
            this.btn_test.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_test.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_test.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_test.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_test.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_test.FillColor2 = System.Drawing.Color.Lime;
            this.btn_test.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_test.ForeColor = System.Drawing.Color.White;
            this.btn_test.Location = new System.Drawing.Point(244, 371);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(180, 45);
            this.btn_test.TabIndex = 0;
            this.btn_test.Text = "Tester connection";
            this.btn_test.Click += new System.EventHandler(this.btn_test_Click);
            // 
            // btn_connecter
            // 
            this.btn_connecter.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_connecter.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_connecter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_connecter.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_connecter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_connecter.Enabled = false;
            this.btn_connecter.FillColor2 = System.Drawing.Color.Lime;
            this.btn_connecter.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_connecter.ForeColor = System.Drawing.Color.White;
            this.btn_connecter.Image = global::Getpharmacie.Properties.Resources.save_file_disk_open_searsh_loading_clipboard_1513;
            this.btn_connecter.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_connecter.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_connecter.Location = new System.Drawing.Point(12, 371);
            this.btn_connecter.Name = "btn_connecter";
            this.btn_connecter.Size = new System.Drawing.Size(180, 45);
            this.btn_connecter.TabIndex = 1;
            this.btn_connecter.Text = "Save";
            this.btn_connecter.Click += new System.EventHandler(this.btn_connecter_Click);
            // 
            // txb_server
            // 
            this.txb_server.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_server.DefaultText = "";
            this.txb_server.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_server.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_server.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_server.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_server.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_server.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_server.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_server.Location = new System.Drawing.Point(153, 43);
            this.txb_server.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txb_server.Name = "txb_server";
            this.txb_server.PlaceholderText = "";
            this.txb_server.SelectedText = "";
            this.txb_server.Size = new System.Drawing.Size(271, 42);
            this.txb_server.TabIndex = 2;
            // 
            // txb_basedonne
            // 
            this.txb_basedonne.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_basedonne.DefaultText = "";
            this.txb_basedonne.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_basedonne.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_basedonne.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_basedonne.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_basedonne.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_basedonne.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_basedonne.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_basedonne.Location = new System.Drawing.Point(153, 115);
            this.txb_basedonne.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txb_basedonne.Name = "txb_basedonne";
            this.txb_basedonne.PlaceholderText = "";
            this.txb_basedonne.SelectedText = "";
            this.txb_basedonne.Size = new System.Drawing.Size(271, 42);
            this.txb_basedonne.TabIndex = 3;
            // 
            // txb_user
            // 
            this.txb_user.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_user.DefaultText = "";
            this.txb_user.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_user.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_user.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_user.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_user.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_user.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_user.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_user.Location = new System.Drawing.Point(153, 187);
            this.txb_user.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txb_user.Name = "txb_user";
            this.txb_user.PlaceholderText = "";
            this.txb_user.SelectedText = "";
            this.txb_user.Size = new System.Drawing.Size(271, 42);
            this.txb_user.TabIndex = 4;
            // 
            // txb_password
            // 
            this.txb_password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_password.DefaultText = "";
            this.txb_password.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txb_password.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txb_password.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_password.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txb_password.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_password.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txb_password.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txb_password.Location = new System.Drawing.Point(153, 259);
            this.txb_password.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txb_password.Name = "txb_password";
            this.txb_password.PlaceholderText = "";
            this.txb_password.SelectedText = "";
            this.txb_password.Size = new System.Drawing.Size(271, 42);
            this.txb_password.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gill Sans MT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 33);
            this.label1.TabIndex = 6;
            this.label1.Text = "Server";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Gill Sans MT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 33);
            this.label2.TabIndex = 7;
            this.label2.Text = "Data Base";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Gill Sans MT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 259);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 33);
            this.label4.TabIndex = 9;
            this.label4.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Gill Sans MT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 33);
            this.label3.TabIndex = 10;
            this.label3.Text = "User Id";
            // 
            // serveer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(455, 435);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txb_password);
            this.Controls.Add(this.txb_user);
            this.Controls.Add(this.txb_basedonne);
            this.Controls.Add(this.txb_server);
            this.Controls.Add(this.btn_connecter);
            this.Controls.Add(this.btn_test);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "serveer";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "serveer";
            this.Load += new System.EventHandler(this.serveer_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientButton btn_test;
        private Guna.UI2.WinForms.Guna2GradientButton btn_connecter;
        private Guna.UI2.WinForms.Guna2TextBox txb_server;
        private Guna.UI2.WinForms.Guna2TextBox txb_basedonne;
        private Guna.UI2.WinForms.Guna2TextBox txb_user;
        private Guna.UI2.WinForms.Guna2TextBox txb_password;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}