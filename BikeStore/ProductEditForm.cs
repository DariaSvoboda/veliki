using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class ProductEditForm : Form
    {
        private const int MaxPhotoWidth = 300;
        private const int MaxPhotoHeight = 200;

                public static bool IsOpen { get; private set; }

        private readonly string articleForEdit;           private string photoFileName;                     private string newPhotoExtension;
        private Image selectedPhoto;
        private bool photoChanged;
        private bool dataChanged;
        private bool isLoading;

        public ProductEditForm(string article)
        {
            InitializeComponent();
            articleForEdit = article;
            IsOpen = true;

            if (articleForEdit == null)
            {
                Text = "Добавление товара — ВелосипедДрайв";
                lblTitle.Text = "Добавление товара";
            }
            else
            {
                Text = "Редактирование товара — ВелосипедДрайв";
                lblTitle.Text = "Редактирование товара";
            }
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            isLoading = true;
            lblUser.Text = AppSession.FullName;

            try
            {
                BindLookup(cmbCategory, ProductRepository.GetCategories(), "CategoryName", "CategoryID");
                BindLookup(cmbManufacturer, ProductRepository.GetManufacturers(), "ManufacturerName", "ManufacturerID");
                BindLookup(cmbSupplier, ProductRepository.GetSuppliers(), "SupplierName", "SupplierID");

                if (articleForEdit == null)
                {
                    PrepareAddMode();
                }
                else
                {
                    PrepareEditMode();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные для формы товара.\nПроверьте подключение к базе данных и откройте окно заново.\n\nПодробности: " + exception.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
            finally
            {
                isLoading = false;
                UpdateFinalPriceHint();
            }
        }

        private void PrepareAddMode()
        {
                        lblArticle.Visible = false;
            txtArticle.Visible = false;
            btnDelete.Visible = false;

            txtUnit.Text = "шт.";
            txtStock.Text = "0";
            txtDiscount.Text = "0";
            SetPhotoPreview(AppImages.LoadResource("picture.png"));
        }

        private void PrepareEditMode()
        {
            Product product = ProductRepository.GetByArticle(articleForEdit);

            if (product == null)
            {
                MessageBox.Show(
                    "Товар не найден в базе данных — возможно, его удалил другой пользователь.\nОбновите список товаров и выберите товар заново.",
                    "Товар не найден",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            txtArticle.Text = product.Article;
            txtName.Text = product.ProductName;
            txtDescription.Text = product.Description;
            txtPrice.Text = product.Price.ToString("F2");
            txtUnit.Text = product.Unit;
            txtStock.Text = product.StockQuantity.ToString();
            txtDiscount.Text = product.Discount.ToString();

            SelectByName(cmbCategory, product.Category);
            SelectByName(cmbManufacturer, product.Manufacturer);
            SelectByName(cmbSupplier, product.Supplier);

            photoFileName = product.Photo;
            selectedPhoto = null;
            SetPhotoPreview(AppImages.LoadProductPhoto(product.Photo));
        }

        private static void BindLookup(ComboBox combo, DataTable table, string displayMember, string valueMember)
        {
            combo.DataSource = table;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
            combo.SelectedIndex = -1;
        }

        private static void SelectByName(ComboBox combo, string value)
        {
            int index = combo.FindStringExact(value);
            if (index >= 0)
            {
                combo.SelectedIndex = index;
            }
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            dataChanged = true;
            UpdateFinalPriceHint();
        }

        private void UpdateFinalPriceHint()
        {
            decimal price;
            int discount;

            if (!TryParsePrice(txtPrice.Text, out price)
                || !int.TryParse(txtDiscount.Text.Trim(), out discount)
                || price < 0
                || discount < 0
                || discount > 100)
            {
                lblFinalPrice.Text = "Итоговая цена: —";
                return;
            }

            decimal finalPrice = Math.Round(price * (100 - discount) / 100m, 2);
            lblFinalPrice.Text = "Итоговая цена: " + finalPrice.ToString("N2") + " ₽";
        }

                private static bool TryParsePrice(string text, out decimal price)
        {
            string normalized = text.Trim().Replace(" ", string.Empty).Replace('.', ',');
            return decimal.TryParse(normalized, NumberStyles.Number, new CultureInfo("ru-RU"), out price);
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выбор фотографии товара";
                dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    bool resized;
                    Image photo = LimitPhotoSize(LoadImageCopy(dialog.FileName), out resized);

                    selectedPhoto = photo;
                    newPhotoExtension = Path.GetExtension(dialog.FileName).ToLower();
                    photoChanged = true;
                    dataChanged = true;
                    SetPhotoPreview(photo);

                    if (resized)
                    {
                        MessageBox.Show(
                            "Выбранное изображение больше 300×200 пикселей, поэтому оно было пропорционально уменьшено до 300×200.",
                            "Фото уменьшено",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(
                        "Не удалось открыть файл изображения.\nВыберите другой файл в формате JPG, PNG или BMP.\n\nПодробности: " + exception.Message,
                        "Ошибка чтения фото",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearPhoto_Click(object sender, EventArgs e)
        {
            selectedPhoto = null;
            newPhotoExtension = null;
            photoChanged = true;
            dataChanged = true;
            SetPhotoPreview(AppImages.LoadResource("picture.png"));
        }

        private void SetPhotoPreview(Image photo)
        {
            Image previous = picPhoto.Image;
            picPhoto.Image = photo;

            if (previous != null && previous != photo)
            {
                previous.Dispose();
            }
        }

        private static Image LoadImageCopy(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (Image original = Image.FromStream(stream))
            {
                return new Bitmap(original);
            }
        }

        private static Image LimitPhotoSize(Image source, out bool resized)
        {
            if (source.Width <= MaxPhotoWidth && source.Height <= MaxPhotoHeight)
            {
                resized = false;
                return source;
            }

            double scale = Math.Min((double)MaxPhotoWidth / source.Width, (double)MaxPhotoHeight / source.Height);
            int width = Math.Max(1, (int)Math.Round(source.Width * scale));
            int height = Math.Max(1, (int)Math.Round(source.Height * scale));

            Bitmap result = new Bitmap(width, height);
            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(source, 0, 0, width, height);
            }

            source.Dispose();
            resized = true;
            return result;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!AppSession.CanEditData)
            {
                MessageBox.Show(
                    "Добавлять и изменять товары может только администратор.\nВойдите в систему под учётной записью администратора.",
                    "Недостаточно прав",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string productName = txtName.Text.Trim();
            string unit = txtUnit.Text.Trim();
            string description = txtDescription.Text.Trim();
            decimal price;
            int stock;
            int discount;

                        StringBuilder errors = new StringBuilder();

            if (productName.Length == 0)
            {
                errors.AppendLine("• Заполните наименование товара.");
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                errors.AppendLine("• Выберите категорию товара из списка.");
            }

            if (cmbManufacturer.SelectedIndex < 0)
            {
                errors.AppendLine("• Выберите производителя из списка.");
            }

            if (cmbSupplier.SelectedIndex < 0)
            {
                errors.AppendLine("• Выберите поставщика из списка.");
            }

            if (unit.Length == 0)
            {
                errors.AppendLine("• Заполните единицу измерения (например: шт.).");
            }

            if (description.Length == 0)
            {
                errors.AppendLine("• Заполните описание товара.");
            }

            if (!TryParsePrice(txtPrice.Text, out price))
            {
                errors.AppendLine("• Цена должна быть числом, например 15212,55.");
            }
            else if (price < 0)
            {
                errors.AppendLine("• Цена не может быть отрицательной.");
            }
            else if (price > 99999999.99m)
            {
                errors.AppendLine("• Цена не может быть больше 99 999 999,99 ₽.");
            }
            else if (Math.Round(price, 2) != price)
            {
                errors.AppendLine("• В цене допускается не более двух знаков после запятой.");
            }

            if (!int.TryParse(txtStock.Text.Trim(), out stock))
            {
                errors.AppendLine("• Количество на складе должно быть целым числом.");
            }
            else if (stock < 0)
            {
                errors.AppendLine("• Количество на складе не может быть отрицательным.");
            }
            else if (stock > 32767)
            {
                errors.AppendLine("• Количество на складе не может быть больше 32767.");
            }

            if (!int.TryParse(txtDiscount.Text.Trim(), out discount))
            {
                errors.AppendLine("• Скидка должна быть целым числом.");
            }
            else if (discount < 0 || discount > 100)
            {
                errors.AppendLine("• Скидка должна быть в диапазоне от 0 до 100%.");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(
                    "Товар не сохранён. Исправьте следующие ошибки:\n\n" + errors.ToString() + "\nПосле исправления нажмите «Сохранить» снова.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string createdPhotoFile = null;

            try
            {
                string article = articleForEdit ?? ProductRepository.GenerateArticle();
                string photoToStore = SavePhotoFile(article, ref createdPhotoFile);

                Product product = new Product
                {
                    Article = article,
                    ProductName = productName,
                    Unit = unit,
                    Price = Math.Round(price, 2),
                    StockQuantity = stock,
                    Discount = discount,
                    Description = description,
                    Photo = photoToStore
                };

                int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                int manufacturerId = Convert.ToInt32(cmbManufacturer.SelectedValue);
                int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);

                if (articleForEdit == null)
                {
                    ProductRepository.Insert(product, categoryId, manufacturerId, supplierId);
                }
                else
                {
                    ProductRepository.Update(product, categoryId, manufacturerId, supplierId);
                }

                                if (photoChanged)
                {
                    DeleteOldPhotoFile();
                }

                MessageBox.Show(
                    articleForEdit == null
                        ? "Товар «" + productName + "» добавлен.\nПрисвоенный артикул: " + article + "."
                        : "Изменения товара «" + productName + "» сохранены.",
                    "Сохранение выполнено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                                if (createdPhotoFile != null)
                {
                    TryDeleteFile(Path.Combine(AppImages.ImagesFolder, createdPhotoFile));
                }

                MessageBox.Show(
                    "Не удалось сохранить товар в базе данных.\nПроверьте введённые данные и повторите попытку.\n\nПодробности: " + exception.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string SavePhotoFile(string article, ref string createdPhotoFile)
        {
            if (!photoChanged)
            {
                return photoFileName;
            }

            if (selectedPhoto == null)
            {
                return null;
            }

            string extension = newPhotoExtension;
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".bmp")
            {
                extension = ".jpg";
            }

            string fileName = article + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + extension;
            string targetPath = Path.Combine(AppImages.ImagesFolder, fileName);

            Directory.CreateDirectory(AppImages.ImagesFolder);
            selectedPhoto.Save(targetPath, GetImageFormat(extension));
            createdPhotoFile = fileName;

            return fileName;
        }

        private static ImageFormat GetImageFormat(string extension)
        {
            if (extension == ".png")
            {
                return ImageFormat.Png;
            }

            if (extension == ".bmp")
            {
                return ImageFormat.Bmp;
            }

            return ImageFormat.Jpeg;
        }

        private void DeleteOldPhotoFile()
        {
            if (string.IsNullOrWhiteSpace(photoFileName))
            {
                return;
            }

            string path = Path.Combine(AppImages.ImagesFolder, photoFileName);

            if (!File.Exists(path))
            {
                return;
            }

            if (!TryDeleteFile(path))
            {
                MessageBox.Show(
                    "Данные товара сохранены, но старый файл фото удалить не удалось: " + photoFileName + "\nУдалите его вручную из папки Images рядом с приложением.",
                    "Файл фото не удалён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static bool TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (articleForEdit == null)
            {
                return;
            }

            try
            {
                if (ProductRepository.IsUsedInOrders(articleForEdit))
                {
                    MessageBox.Show(
                        "Товар «" + txtName.Text + "» входит в состав заказа, поэтому удалить его нельзя.\nСначала измените или удалите заказ с этим товаром, затем повторите удаление.",
                        "Удаление запрещено",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Товар «" + txtName.Text + "» (артикул " + articleForEdit + ") будет удалён безвозвратно.\nПродолжить удаление?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (answer != DialogResult.Yes)
                {
                    return;
                }

                ProductRepository.Delete(articleForEdit);

                MessageBox.Show(
                    "Товар удалён из базы данных.",
                    "Удаление выполнено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось удалить товар из базы данных.\nПовторите попытку, при повторении ошибки обратитесь к администратору.\n\nПодробности: " + exception.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ProductEditForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK || !dataChanged)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Изменения товара не сохранены и будут потеряны.\nВернуться к списку товаров без сохранения?",
                "Несохранённые изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void ProductEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
    }
}