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
    public partial class ProductsForm : Form
    {
        private List<Product> allProducts = new List<Product>();

        public ProductsForm()
        {
            InitializeComponent();

            picLogo.Image = AppImages.LoadResource("logo.png");
            lblUser.Text = AppSession.FullName;
            lblRole.Text = AppSession.RoleTitle();

            ConfigureAccessRights();
            FillComboBoxes();
            RefreshList();
        }

                public void RefreshList()
        {
            try
            {
                allProducts = ProductRepository.GetAll();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить список товаров из базы данных.\nПроверьте подключение и откройте окно заново.\n\nПодробности: " + exception.Message,
                    "Ошибка загрузки данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                allProducts = new List<Product>();
            }

            ApplyFilters();
        }

        private void ConfigureAccessRights()
        {
            bool canFilter = AppSession.CanUseFilters;

            lblSearch.Visible = canFilter;
            txtSearch.Visible = canFilter;
            lblSort.Visible = canFilter;
            cmbSort.Visible = canFilter;
            lblFilter.Visible = canFilter;
            cmbFilter.Visible = canFilter;

            btnAddProduct.Visible = AppSession.CanEditData;
            btnOrders.Visible = AppSession.CanViewOrders;

            if (!canFilter)
            {
                                flpProducts.Location = new Point(12, 100);
                flpProducts.Size = new Size(996, 588);
                lblEmpty.Location = new Point(12, 140);
            }
        }

        private void FillComboBoxes()
        {
            cmbSort.Items.Clear();
            cmbSort.Items.Add("Без сортировки");
            cmbSort.Items.Add("Количество на складе ↑");
            cmbSort.Items.Add("Количество на складе ↓");
            cmbSort.Items.Add("Цена ↑");
            cmbSort.Items.Add("Цена ↓");
            cmbSort.Items.Add("Скидка ↑");
            cmbSort.Items.Add("Скидка ↓");
            cmbSort.SelectedIndex = 0;

            cmbFilter.Items.Clear();
            cmbFilter.Items.Add("Все диапазоны");
            cmbFilter.Items.Add("0 – 11,99%");
            cmbFilter.Items.Add("12 – 18,99%");
            cmbFilter.Items.Add("19% и более");
            cmbFilter.SelectedIndex = 0;
        }

                private void ApplyFilters()
        {
            IEnumerable<Product> result = allProducts;

            string[] words = txtSearch.Text.Trim().ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length > 0)
            {
                                result = result.Where(product => words.All(word => GetSearchText(product).Contains(word)));
            }

                        switch (cmbFilter.SelectedIndex)
            {
                case 1:
                    result = result.Where(product => product.Discount < 12);
                    break;
                case 2:
                    result = result.Where(product => product.Discount >= 12 && product.Discount < 19);
                    break;
                case 3:
                    result = result.Where(product => product.Discount >= 19);
                    break;
            }

            switch (cmbSort.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(product => product.StockQuantity);
                    break;
                case 2:
                    result = result.OrderByDescending(product => product.StockQuantity);
                    break;
                case 3:
                    result = result.OrderBy(product => product.Price);
                    break;
                case 4:
                    result = result.OrderByDescending(product => product.Price);
                    break;
                case 5:
                    result = result.OrderBy(product => product.Discount);
                    break;
                case 6:
                    result = result.OrderByDescending(product => product.Discount);
                    break;
            }

            ShowProducts(result.ToList());
        }

        private static string GetSearchText(Product product)
        {
            return (product.Article + " "
                + product.ProductName + " "
                + product.Category + " "
                + product.Description + " "
                + product.Manufacturer + " "
                + product.Supplier + " "
                + product.Unit).ToLower();
        }

        private void ShowProducts(List<Product> products)
        {
            flpProducts.SuspendLayout();
            ClearCards();

            foreach (Product product in products)
            {
                ProductCard card = new ProductCard(product);
                card.ProductSelected += Card_ProductSelected;
                flpProducts.Controls.Add(card);
            }

            flpProducts.ResumeLayout();

            lblCount.Text = "Найдено товаров: " + products.Count + " из " + allProducts.Count;
            lblEmpty.Visible = products.Count == 0;

            if (lblEmpty.Visible)
            {
                lblEmpty.BringToFront();
            }
        }

        private void ClearCards()
        {
                        while (flpProducts.Controls.Count > 0)
            {
                Control card = flpProducts.Controls[0];
                flpProducts.Controls.RemoveAt(0);
                card.Dispose();
            }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void Card_ProductSelected(object sender, EventArgs e)
        {
            ProductCard card = (ProductCard)sender;
            OpenProductEditor(card.CurrentProduct);
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            OpenProductEditor(null);
        }

                private void OpenProductEditor(Product product)
        {
            if (!AppSession.CanEditData)
            {
                MessageBox.Show(
                    "Добавлять и редактировать товары может только администратор.",
                    "Недостаточно прав",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (ProductEditForm.IsOpen)
            {
                MessageBox.Show(
                    "Окно редактирования товара уже открыто.\nЗакройте его, чтобы работать с другим товаром.",
                    "Окно уже открыто",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string article = product == null ? null : product.Article;

            using (ProductEditForm editor = new ProductEditForm(article))
            {
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshList();
                }
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (!AppSession.CanViewOrders)
            {
                MessageBox.Show(
                    "Просмотр заказов доступен только менеджеру и администратору.",
                    "Недостаточно прав",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (OrdersForm ordersForm = new OrdersForm())
            {
                ordersForm.ShowDialog(this);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
                        Close();
        }
    }
}
