namespace SuperMarket
{
    partial class sellerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sellerDashboard));
            this.pos = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.logout = new System.Windows.Forms.Button();
            this.sallReport = new System.Windows.Forms.Button();
            this.changePass = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pos
            // 
            this.pos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(197)))), ((int)(((byte)(155)))));
            this.pos.FlatAppearance.BorderSize = 0;
            this.pos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pos.Font = new System.Drawing.Font("Lucida Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pos.ForeColor = System.Drawing.Color.White;
            this.pos.Location = new System.Drawing.Point(341, 237);
            this.pos.Name = "pos";
            this.pos.Size = new System.Drawing.Size(176, 42);
            this.pos.TabIndex = 7;
            this.pos.Text = "Point of Sale";
            this.pos.UseVisualStyleBackColor = false;
            this.pos.Click += new System.EventHandler(this.pos_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // logout
            // 
            this.logout.BackColor = System.Drawing.Color.IndianRed;
            this.logout.FlatAppearance.BorderSize = 0;
            this.logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logout.Font = new System.Drawing.Font("Lucida Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logout.ForeColor = System.Drawing.Color.White;
            this.logout.Location = new System.Drawing.Point(139, 489);
            this.logout.Name = "logout";
            this.logout.Size = new System.Drawing.Size(104, 41);
            this.logout.TabIndex = 11;
            this.logout.Text = "Logout";
            this.logout.UseVisualStyleBackColor = false;
            this.logout.Click += new System.EventHandler(this.logout_Click);
            // 
            // sallReport
            // 
            this.sallReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(197)))), ((int)(((byte)(155)))));
            this.sallReport.FlatAppearance.BorderSize = 0;
            this.sallReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sallReport.Font = new System.Drawing.Font("Lucida Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sallReport.ForeColor = System.Drawing.Color.White;
            this.sallReport.Location = new System.Drawing.Point(607, 237);
            this.sallReport.Name = "sallReport";
            this.sallReport.Size = new System.Drawing.Size(188, 42);
            this.sallReport.TabIndex = 12;
            this.sallReport.Text = "My Sales Report";
            this.sallReport.UseVisualStyleBackColor = false;
            this.sallReport.Click += new System.EventHandler(this.sallReport_Click);
            // 
            // changePass
            // 
            this.changePass.BackColor = System.Drawing.Color.White;
            this.changePass.FlatAppearance.BorderSize = 0;
            this.changePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.changePass.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changePass.ForeColor = System.Drawing.Color.Black;
            this.changePass.Location = new System.Drawing.Point(612, 115);
            this.changePass.Name = "changePass";
            this.changePass.Size = new System.Drawing.Size(128, 32);
            this.changePass.TabIndex = 14;
            this.changePass.Text = "Change Password";
            this.changePass.UseVisualStyleBackColor = false;
            this.changePass.Click += new System.EventHandler(this.changePass_Click);
            // 
            // sellerDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 599);
            this.Controls.Add(this.changePass);
            this.Controls.Add(this.sallReport);
            this.Controls.Add(this.logout);
            this.Controls.Add(this.pos);
            this.Controls.Add(this.pictureBox1);
            this.Name = "sellerDashboard";
            this.Text = "sellerDashboard";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button pos;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button logout;
        private System.Windows.Forms.Button sallReport;
        private System.Windows.Forms.Button changePass;
    }
}