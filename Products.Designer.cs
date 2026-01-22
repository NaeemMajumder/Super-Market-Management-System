namespace SuperMarket
{
    partial class Products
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Products));
            this.ProductName = new System.Windows.Forms.TextBox();
            this.CategoryID = new System.Windows.Forms.TextBox();
            this.stock = new System.Windows.Forms.TextBox();
            this.buyingPrice = new System.Windows.Forms.TextBox();
            this.sellingPrice = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.addProduct = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.LinkLabel();
            this.productTable = new System.Windows.Forms.DataGridView();
            this.CategoryTable = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.update = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.productTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoryTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ProductName
            // 
            this.ProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ProductName.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductName.Location = new System.Drawing.Point(99, 196);
            this.ProductName.Name = "ProductName";
            this.ProductName.Size = new System.Drawing.Size(316, 38);
            this.ProductName.TabIndex = 5;
            this.ProductName.Text = "\r\n";
            this.ProductName.TextChanged += new System.EventHandler(this.ProductName_TextChanged);
            // 
            // CategoryID
            // 
            this.CategoryID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CategoryID.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CategoryID.Location = new System.Drawing.Point(99, 274);
            this.CategoryID.Name = "CategoryID";
            this.CategoryID.Size = new System.Drawing.Size(143, 38);
            this.CategoryID.TabIndex = 6;
            this.CategoryID.Text = "\r\n";
            this.CategoryID.TextChanged += new System.EventHandler(this.CategoryID_TextChanged);
            // 
            // stock
            // 
            this.stock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stock.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stock.Location = new System.Drawing.Point(263, 274);
            this.stock.Name = "stock";
            this.stock.Size = new System.Drawing.Size(152, 38);
            this.stock.TabIndex = 7;
            this.stock.Text = "\r\n";
            this.stock.TextChanged += new System.EventHandler(this.stock_TextChanged);
            // 
            // buyingPrice
            // 
            this.buyingPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.buyingPrice.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buyingPrice.Location = new System.Drawing.Point(99, 351);
            this.buyingPrice.Name = "buyingPrice";
            this.buyingPrice.Size = new System.Drawing.Size(143, 38);
            this.buyingPrice.TabIndex = 8;
            this.buyingPrice.Text = "\r\n";
            this.buyingPrice.TextChanged += new System.EventHandler(this.buyingPrice_TextChanged);
            // 
            // sellingPrice
            // 
            this.sellingPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sellingPrice.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sellingPrice.Location = new System.Drawing.Point(263, 351);
            this.sellingPrice.Name = "sellingPrice";
            this.sellingPrice.Size = new System.Drawing.Size(152, 38);
            this.sellingPrice.TabIndex = 9;
            this.sellingPrice.Text = "\r\n";
            this.sellingPrice.TextChanged += new System.EventHandler(this.sellingPrice_TextChanged);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(93, 426);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(325, 22);
            this.dateTimePicker1.TabIndex = 10;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // addProduct
            // 
            this.addProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(156)))), ((int)(((byte)(134)))));
            this.addProduct.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addProduct.ForeColor = System.Drawing.Color.White;
            this.addProduct.Location = new System.Drawing.Point(305, 467);
            this.addProduct.Name = "addProduct";
            this.addProduct.Size = new System.Drawing.Size(113, 40);
            this.addProduct.TabIndex = 11;
            this.addProduct.Text = " Add";
            this.addProduct.UseVisualStyleBackColor = false;
            this.addProduct.Click += new System.EventHandler(this.addProduct_Click);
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
            this.back.Location = new System.Drawing.Point(96, 473);
            this.back.Name = "back";
            this.back.Padding = new System.Windows.Forms.Padding(2);
            this.back.Size = new System.Drawing.Size(61, 31);
            this.back.TabIndex = 12;
            this.back.TabStop = true;
            this.back.Text = "back";
            this.back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.back_LinkClicked);
            // 
            // productTable
            // 
            this.productTable.BackgroundColor = System.Drawing.Color.White;
            this.productTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productTable.Location = new System.Drawing.Point(554, 154);
            this.productTable.Name = "productTable";
            this.productTable.RowHeadersWidth = 51;
            this.productTable.RowTemplate.Height = 24;
            this.productTable.Size = new System.Drawing.Size(368, 188);
            this.productTable.TabIndex = 13;
            this.productTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productTable_CellClick);
            this.productTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productTable_CellContentClick);
            // 
            // CategoryTable
            // 
            this.CategoryTable.BackgroundColor = System.Drawing.Color.White;
            this.CategoryTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CategoryTable.Location = new System.Drawing.Point(554, 407);
            this.CategoryTable.Name = "CategoryTable";
            this.CategoryTable.RowHeadersWidth = 51;
            this.CategoryTable.RowTemplate.Height = 24;
            this.CategoryTable.Size = new System.Drawing.Size(368, 123);
            this.CategoryTable.TabIndex = 14;
            this.CategoryTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CategoryTable_CellContentClick);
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
            // update
            // 
            this.update.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.update.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.ForeColor = System.Drawing.Color.White;
            this.update.Location = new System.Drawing.Point(186, 467);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(113, 40);
            this.update.TabIndex = 15;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = false;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.Color.Red;
            this.delete.Font = new System.Drawing.Font("Microsoft YaHei", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete.ForeColor = System.Drawing.Color.White;
            this.delete.Location = new System.Drawing.Point(846, 117);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(76, 31);
            this.delete.TabIndex = 16;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // Products
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.update);
            this.Controls.Add(this.CategoryTable);
            this.Controls.Add(this.productTable);
            this.Controls.Add(this.back);
            this.Controls.Add(this.addProduct);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.sellingPrice);
            this.Controls.Add(this.buyingPrice);
            this.Controls.Add(this.stock);
            this.Controls.Add(this.CategoryID);
            this.Controls.Add(this.ProductName);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Products";
            this.Text = "Products | Super Market Management System";
            ((System.ComponentModel.ISupportInitialize)(this.productTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoryTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox ProductName;
        private System.Windows.Forms.TextBox CategoryID;
        private System.Windows.Forms.TextBox stock;
        private System.Windows.Forms.TextBox buyingPrice;
        private System.Windows.Forms.TextBox sellingPrice;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button addProduct;
        private System.Windows.Forms.LinkLabel back;
        private System.Windows.Forms.DataGridView productTable;
        private System.Windows.Forms.DataGridView CategoryTable;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button delete;
    }
}