namespace SuperMarket
{
    partial class category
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(category));
            this.description = new System.Windows.Forms.TextBox();
            this.create_category = new System.Windows.Forms.Button();
            this.categoryName = new System.Windows.Forms.TextBox();
            this.back = new System.Windows.Forms.LinkLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.update = new System.Windows.Forms.Button();
            this.categoryTable = new System.Windows.Forms.DataGridView();
            this.delete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoryTable)).BeginInit();
            this.SuspendLayout();
            // 
            // description
            // 
            this.description.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.description.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.description.Location = new System.Drawing.Point(105, 314);
            this.description.Multiline = true;
            this.description.Name = "description";
            this.description.Size = new System.Drawing.Size(314, 77);
            this.description.TabIndex = 6;
            this.description.Text = "\r\n";
            this.description.TextChanged += new System.EventHandler(this.description_TextChanged);
            // 
            // create_category
            // 
            this.create_category.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(156)))), ((int)(((byte)(134)))));
            this.create_category.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.create_category.ForeColor = System.Drawing.Color.White;
            this.create_category.Location = new System.Drawing.Point(308, 409);
            this.create_category.Name = "create_category";
            this.create_category.Size = new System.Drawing.Size(120, 42);
            this.create_category.TabIndex = 8;
            this.create_category.Text = "Create";
            this.create_category.UseVisualStyleBackColor = false;
            this.create_category.Click += new System.EventHandler(this.create_category_Click);
            // 
            // categoryName
            // 
            this.categoryName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.categoryName.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.categoryName.Location = new System.Drawing.Point(105, 235);
            this.categoryName.Name = "categoryName";
            this.categoryName.Size = new System.Drawing.Size(314, 38);
            this.categoryName.TabIndex = 9;
            this.categoryName.Text = "\r\n";
            this.categoryName.TextChanged += new System.EventHandler(this.categoryName_TextChanged);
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
            this.back.Location = new System.Drawing.Point(100, 420);
            this.back.Name = "back";
            this.back.Padding = new System.Windows.Forms.Padding(2);
            this.back.Size = new System.Drawing.Size(61, 31);
            this.back.TabIndex = 13;
            this.back.TabStop = true;
            this.back.Text = "back";
            this.back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.back_LinkClicked);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // update
            // 
            this.update.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.update.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.ForeColor = System.Drawing.Color.White;
            this.update.Location = new System.Drawing.Point(189, 409);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(113, 40);
            this.update.TabIndex = 16;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = false;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // categoryTable
            // 
            this.categoryTable.BackgroundColor = System.Drawing.Color.White;
            this.categoryTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.categoryTable.Location = new System.Drawing.Point(558, 193);
            this.categoryTable.Name = "categoryTable";
            this.categoryTable.RowHeadersWidth = 51;
            this.categoryTable.RowTemplate.Height = 24;
            this.categoryTable.Size = new System.Drawing.Size(369, 265);
            this.categoryTable.TabIndex = 18;
            this.categoryTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.categoryTable_CellClick);
            this.categoryTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.categoryTable_CellContentClick);
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.Color.Red;
            this.delete.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete.ForeColor = System.Drawing.Color.White;
            this.delete.Location = new System.Drawing.Point(843, 419);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(76, 31);
            this.delete.TabIndex = 20;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_Click_1);
            // 
            // category
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 599);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.categoryTable);
            this.Controls.Add(this.update);
            this.Controls.Add(this.back);
            this.Controls.Add(this.categoryName);
            this.Controls.Add(this.create_category);
            this.Controls.Add(this.description);
            this.Controls.Add(this.pictureBox1);
            this.Name = "category";
            this.Text = "Category | Super Market Management System";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoryTable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox description;
        private System.Windows.Forms.Button create_category;
        private System.Windows.Forms.TextBox categoryName;
        private System.Windows.Forms.LinkLabel back;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.DataGridView categoryTable;
        private System.Windows.Forms.Button delete;
    }
}