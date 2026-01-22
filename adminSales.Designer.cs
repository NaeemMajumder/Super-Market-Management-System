namespace SuperMarket
{
    partial class adminSales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminSales));
            this.back = new System.Windows.Forms.LinkLabel();
            this.todaySaleGrid = new System.Windows.Forms.DataGridView();
            this.totalSaleGrid = new System.Windows.Forms.DataGridView();
            this.totalSales = new System.Windows.Forms.Label();
            this.allCustomers = new System.Windows.Forms.Label();
            this.totalOrder = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.todaySaleGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.totalSaleGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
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
            this.back.Location = new System.Drawing.Point(28, 545);
            this.back.Name = "back";
            this.back.Padding = new System.Windows.Forms.Padding(2);
            this.back.Size = new System.Drawing.Size(61, 31);
            this.back.TabIndex = 13;
            this.back.TabStop = true;
            this.back.Text = "back";
            this.back.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.back_LinkClicked);
            // 
            // todaySaleGrid
            // 
            this.todaySaleGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(206)))), ((int)(((byte)(197)))));
            this.todaySaleGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.todaySaleGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.todaySaleGrid.Location = new System.Drawing.Point(219, 379);
            this.todaySaleGrid.Name = "todaySaleGrid";
            this.todaySaleGrid.RowHeadersWidth = 51;
            this.todaySaleGrid.RowTemplate.Height = 24;
            this.todaySaleGrid.Size = new System.Drawing.Size(251, 99);
            this.todaySaleGrid.TabIndex = 14;
            this.todaySaleGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.todaySaleGrid_CellContentClick);
            // 
            // totalSaleGrid
            // 
            this.totalSaleGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(206)))), ((int)(((byte)(197)))));
            this.totalSaleGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.totalSaleGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.totalSaleGrid.Location = new System.Drawing.Point(530, 215);
            this.totalSaleGrid.Name = "totalSaleGrid";
            this.totalSaleGrid.RowHeadersWidth = 51;
            this.totalSaleGrid.RowTemplate.Height = 24;
            this.totalSaleGrid.Size = new System.Drawing.Size(253, 99);
            this.totalSaleGrid.TabIndex = 15;
            this.totalSaleGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.totalSaleGrid_CellContentClick);
            // 
            // totalSales
            // 
            this.totalSales.AutoSize = true;
            this.totalSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(206)))), ((int)(((byte)(197)))));
            this.totalSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalSales.Location = new System.Drawing.Point(694, 372);
            this.totalSales.Name = "totalSales";
            this.totalSales.Size = new System.Drawing.Size(64, 25);
            this.totalSales.TabIndex = 17;
            this.totalSales.Text = "label1";
            this.totalSales.Click += new System.EventHandler(this.totalSales_Click);
            // 
            // allCustomers
            // 
            this.allCustomers.AutoSize = true;
            this.allCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(206)))), ((int)(((byte)(197)))));
            this.allCustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.allCustomers.Location = new System.Drawing.Point(568, 370);
            this.allCustomers.Name = "allCustomers";
            this.allCustomers.Size = new System.Drawing.Size(64, 25);
            this.allCustomers.TabIndex = 17;
            this.allCustomers.Text = "label1";
            this.allCustomers.Click += new System.EventHandler(this.allCustomers_Click);
            // 
            // totalOrder
            // 
            this.totalOrder.AutoSize = true;
            this.totalOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(206)))), ((int)(((byte)(197)))));
            this.totalOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalOrder.Location = new System.Drawing.Point(702, 454);
            this.totalOrder.Name = "totalOrder";
            this.totalOrder.Size = new System.Drawing.Size(64, 25);
            this.totalOrder.TabIndex = 18;
            this.totalOrder.Text = "label1";
            this.totalOrder.Click += new System.EventHandler(this.totalOrder_Click);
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
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // adminSales
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(999, 598);
            this.Controls.Add(this.totalOrder);
            this.Controls.Add(this.allCustomers);
            this.Controls.Add(this.totalSales);
            this.Controls.Add(this.totalSaleGrid);
            this.Controls.Add(this.todaySaleGrid);
            this.Controls.Add(this.back);
            this.Controls.Add(this.pictureBox1);
            this.Name = "adminSales";
            this.Text = "adminSales";
            ((System.ComponentModel.ISupportInitialize)(this.todaySaleGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.totalSaleGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.LinkLabel back;
        private System.Windows.Forms.DataGridView todaySaleGrid;
        private System.Windows.Forms.DataGridView totalSaleGrid;
        private System.Windows.Forms.Label totalSales;
        private System.Windows.Forms.Label allCustomers;
        private System.Windows.Forms.Label totalOrder;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}