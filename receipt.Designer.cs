namespace SuperMarket
{
    partial class receipt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(receipt));
            this.actualPrice = new System.Windows.Forms.Label();
            this.actualAmount = new System.Windows.Forms.Label();
            this.tax = new System.Windows.Forms.Label();
            this.TaxAmount = new System.Windows.Forms.Label();
            this.TotalAmount = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Discaunt = new System.Windows.Forms.Label();
            this.DiscountAmount = new System.Windows.Forms.Label();
            this.cash = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.phoneNumber = new System.Windows.Forms.Label();
            this.name = new System.Windows.Forms.Label();
            this.saleId = new System.Windows.Forms.Label();
            this.print = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // actualPrice
            // 
            this.actualPrice.AutoSize = true;
            this.actualPrice.Location = new System.Drawing.Point(179, 200);
            this.actualPrice.Name = "actualPrice";
            this.actualPrice.Size = new System.Drawing.Size(78, 16);
            this.actualPrice.TabIndex = 1;
            this.actualPrice.Text = "Actual Price";
            // 
            // actualAmount
            // 
            this.actualAmount.AutoSize = true;
            this.actualAmount.BackColor = System.Drawing.Color.Gainsboro;
            this.actualAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actualAmount.Location = new System.Drawing.Point(419, 200);
            this.actualAmount.Name = "actualAmount";
            this.actualAmount.Size = new System.Drawing.Size(50, 16);
            this.actualAmount.TabIndex = 2;
            this.actualAmount.Text = "label2";
            this.actualAmount.Click += new System.EventHandler(this.actualAmount_Click);
            // 
            // tax
            // 
            this.tax.AutoSize = true;
            this.tax.Location = new System.Drawing.Point(179, 227);
            this.tax.Name = "tax";
            this.tax.Size = new System.Drawing.Size(30, 16);
            this.tax.TabIndex = 3;
            this.tax.Text = "Tax";
            // 
            // TaxAmount
            // 
            this.TaxAmount.AutoSize = true;
            this.TaxAmount.BackColor = System.Drawing.Color.Gainsboro;
            this.TaxAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TaxAmount.Location = new System.Drawing.Point(419, 227);
            this.TaxAmount.Name = "TaxAmount";
            this.TaxAmount.Size = new System.Drawing.Size(50, 16);
            this.TaxAmount.TabIndex = 6;
            this.TaxAmount.Text = "label7";
            this.TaxAmount.Click += new System.EventHandler(this.TaxAmount_Click);
            // 
            // TotalAmount
            // 
            this.TotalAmount.AutoSize = true;
            this.TotalAmount.BackColor = System.Drawing.Color.Gainsboro;
            this.TotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAmount.Location = new System.Drawing.Point(409, 293);
            this.TotalAmount.Name = "TotalAmount";
            this.TotalAmount.Padding = new System.Windows.Forms.Padding(2);
            this.TotalAmount.Size = new System.Drawing.Size(63, 24);
            this.TotalAmount.TabIndex = 8;
            this.TotalAmount.Text = "label3";
            this.TotalAmount.Click += new System.EventHandler(this.TotalAmount_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(618, 582);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Discaunt
            // 
            this.Discaunt.AutoSize = true;
            this.Discaunt.Location = new System.Drawing.Point(179, 252);
            this.Discaunt.Name = "Discaunt";
            this.Discaunt.Size = new System.Drawing.Size(59, 16);
            this.Discaunt.TabIndex = 9;
            this.Discaunt.Text = "Discount";
            // 
            // DiscountAmount
            // 
            this.DiscountAmount.AutoSize = true;
            this.DiscountAmount.BackColor = System.Drawing.Color.Gainsboro;
            this.DiscountAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DiscountAmount.Location = new System.Drawing.Point(419, 252);
            this.DiscountAmount.Name = "DiscountAmount";
            this.DiscountAmount.Size = new System.Drawing.Size(50, 16);
            this.DiscountAmount.TabIndex = 10;
            this.DiscountAmount.Text = "label1";
            this.DiscountAmount.Click += new System.EventHandler(this.DiscountAmount_Click);
            // 
            // cash
            // 
            this.cash.AutoSize = true;
            this.cash.BackColor = System.Drawing.Color.Gainsboro;
            this.cash.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cash.Location = new System.Drawing.Point(419, 317);
            this.cash.Name = "cash";
            this.cash.Size = new System.Drawing.Size(50, 16);
            this.cash.TabIndex = 11;
            this.cash.Text = "label1";
            this.cash.Click += new System.EventHandler(this.cash_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Gainsboro;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(438, 333);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "0";
            // 
            // phoneNumber
            // 
            this.phoneNumber.AutoSize = true;
            this.phoneNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phoneNumber.Location = new System.Drawing.Point(302, 93);
            this.phoneNumber.Name = "phoneNumber";
            this.phoneNumber.Size = new System.Drawing.Size(86, 18);
            this.phoneNumber.TabIndex = 14;
            this.phoneNumber.Text = "Actual Price";
            this.phoneNumber.Click += new System.EventHandler(this.phoneNumber_Click);
            // 
            // name
            // 
            this.name.AutoSize = true;
            this.name.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name.Location = new System.Drawing.Point(302, 111);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(86, 18);
            this.name.TabIndex = 15;
            this.name.Text = "Actual Price";
            this.name.Click += new System.EventHandler(this.name_Click);
            // 
            // saleId
            // 
            this.saleId.AutoSize = true;
            this.saleId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saleId.Location = new System.Drawing.Point(162, 39);
            this.saleId.Name = "saleId";
            this.saleId.Size = new System.Drawing.Size(86, 18);
            this.saleId.TabIndex = 16;
            this.saleId.Text = "Actual Price";
            this.saleId.Click += new System.EventHandler(this.saleId_Click);
            // 
            // print
            // 
            this.print.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.print.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.print.ForeColor = System.Drawing.Color.White;
            this.print.Location = new System.Drawing.Point(478, 524);
            this.print.Name = "print";
            this.print.Size = new System.Drawing.Size(128, 45);
            this.print.TabIndex = 17;
            this.print.Text = "Print";
            this.print.UseVisualStyleBackColor = false;
            this.print.Click += new System.EventHandler(this.print_Click);
            // 
            // receipt
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(618, 581);
            this.Controls.Add(this.print);
            this.Controls.Add(this.saleId);
            this.Controls.Add(this.name);
            this.Controls.Add(this.phoneNumber);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cash);
            this.Controls.Add(this.DiscountAmount);
            this.Controls.Add(this.Discaunt);
            this.Controls.Add(this.TotalAmount);
            this.Controls.Add(this.TaxAmount);
            this.Controls.Add(this.tax);
            this.Controls.Add(this.actualAmount);
            this.Controls.Add(this.actualPrice);
            this.Controls.Add(this.pictureBox1);
            this.Name = "receipt";
            this.Text = "receipt";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label actualPrice;
        private System.Windows.Forms.Label actualAmount;
        private System.Windows.Forms.Label tax;
        private System.Windows.Forms.Label TaxAmount;
        private System.Windows.Forms.Label TotalAmount;
        private System.Windows.Forms.Label Discaunt;
        private System.Windows.Forms.Label DiscountAmount;
        private System.Windows.Forms.Label cash;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label phoneNumber;
        private System.Windows.Forms.Label name;
        private System.Windows.Forms.Label saleId;
        private System.Windows.Forms.Button print;
    }
}