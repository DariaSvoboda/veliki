namespace BikeStore
{
    partial class ProductCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }

               
                if (picPhoto != null && picPhoto.Image != null)
                {
                    picPhoto.Image.Dispose();
                    picPhoto.Image = null;
                }
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором

        private void InitializeComponent()
        {
            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.pnlPrice = new System.Windows.Forms.Panel();
            this.lblDiscountCaption = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblOldPrice = new System.Windows.Forms.Label();
            this.lblFinalPrice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).BeginInit();
            this.pnlPrice.SuspendLayout();
            this.SuspendLayout();
            // 
            // picPhoto
            // 
            this.picPhoto.Location = new System.Drawing.Point(10, 12);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(160, 148);
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.AutoEllipsis = true;
            this.lblName.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.lblName.Location = new System.Drawing.Point(180, 10);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(600, 26);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Наименование товара";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoEllipsis = true;
            this.lblCategory.Location = new System.Drawing.Point(180, 38);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(600, 20);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Категория товара:";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoEllipsis = true;
            this.lblDescription.Location = new System.Drawing.Point(180, 60);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(600, 42);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Описание товара:";
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.AutoEllipsis = true;
            this.lblManufacturer.Location = new System.Drawing.Point(180, 104);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(600, 20);
            this.lblManufacturer.TabIndex = 3;
            this.lblManufacturer.Text = "Производитель:";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoEllipsis = true;
            this.lblSupplier.Location = new System.Drawing.Point(180, 124);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(600, 20);
            this.lblSupplier.TabIndex = 4;
            this.lblSupplier.Text = "Поставщик:";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoEllipsis = true;
            this.lblUnit.Location = new System.Drawing.Point(180, 144);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(290, 20);
            this.lblUnit.TabIndex = 5;
            this.lblUnit.Text = "Единица измерения:";
            // 
            // lblStock
            // 
            this.lblStock.AutoEllipsis = true;
            this.lblStock.Location = new System.Drawing.Point(480, 144);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(300, 20);
            this.lblStock.TabIndex = 6;
            this.lblStock.Text = "Количество на складе:";
            // 
            // pnlPrice
            // 
            this.pnlPrice.BackColor = System.Drawing.Color.White;
            this.pnlPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPrice.Controls.Add(this.lblDiscountCaption);
            this.pnlPrice.Controls.Add(this.lblDiscount);
            this.pnlPrice.Controls.Add(this.lblOldPrice);
            this.pnlPrice.Controls.Add(this.lblFinalPrice);
            this.pnlPrice.Location = new System.Drawing.Point(790, 12);
            this.pnlPrice.Name = "pnlPrice";
            this.pnlPrice.Size = new System.Drawing.Size(170, 148);
            this.pnlPrice.TabIndex = 7;
            // 
            // lblDiscountCaption
            // 
            this.lblDiscountCaption.Font = new System.Drawing.Font("Arial", 9F);
            this.lblDiscountCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblDiscountCaption.Location = new System.Drawing.Point(5, 8);
            this.lblDiscountCaption.Name = "lblDiscountCaption";
            this.lblDiscountCaption.Size = new System.Drawing.Size(158, 18);
            this.lblDiscountCaption.TabIndex = 0;
            this.lblDiscountCaption.Text = "Действующая скидка";
            this.lblDiscountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDiscount
            // 
            this.lblDiscount.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.lblDiscount.Location = new System.Drawing.Point(5, 28);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(158, 34);
            this.lblDiscount.TabIndex = 1;
            this.lblDiscount.Text = "0%";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOldPrice
            // 
            this.lblOldPrice.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Strikeout);
            this.lblOldPrice.ForeColor = System.Drawing.Color.Red;
            this.lblOldPrice.Location = new System.Drawing.Point(5, 72);
            this.lblOldPrice.Name = "lblOldPrice";
            this.lblOldPrice.Size = new System.Drawing.Size(158, 24);
            this.lblOldPrice.TabIndex = 2;
            this.lblOldPrice.Text = "0,00 ₽";
            this.lblOldPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFinalPrice
            // 
            this.lblFinalPrice.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblFinalPrice.ForeColor = System.Drawing.Color.Black;
            this.lblFinalPrice.Location = new System.Drawing.Point(5, 100);
            this.lblFinalPrice.Name = "lblFinalPrice";
            this.lblFinalPrice.Size = new System.Drawing.Size(158, 34);
            this.lblFinalPrice.TabIndex = 3;
            this.lblFinalPrice.Text = "0,00 ₽";
            this.lblFinalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductCard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlPrice);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.lblManufacturer);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.picPhoto);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(975, 175);
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).EndInit();
            this.pnlPrice.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblManufacturer;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Panel pnlPrice;
        private System.Windows.Forms.Label lblDiscountCaption;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblOldPrice;
        private System.Windows.Forms.Label lblFinalPrice;
    }
}