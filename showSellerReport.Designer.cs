namespace SuperMarket
{
    partial class showSellerReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(showSellerReport));
            this.todaySell = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.todaySellTaka = new System.Windows.Forms.Label();
            this.monthlySell = new System.Windows.Forms.Label();
            this.dailySale = new System.Windows.Forms.DataGridView();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dailySale)).BeginInit();
            this.SuspendLayout();
            // 
            // todaySell
            // 
            this.todaySell.AutoSize = true;
            this.todaySell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.todaySell.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.todaySell.Location = new System.Drawing.Point(336, 248);
            this.todaySell.Name = "todaySell";
            this.todaySell.Size = new System.Drawing.Size(55, 39);
            this.todaySell.TabIndex = 1;
            this.todaySell.Text = "10";
            this.todaySell.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.todaySell.Click += new System.EventHandler(this.todaySell_Click);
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(480, 248);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 39);
            this.label1.TabIndex = 2;
            this.label1.Text = "৳";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // todaySellTaka
            // 
            this.todaySellTaka.AutoSize = true;
            this.todaySellTaka.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.todaySellTaka.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.todaySellTaka.Location = new System.Drawing.Point(504, 248);
            this.todaySellTaka.Name = "todaySellTaka";
            this.todaySellTaka.Size = new System.Drawing.Size(93, 39);
            this.todaySellTaka.TabIndex = 3;
            this.todaySellTaka.Text = "4353";
            this.todaySellTaka.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.todaySellTaka.Click += new System.EventHandler(this.todaySellTaka_Click);
            // 
            // monthlySell
            // 
            this.monthlySell.AutoSize = true;
            this.monthlySell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.monthlySell.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthlySell.Location = new System.Drawing.Point(706, 248);
            this.monthlySell.Name = "monthlySell";
            this.monthlySell.Size = new System.Drawing.Size(93, 39);
            this.monthlySell.TabIndex = 4;
            this.monthlySell.Text = "4353";
            this.monthlySell.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.monthlySell.Click += new System.EventHandler(this.monthlySell_Click);
            // 
            // dailySale
            // 
            this.dailySale.BackgroundColor = System.Drawing.Color.White;
            this.dailySale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dailySale.Location = new System.Drawing.Point(283, 378);
            this.dailySale.Name = "dailySale";
            this.dailySale.RowHeadersWidth = 51;
            this.dailySale.RowTemplate.Height = 24;
            this.dailySale.Size = new System.Drawing.Size(344, 130);
            this.dailySale.TabIndex = 5;
            this.dailySale.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dailySale_CellContentClick);
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.Red;
            this.Back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Back.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.Color.White;
            this.Back.Location = new System.Drawing.Point(148, 484);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(77, 40);
            this.Back.TabIndex = 14;
            this.Back.Text = "back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // showSellerReport
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 599);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.dailySale);
            this.Controls.Add(this.monthlySell);
            this.Controls.Add(this.todaySellTaka);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.todaySell);
            this.Controls.Add(this.pictureBox1);
            this.Name = "showSellerReport";
            this.Text = "showSellerReport";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dailySale)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label todaySell;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label todaySellTaka;
        private System.Windows.Forms.Label monthlySell;
        private System.Windows.Forms.DataGridView dailySale;
        private System.Windows.Forms.Button Back;
    }
}