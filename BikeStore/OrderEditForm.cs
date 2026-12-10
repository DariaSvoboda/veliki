using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class OrderEditForm : Form
    {
                public static bool IsOpen { get; private set; }

        private readonly int orderIdForEdit;           private bool dataChanged;
        private bool isLoading;

        public OrderEditForm(int orderId)
        {
            InitializeComponent();
            orderIdForEdit = orderId;
            IsOpen = true;

            if (orderIdForEdit == 0)
            {
                Text = "Добавление заказа — ВелосипедДрайв";
                lblTitle.Text = "Добавление заказа";
            }
            else
            {
                Text = "Редактирование заказа — ВелосипедДрайв";
                lblTitle.Text = "Редактирование заказа №" + orderIdForEdit;
            }
        }

        private void OrderEditForm_Load(object sender, EventArgs e)
        {
            isLoading = true;
            lblUser.Text = AppSession.FullName;

            try
            {
                colArticle.DataSource = OrderRepository.GetArticles();
                colArticle.DisplayMember = "DisplayText";
                colArticle.ValueMember = "Article";

                BindLookup(cmbStatus, OrderRepository.GetStatuses(), "StatusName", "StatusID");
                BindLookup(cmbPickupPoint, OrderRepository.GetPickupPoints(), "Address", "PickupPointID");
                BindLookup(cmbClient, OrderRepository.GetUsers(), "FullName", "UserID");

                if (orderIdForEdit == 0)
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
                    "Не удалось загрузить данные для формы заказа.\nПроверьте подключение к базе данных и откройте окно заново.\n\nПодробности: " + exception.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
            finally
            {
                isLoading = false;
            }
        }

        private void PrepareAddMode()
        {
                        lblOrderId.Visible = false;
            txtOrderId.Visible = false;
            btnDelete.Visible = false;

            txtPickupCode.Text = OrderRepository.GetNextPickupCode().ToString();
            dtpOrderDate.Value = DateTime.Today;
            dtpDeliveryDate.Value = DateTime.Today.AddDays(7);
            cmbClient.SelectedValue = AppSession.UserId;

            dgvItems.Rows.Add(null, 1);
        }

        private void PrepareEditMode()
        {
            Order order = OrderRepository.GetById(orderIdForEdit);

            if (order == null)
            {
                MessageBox.Show(
                    "Заказ не найден в базе данных — возможно, его удалил другой пользователь.\nОбновите список заказов и выберите заказ заново.",
                    "Заказ не найден",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            txtOrderId.Text = order.OrderId.ToString();
            txtPickupCode.Text = order.PickupCode.ToString();
            dtpOrderDate.Value = order.OrderDate;
            dtpDeliveryDate.Value = order.DeliveryDate;
            cmbStatus.SelectedValue = order.StatusId;
            cmbPickupPoint.SelectedValue = order.PickupPointId;
            cmbClient.SelectedValue = order.UserId;

            foreach (OrderItem item in order.Items)
            {
                dgvItems.Rows.Add(item.Article, item.Quantity);
            }
        }

        private static void BindLookup(ComboBox combo, DataTable table, string displayMember, string valueMember)
        {
            combo.DataSource = table;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
            combo.SelectedIndex = -1;
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            if (isLoading)
            {
                return;
            }

            dataChanged = true;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            int rowIndex = dgvItems.Rows.Add(null, 1);
            dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells["colArticle"];
            dataChanged = true;
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выделите строку состава заказа, которую нужно удалить, и нажмите «Удалить строку» снова.",
                    "Строка не выбрана",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            dgvItems.Rows.Remove(dgvItems.CurrentRow);
            dataChanged = true;
        }

        private void dgvItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
                        if (dgvItems.IsCurrentCellDirty)
            {
                dgvItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!isLoading)
            {
                dataChanged = true;
            }
        }

        private void dgvItems_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
                        e.ThrowException = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!AppSession.CanEditData)
            {
                MessageBox.Show(
                    "Добавлять, изменять и удалять заказы может только администратор.\nВойдите в систему под учётной записью администратора.",
                    "Недостаточно прав",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            dgvItems.EndEdit();

            StringBuilder errors = new StringBuilder();

            if (cmbStatus.SelectedIndex < 0)
            {
                errors.AppendLine("• Выберите статус заказа из списка.");
            }

            if (cmbPickupPoint.SelectedIndex < 0)
            {
                errors.AppendLine("• Выберите адрес пункта выдачи из списка.");
            }

            if (cmbClient.SelectedIndex < 0)
            {
                errors.AppendLine("• Выберите получателя заказа из списка.");
            }

            DateTime orderDate = dtpOrderDate.Value.Date;
            DateTime deliveryDate = dtpDeliveryDate.Value.Date;

            if (deliveryDate < orderDate)
            {
                errors.AppendLine("• Дата выдачи не может быть раньше даты заказа. Исправьте одну из дат.");
            }

            if (dgvItems.Rows.Count == 0)
            {
                errors.AppendLine("• Добавьте в заказ хотя бы один товар кнопкой «Добавить строку».");
            }

            List<OrderItem> items = new List<OrderItem>();
            HashSet<string> usedArticles = new HashSet<string>();

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                int rowNumber = row.Index + 1;
                object articleValue = row.Cells["colArticle"].Value;
                string article = articleValue == null ? null : articleValue.ToString();

                if (string.IsNullOrWhiteSpace(article))
                {
                    errors.AppendLine("• Строка " + rowNumber + ": выберите артикул товара.");
                    continue;
                }

                object quantityValue = row.Cells["colQuantity"].Value;
                int quantity;

                if (quantityValue == null || !int.TryParse(quantityValue.ToString().Trim(), out quantity))
                {
                    errors.AppendLine("• Строка " + rowNumber + ": количество должно быть целым числом.");
                    continue;
                }

                if (quantity <= 0)
                {
                    errors.AppendLine("• Строка " + rowNumber + ": количество должно быть больше нуля.");
                    continue;
                }

                                if (!usedArticles.Add(article))
                {
                    errors.AppendLine("• Строка " + rowNumber + ": артикул " + article + " уже есть в заказе. Укажите общее количество в одной строке.");
                    continue;
                }

                items.Add(new OrderItem { Article = article, Quantity = quantity });
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(
                    "Заказ не сохранён. Исправьте следующие ошибки:\n\n" + errors.ToString() + "\nПосле исправления нажмите «Сохранить» снова.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Order order = new Order
                {
                    OrderId = orderIdForEdit,
                    OrderDate = orderDate,
                    DeliveryDate = deliveryDate,
                    PickupPointId = Convert.ToInt32(cmbPickupPoint.SelectedValue),
                    UserId = Convert.ToInt32(cmbClient.SelectedValue),
                    PickupCode = Convert.ToInt32(txtPickupCode.Text),
                    StatusId = Convert.ToInt32(cmbStatus.SelectedValue)
                };

                int savedOrderId = OrderRepository.Save(order, items);

                MessageBox.Show(
                    orderIdForEdit == 0
                        ? "Заказ №" + savedOrderId + " добавлен.\nКод получения для клиента: " + order.PickupCode + "."
                        : "Изменения заказа №" + savedOrderId + " сохранены.",
                    "Сохранение выполнено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось сохранить заказ в базе данных.\nПроверьте введённые данные и повторите попытку.\n\nПодробности: " + exception.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (orderIdForEdit == 0)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Заказ №" + orderIdForEdit + " и весь его состав будут удалены безвозвратно.\nПродолжить удаление?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                OrderRepository.Delete(orderIdForEdit);

                MessageBox.Show(
                    "Заказ №" + orderIdForEdit + " удалён из базы данных.",
                    "Удаление выполнено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось удалить заказ из базы данных.\nПовторите попытку, при повторении ошибки обратитесь к администратору.\n\nПодробности: " + exception.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OrderEditForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK || !dataChanged)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Изменения заказа не сохранены и будут потеряны.\nВернуться к списку заказов без сохранения?",
                "Несохранённые изменения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void OrderEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsOpen = false;
        }
    }
}