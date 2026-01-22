namespace SuperMarket
{
    partial class changePass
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(changePass));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.currentPass = new System.Windows.Forms.TextBox();
            this.newPass = new System.Windows.Forms.TextBox();
            this.username = new System.Windows.Forms.TextBox();
            this.changePassword = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.LinkLabel();
            this.userId = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // currentPass
            // 
            this.currentPass.BackColor = System.Drawing.SystemColors.Window;
            this.currentPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.currentPass.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentPass.Location = new System.Drawing.Point(367, 320);
            this.currentPass.Name = "currentPass";
            this.currentPass.Size = new System.Drawing.Size(295, 38);
            this.currentPass.TabIndex = 9;
            this.currentPass.Text = "\r\n";
            this.currentPass.TextChanged += new System.EventHandler(this.currentPass_TextChanged);
            // 
            // newPass
            // 
            this.newPass.BackColor = System.Drawing.SystemColors.Window;
            this.newPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.newPass.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newPass.Location = new System.Drawing.Point(367, 391);
            this.newPass.Name = "newPass";
            this.newPass.Size = new System.Drawing.Size(295, 38);
            this.newPass.TabIndex = 10;
            this.newPass.Text = "\r\n";
            this.newPass.TextChanged += new System.EventHandler(this.newPass_TextChanged);
            // 
            // username
            // 
            this.username.BackColor = System.Drawing.SystemColors.Window;
            this.username.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.username.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.Location = new System.Drawing.Point(328, 243);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(163, 38);
            this.username.TabIndex = 11;
            this.username.Text = "\r\n";
            this.username.TextChanged += new System.EventHandler(this.username_TextChanged);
            // 
            // changePassword
            // 
            this.changePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(156)))), ((int)(((byte)(134)))));
            this.changePassword.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changePassword.ForeColor = System.Drawing.Color.White;
            this.changePassword.Location = new System.Drawing.Point(494, 449);
            this.changePassword.Name = "changePassword";
            this.changePassword.Size = new System.Drawing.Size(179, 43);
            this.changePassword.TabIndex = 12;
            this.changePassword.Text = "Change Password";
            this.changePassword.UseVisualStyleBackColor = false;
            this.changePassword.Click += new System.EventHandler(this.changePassword_Click);
            // 
            // back
            // 
            this.back.ActiveLinkColor = System.Drawing.Color.Black;
            this.back.AutoSize = true;
            this.back.BackColor = System.Drawing.SystemColors.Window;
            this.back.DisabledLinkColor = System.Drawing.Color.Lime;
            this.back.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.back.LinkColor = System.Drawing.SystemColors.ActiveCaption;
            this.back.Location = new System.Drawing.Point(333, 455);
            this.back.Name = "back";
            this.back.Padding = new System.Windows.Forms.Padding(2);
            this.back.Size = new System.Drawing.Size(61, 31);
            this.back.TabIndex = 13;
            this.back.TabStop = true;
            this.back.Text = "back";
            this.back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.back_LinkClicked);
            // 
            // userId
            // 
            this.userId.BackColor = System.Drawing.SystemColors.Window;
            this.userId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.userId.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userId.Location = new System.Drawing.Point(510, 243);
            this.userId.Name = "userId";
            this.userId.Size = new System.Drawing.Size(163, 38);
            this.userId.TabIndex = 14;
            this.userId.Text = "\r\n";
            this.userId.TextChanged += new System.EventHandler(this.userId_TextChanged);
            // 
            // changePass
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(999, 599);
            this.Controls.Add(this.userId);
            this.Controls.Add(this.back);
            this.Controls.Add(this.changePassword);
            this.Controls.Add(this.username);
            this.Controls.Add(this.newPass);
            this.Controls.Add(this.currentPass);
            this.Controls.Add(this.pictureBox1);
            this.Name = "changePass";
            this.Text = "changePassword";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox currentPass;
        private System.Windows.Forms.TextBox newPass;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.Button changePassword;
        private System.Windows.Forms.LinkLabel back;
        private System.Windows.Forms.TextBox userId;
    }
}