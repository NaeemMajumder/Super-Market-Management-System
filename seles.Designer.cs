namespace SuperMarket
{
    partial class seles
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(seles));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.showSalesID = new System.Windows.Forms.TextBox();
            this.casherId = new System.Windows.Forms.TextBox();
            this.actualAmount = new System.Windows.Forms.TextBox();
            this.discountPrice = new System.Windows.Forms.TextBox();
            this.taxAmount = new System.Windows.Forms.TextBox();
            this.totalPrice = new System.Windows.Forms.TextBox();
            this.checkout = new System.Windows.Forms.Button();
            this.customerName = new System.Windows.Forms.TextBox();
            this.phoneNumber = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // showSalesID
            // 
            this.showSalesID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.showSalesID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.showSalesID.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showSalesID.Location = new System.Drawing.Point(799, 148);
            this.showSalesID.Name = "showSalesID";
            this.showSalesID.ReadOnly = true;
            this.showSalesID.Size = new System.Drawing.Size(61, 38);
            this.showSalesID.TabIndex = 11;
            this.showSalesID.Text = "\r\n";
            // 
            // casherId
            // 
            this.casherId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.casherId.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.casherId.Location = new System.Drawing.Point(587, 215);
            this.casherId.Name = "casherId";
            this.casherId.Size = new System.Drawing.Size(314, 38);
            this.casherId.TabIndex = 15;
            this.casherId.Text = "\r\n";
            this.casherId.TextChanged += new System.EventHandler(this.casherId_TextChanged);
            // 
            // actualAmount
            // 
            this.actualAmount.BackColor = System.Drawing.Color.White;
            this.actualAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.actualAmount.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.actualAmount.Location = new System.Drawing.Point(587, 295);
            this.actualAmount.Name = "actualAmount";
            this.actualAmount.ReadOnly = true;
            this.actualAmount.Size = new System.Drawing.Size(142, 38);
            this.actualAmount.TabIndex = 16;
            this.actualAmount.Text = "\r\n";
            this.actualAmount.TextChanged += new System.EventHandler(this.actualAmount_TextChanged);
            // 
            // discountPrice
            // 
            this.discountPrice.BackColor = System.Drawing.Color.White;
            this.discountPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.discountPrice.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.discountPrice.Location = new System.Drawing.Point(587, 371);
            this.discountPrice.Name = "discountPrice";
            this.discountPrice.ReadOnly = true;
            this.discountPrice.Size = new System.Drawing.Size(142, 38);
            this.discountPrice.TabIndex = 17;
            this.discountPrice.Text = "\r\n";
            this.discountPrice.TextChanged += new System.EventHandler(this.discountPrice_TextChanged);
            // 
            // taxAmount
            // 
            this.taxAmount.BackColor = System.Drawing.Color.White;
            this.taxAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.taxAmount.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taxAmount.Location = new System.Drawing.Point(749, 296);
            this.taxAmount.Name = "taxAmount";
            this.taxAmount.ReadOnly = true;
            this.taxAmount.Size = new System.Drawing.Size(152, 38);
            this.taxAmount.TabIndex = 18;
            this.taxAmount.Text = "\r\n";
            this.taxAmount.TextChanged += new System.EventHandler(this.taxAmount_TextChanged);
            // 
            // totalPrice
            // 
            this.totalPrice.BackColor = System.Drawing.Color.White;
            this.totalPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalPrice.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalPrice.Location = new System.Drawing.Point(749, 371);
            this.totalPrice.Name = "totalPrice";
            this.totalPrice.ReadOnly = true;
            this.totalPrice.Size = new System.Drawing.Size(152, 38);
            this.totalPrice.TabIndex = 19;
            this.totalPrice.Text = "\r\n";
            this.totalPrice.TextChanged += new System.EventHandler(this.totalPrice_TextChanged);
            // 
            // checkout
            // 
            this.checkout.BackColor = System.Drawing.SystemColors.Highlight;
            this.checkout.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkout.ForeColor = System.Drawing.Color.White;
            this.checkout.Location = new System.Drawing.Point(745, 415);
            this.checkout.Name = "checkout";
            this.checkout.Size = new System.Drawing.Size(166, 44);
            this.checkout.TabIndex = 21;
            this.checkout.Text = "Checkout";
            this.checkout.UseVisualStyleBackColor = false;
            this.checkout.Click += new System.EventHandler(this.checkout_Click);
            // 
            // customerName
            // 
            this.customerName.BackColor = System.Drawing.Color.White;
            this.customerName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.customerName.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.customerName.Location = new System.Drawing.Point(112, 413);
            this.customerName.Name = "customerName";
            this.customerName.Size = new System.Drawing.Size(162, 38);
            this.customerName.TabIndex = 22;
            this.customerName.Text = "\r\n";
            this.customerName.TextChanged += new System.EventHandler(this.customerName_TextChanged);
            // 
            // phoneNumber
            // 
            this.phoneNumber.BackColor = System.Drawing.Color.White;
            this.phoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.phoneNumber.Font = new System.Drawing.Font("MV Boli", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.phoneNumber.Location = new System.Drawing.Point(293, 413);
            this.phoneNumber.Name = "phoneNumber";
            this.phoneNumber.Size = new System.Drawing.Size(181, 38);
            this.phoneNumber.TabIndex = 23;
            this.phoneNumber.Text = "\r\n";
            this.phoneNumber.TextChanged += new System.EventHandler(this.phoneNumber_TextChanged);
            // 
            // seles
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 598);
            this.Controls.Add(this.phoneNumber);
            this.Controls.Add(this.customerName);
            this.Controls.Add(this.checkout);
            this.Controls.Add(this.totalPrice);
            this.Controls.Add(this.taxAmount);
            this.Controls.Add(this.discountPrice);
            this.Controls.Add(this.actualAmount);
            this.Controls.Add(this.casherId);
            this.Controls.Add(this.showSalesID);
            this.Controls.Add(this.pictureBox1);
            this.Name = "seles";
            this.Text = "seles";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox showSalesID;
        private System.Windows.Forms.TextBox casherId;
        private System.Windows.Forms.TextBox actualAmount;
        private System.Windows.Forms.TextBox discountPrice;
        private System.Windows.Forms.TextBox taxAmount;
        private System.Windows.Forms.TextBox totalPrice;
        private System.Windows.Forms.Button checkout;
        private System.Windows.Forms.TextBox customerName;
        private System.Windows.Forms.TextBox phoneNumber;
    }
}