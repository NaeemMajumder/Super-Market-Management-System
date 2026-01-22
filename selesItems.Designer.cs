namespace SuperMarket
{
    partial class selesItems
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(selesItems));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.productList = new System.Windows.Forms.DataGridView();
            this.quantity = new System.Windows.Forms.TextBox();
            this.price = new System.Windows.Forms.TextBox();
            this.saleItems = new System.Windows.Forms.Button();
            this.showSalesID = new System.Windows.Forms.TextBox();
            this.AddItem = new System.Windows.Forms.Button();
            this.Done = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.ProductID = new System.Windows.Forms.TextBox();
            this.purchaseItems = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.purchaseItems)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1000, 600);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // productList
            // 
            this.productList.BackgroundColor = System.Drawing.Color.White;
            this.productList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productList.Location = new System.Drawing.Point(513, 437);
            this.productList.Name = "productList";
            this.productList.RowHeadersWidth = 51;
            this.productList.RowTemplate.Height = 24;
            this.productList.Size = new System.Drawing.Size(427, 125);
            this.productList.TabIndex = 3;
            this.productList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productList_CellContentClick);
            // 
            // quantity
            // 
            this.quantity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.quantity.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quantity.Location = new System.Drawing.Point(94, 336);
            this.quantity.Name = "quantity";
            this.quantity.Size = new System.Drawing.Size(141, 38);
            this.quantity.TabIndex = 6;
            this.quantity.Text = "\r\n";
            this.quantity.TextChanged += new System.EventHandler(this.quantity_TextChanged);
            // 
            // price
            // 
            this.price.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.price.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.price.Location = new System.Drawing.Point(258, 336);
            this.price.Name = "price";
            this.price.Size = new System.Drawing.Size(150, 38);
            this.price.TabIndex = 7;
            this.price.Text = "\r\n";
            this.price.TextChanged += new System.EventHandler(this.price_TextChanged);
            // 
            // saleItems
            // 
            this.saleItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(191)))), ((int)(((byte)(99)))));
            this.saleItems.FlatAppearance.BorderSize = 0;
            this.saleItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saleItems.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saleItems.ForeColor = System.Drawing.Color.White;
            this.saleItems.Location = new System.Drawing.Point(94, 186);
            this.saleItems.Margin = new System.Windows.Forms.Padding(0);
            this.saleItems.Name = "saleItems";
            this.saleItems.Size = new System.Drawing.Size(141, 26);
            this.saleItems.TabIndex = 8;
            this.saleItems.Text = "Generate SaleID";
            this.saleItems.UseVisualStyleBackColor = false;
            this.saleItems.Click += new System.EventHandler(this.saleItems_Click);
            // 
            // showSalesID
            // 
            this.showSalesID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.showSalesID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.showSalesID.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showSalesID.Location = new System.Drawing.Point(311, 186);
            this.showSalesID.Name = "showSalesID";
            this.showSalesID.ReadOnly = true;
            this.showSalesID.Size = new System.Drawing.Size(61, 38);
            this.showSalesID.TabIndex = 10;
            this.showSalesID.Text = "\r\n";
            this.showSalesID.TextChanged += new System.EventHandler(this.showSalesID_TextChanged);
            // 
            // AddItem
            // 
            this.AddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(156)))), ((int)(((byte)(134)))));
            this.AddItem.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddItem.ForeColor = System.Drawing.Color.White;
            this.AddItem.Location = new System.Drawing.Point(84, 391);
            this.AddItem.Name = "AddItem";
            this.AddItem.Size = new System.Drawing.Size(124, 42);
            this.AddItem.TabIndex = 11;
            this.AddItem.Text = "Add Item";
            this.AddItem.UseVisualStyleBackColor = false;
            this.AddItem.Click += new System.EventHandler(this.AddItem_Click);
            // 
            // Done
            // 
            this.Done.BackColor = System.Drawing.Color.RoyalBlue;
            this.Done.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Done.ForeColor = System.Drawing.Color.White;
            this.Done.Location = new System.Drawing.Point(294, 391);
            this.Done.Name = "Done";
            this.Done.Size = new System.Drawing.Size(124, 42);
            this.Done.TabIndex = 12;
            this.Done.Text = "Done";
            this.Done.UseVisualStyleBackColor = false;
            this.Done.Click += new System.EventHandler(this.Done_Click);
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.Red;
            this.Back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Back.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.Color.White;
            this.Back.Location = new System.Drawing.Point(42, 531);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(77, 40);
            this.Back.TabIndex = 13;
            this.Back.Text = "back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // ProductID
            // 
            this.ProductID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ProductID.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProductID.Location = new System.Drawing.Point(94, 254);
            this.ProductID.Name = "ProductID";
            this.ProductID.Size = new System.Drawing.Size(314, 38);
            this.ProductID.TabIndex = 14;
            this.ProductID.Text = "\r\n";
            this.ProductID.TextChanged += new System.EventHandler(this.ProductID_TextChanged);
            // 
            // purchaseItems
            // 
            this.purchaseItems.BackgroundColor = System.Drawing.Color.White;
            this.purchaseItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.purchaseItems.Location = new System.Drawing.Point(513, 149);
            this.purchaseItems.Name = "purchaseItems";
            this.purchaseItems.RowHeadersWidth = 51;
            this.purchaseItems.RowTemplate.Height = 24;
            this.purchaseItems.Size = new System.Drawing.Size(427, 225);
            this.purchaseItems.TabIndex = 15;
            this.purchaseItems.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.purchaseItems_CellContentClick);
            // 
            // selesItems
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(998, 599);
            this.Controls.Add(this.purchaseItems);
            this.Controls.Add(this.ProductID);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.Done);
            this.Controls.Add(this.AddItem);
            this.Controls.Add(this.showSalesID);
            this.Controls.Add(this.saleItems);
            this.Controls.Add(this.price);
            this.Controls.Add(this.quantity);
            this.Controls.Add(this.productList);
            this.Controls.Add(this.pictureBox1);
            this.Name = "selesItems";
            this.Text = "selesItems";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.purchaseItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView productList;
        private System.Windows.Forms.TextBox quantity;
        private System.Windows.Forms.TextBox price;
        private System.Windows.Forms.Button saleItems;
        private System.Windows.Forms.TextBox showSalesID;
        private System.Windows.Forms.Button AddItem;
        private System.Windows.Forms.Button Done;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.TextBox ProductID;
        private System.Windows.Forms.DataGridView purchaseItems;
    }
}