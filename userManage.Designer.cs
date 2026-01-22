namespace SuperMarket
{
    partial class userManage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(userManage));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.userId = new System.Windows.Forms.TextBox();
            this.fullName = new System.Windows.Forms.TextBox();
            this.username = new System.Windows.Forms.TextBox();
            this.role = new System.Windows.Forms.TextBox();
            this.update = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.userTable = new System.Windows.Forms.DataGridView();
            this.back = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userTable)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // userId
            // 
            this.userId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.userId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.userId.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userId.Location = new System.Drawing.Point(224, 236);
            this.userId.Name = "userId";
            this.userId.ReadOnly = true;
            this.userId.Size = new System.Drawing.Size(238, 38);
            this.userId.TabIndex = 5;
            this.userId.Text = "\r\n";
            this.userId.TextChanged += new System.EventHandler(this.userId_TextChanged);
            // 
            // fullName
            // 
            this.fullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.fullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.fullName.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullName.Location = new System.Drawing.Point(224, 304);
            this.fullName.Name = "fullName";
            this.fullName.ReadOnly = true;
            this.fullName.Size = new System.Drawing.Size(238, 38);
            this.fullName.TabIndex = 6;
            this.fullName.Text = "\r\n";
            this.fullName.TextChanged += new System.EventHandler(this.fullName_TextChanged);
            // 
            // username
            // 
            this.username.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.username.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.username.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.Location = new System.Drawing.Point(224, 370);
            this.username.Name = "username";
            this.username.ReadOnly = true;
            this.username.Size = new System.Drawing.Size(238, 38);
            this.username.TabIndex = 7;
            this.username.Text = "\r\n";
            this.username.TextChanged += new System.EventHandler(this.username_TextChanged);
            // 
            // role
            // 
            this.role.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.role.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.role.Location = new System.Drawing.Point(224, 431);
            this.role.Name = "role";
            this.role.Size = new System.Drawing.Size(113, 38);
            this.role.TabIndex = 8;
            this.role.Text = "\r\n";
            this.role.TextChanged += new System.EventHandler(this.role_TextChanged);
            // 
            // update
            // 
            this.update.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.update.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.ForeColor = System.Drawing.Color.White;
            this.update.Location = new System.Drawing.Point(360, 428);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(113, 40);
            this.update.TabIndex = 16;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = false;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.Color.Red;
            this.delete.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete.ForeColor = System.Drawing.Color.White;
            this.delete.Location = new System.Drawing.Point(716, 182);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(76, 31);
            this.delete.TabIndex = 17;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // userTable
            // 
            this.userTable.BackgroundColor = System.Drawing.Color.White;
            this.userTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.userTable.Location = new System.Drawing.Point(520, 220);
            this.userTable.Name = "userTable";
            this.userTable.RowHeadersWidth = 51;
            this.userTable.RowTemplate.Height = 24;
            this.userTable.Size = new System.Drawing.Size(271, 265);
            this.userTable.TabIndex = 18;
            this.userTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.userTable_CellClick_1);
            this.userTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.userTable_CellContentClick);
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
            this.back.Location = new System.Drawing.Point(29, 544);
            this.back.Name = "back";
            this.back.Padding = new System.Windows.Forms.Padding(2);
            this.back.Size = new System.Drawing.Size(61, 31);
            this.back.TabIndex = 19;
            this.back.TabStop = true;
            this.back.Text = "back";
            this.back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.back_LinkClicked);
            // 
            // userManage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(998, 597);
            this.Controls.Add(this.back);
            this.Controls.Add(this.userTable);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.update);
            this.Controls.Add(this.role);
            this.Controls.Add(this.username);
            this.Controls.Add(this.fullName);
            this.Controls.Add(this.userId);
            this.Controls.Add(this.pictureBox1);
            this.Name = "userManage";
            this.Text = "userManage";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userTable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox userId;
        private System.Windows.Forms.TextBox fullName;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.TextBox role;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.DataGridView userTable;
        private System.Windows.Forms.LinkLabel back;
    }
}