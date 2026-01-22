namespace SuperMarket
{
    partial class Login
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.username_login = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.exitSystem = new System.Windows.Forms.LinkLabel();
            this.password_login = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pictureBox1.Image = global::SuperMarket.Properties.Resources.login_page_image;
            this.pictureBox1.Location = new System.Drawing.Point(1, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // username_login
            // 
            this.username_login.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.username_login.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username_login.Location = new System.Drawing.Point(705, 223);
            this.username_login.Name = "username_login";
            this.username_login.Size = new System.Drawing.Size(229, 38);
            this.username_login.TabIndex = 1;
            this.username_login.Text = "\r\n";
            this.username_login.TextChanged += new System.EventHandler(this.username_login_TextChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(156)))), ((int)(((byte)(134)))));
            this.button1.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(649, 402);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(295, 55);
            this.button1.TabIndex = 4;
            this.button1.Text = "Login";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // exitSystem
            // 
            this.exitSystem.ActiveLinkColor = System.Drawing.Color.LightCoral;
            this.exitSystem.AutoSize = true;
            this.exitSystem.DisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.exitSystem.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitSystem.LinkColor = System.Drawing.Color.Gray;
            this.exitSystem.Location = new System.Drawing.Point(868, 477);
            this.exitSystem.Name = "exitSystem";
            this.exitSystem.Size = new System.Drawing.Size(92, 20);
            this.exitSystem.TabIndex = 5;
            this.exitSystem.TabStop = true;
            this.exitSystem.Text = "Exit System";
            this.exitSystem.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // password_login
            // 
            this.password_login.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.password_login.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_login.Location = new System.Drawing.Point(705, 318);
            this.password_login.Name = "password_login";
            this.password_login.PasswordChar = '*';
            this.password_login.Size = new System.Drawing.Size(229, 38);
            this.password_login.TabIndex = 6;
            this.password_login.TextChanged += new System.EventHandler(this.password_login_TextChanged);
            // 
            // Login
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1002, 599);
            this.Controls.Add(this.password_login);
            this.Controls.Add(this.exitSystem);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.username_login);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Login";
            this.Text = "Login | Super Market Management System";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox username_login;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.LinkLabel exitSystem;
        private System.Windows.Forms.TextBox password_login;
    }
}