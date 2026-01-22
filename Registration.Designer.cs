namespace SuperMarket
{
    partial class Registration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registration));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Role_Seller = new System.Windows.Forms.RadioButton();
            this.Role_Admin = new System.Windows.Forms.RadioButton();
            this.register = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.LinkLabel();
            this.fullname = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Window;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Role_Seller
            // 
            this.Role_Seller.AutoSize = true;
            this.Role_Seller.BackColor = System.Drawing.SystemColors.Window;
            this.Role_Seller.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Role_Seller.Location = new System.Drawing.Point(825, 318);
            this.Role_Seller.Name = "Role_Seller";
            this.Role_Seller.Size = new System.Drawing.Size(85, 31);
            this.Role_Seller.TabIndex = 2;
            this.Role_Seller.TabStop = true;
            this.Role_Seller.Text = "Seller";
            this.Role_Seller.UseVisualStyleBackColor = false;
            this.Role_Seller.CheckedChanged += new System.EventHandler(this.Role_Seller_CheckedChanged);
            // 
            // Role_Admin
            // 
            this.Role_Admin.AutoSize = true;
            this.Role_Admin.BackColor = System.Drawing.SystemColors.Window;
            this.Role_Admin.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Role_Admin.Location = new System.Drawing.Point(723, 318);
            this.Role_Admin.Name = "Role_Admin";
            this.Role_Admin.Size = new System.Drawing.Size(96, 31);
            this.Role_Admin.TabIndex = 3;
            this.Role_Admin.TabStop = true;
            this.Role_Admin.Text = "Admin";
            this.Role_Admin.UseVisualStyleBackColor = false;
            this.Role_Admin.CheckedChanged += new System.EventHandler(this.Role_Admin_CheckedChanged);
            // 
            // register
            // 
            this.register.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(156)))), ((int)(((byte)(134)))));
            this.register.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register.ForeColor = System.Drawing.Color.White;
            this.register.Location = new System.Drawing.Point(657, 388);
            this.register.Name = "register";
            this.register.Size = new System.Drawing.Size(295, 55);
            this.register.TabIndex = 5;
            this.register.Text = "Register";
            this.register.UseVisualStyleBackColor = false;
            this.register.Click += new System.EventHandler(this.register_Click);
            // 
            // back
            // 
            this.back.ActiveLinkColor = System.Drawing.Color.Black;
            this.back.AutoSize = true;
            this.back.BackColor = System.Drawing.SystemColors.HotTrack;
            this.back.DisabledLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.back.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.back.LinkColor = System.Drawing.Color.White;
            this.back.Location = new System.Drawing.Point(661, 465);
            this.back.Name = "back";
            this.back.Padding = new System.Windows.Forms.Padding(2);
            this.back.Size = new System.Drawing.Size(61, 31);
            this.back.TabIndex = 6;
            this.back.TabStop = true;
            this.back.Text = "back";
            this.back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.back_LinkClicked);
            // 
            // fullname
            // 
            this.fullname.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.fullname.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullname.Location = new System.Drawing.Point(704, 224);
            this.fullname.Name = "fullname";
            this.fullname.Size = new System.Drawing.Size(229, 38);
            this.fullname.TabIndex = 4;
            this.fullname.Text = "\r\n";
            this.fullname.TextChanged += new System.EventHandler(this.fullname_TextChanged);
            // 
            // Registration
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1002, 599);
            this.Controls.Add(this.back);
            this.Controls.Add(this.register);
            this.Controls.Add(this.fullname);
            this.Controls.Add(this.Role_Admin);
            this.Controls.Add(this.Role_Seller);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Registration";
            this.Text = "Registration | Super Market Management System";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton Role_Seller;
        private System.Windows.Forms.RadioButton Role_Admin;
        private System.Windows.Forms.Button register;
        private System.Windows.Forms.LinkLabel back;
        private System.Windows.Forms.TextBox fullname;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}