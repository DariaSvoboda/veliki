using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class ProductCard : UserControl
    {
                public event EventHandler ProductSelected;

        public Product CurrentProduct { get; private set; }

        public ProductCard(Product product)
        {
            InitializeComponent();
            CurrentProduct = product;
            FillCard();
            ConnectClicks(this);
        }

        private void FillCard()
        {
            picPhoto.Image = AppImages.LoadProductPhoto(CurrentProduct.Photo);

            lblName.Text = CurrentProduct.ProductName;
            lblCategory.Text = "Категория товара: " + CurrentProduct.Category;
            lblDescription.Text = "Описание товара: " + CurrentProduct.Description;
            lblManufacturer.Text = "Производитель: " + CurrentProduct.Manufacturer;
            lblSupplier.Text = "Поставщик: " + CurrentProduct.Supplier;
            lblUnit.Text = "Единица измерения: " + CurrentProduct.Unit;
            lblStock.Text = "Количество на складе: " + CurrentProduct.StockQuantity;

            if (CurrentProduct.IsOutOfStock)
            {
                lblStock.Text = "Количество на складе: 0 (нет в наличии)";
            }

            lblDiscount.Text = CurrentProduct.Discount + "%";
            lblFinalPrice.Text = CurrentProduct.FinalPrice.ToString("N2") + " ₽";

                        lblOldPrice.Visible = CurrentProduct.HasDiscount;
            lblOldPrice.Text = CurrentProduct.Price.ToString("N2") + " ₽";

            ApplyRowColor();
        }

        private void ApplyRowColor()
        {
            Color background = Color.White;
            Color textColor = Color.Black;

                        if (CurrentProduct.IsOutOfStock)
            {
                background = Color.Gray;
                textColor = Color.White;
            }
            else if (CurrentProduct.IsBigDiscount)
            {
                background = Color.FromArgb(72, 61, 139);
                textColor = Color.White;
            }

            BackColor = background;

            lblName.ForeColor = background == Color.White ? Color.FromArgb(75, 0, 130) : textColor;
            lblCategory.ForeColor = textColor;
            lblDescription.ForeColor = textColor;
            lblManufacturer.ForeColor = textColor;
            lblSupplier.ForeColor = textColor;
            lblUnit.ForeColor = textColor;
            lblStock.ForeColor = textColor;

                    }

                private void ConnectClicks(Control parent)
        {
            if (!AppSession.CanEditData)
            {
                return;
            }

            parent.Cursor = Cursors.Hand;
            parent.Click += Card_Click;

            foreach (Control child in parent.Controls)
            {
                ConnectClicks(child);
            }
        }

        private void Card_Click(object sender, EventArgs e)
        {
            if (ProductSelected != null)
            {
                ProductSelected(this, EventArgs.Empty);
            }
        }
    }
}