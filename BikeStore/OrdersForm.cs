using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class OrdersForm : Form
    {
        private List<Order> orders = new List<Order>();

        public OrdersForm()
        {
            InitializeComponent();

            picLogo.Image = AppImages.LoadResource("logo.png");
            lblUser.Text = AppSession.FullName;
            lblRole.Text = AppSession.RoleTitle();

            btnAddOrder.Visible = AppSession.CanEditData;
            lblHint.Visible = AppSession.CanEditData;

            RefreshList();
        }

                public void RefreshList()
        {
            try
            {
                orders = OrderRepository.GetAll();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить список заказов из базы данных.\nПроверьте подключение и откройте окно заново.\n\nПодробности: " + exception.Message,
                    "Ошибка загрузки данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                orders = new List<Order>();
            }

            ShowOrders();
        }

        private void ShowOrders()
        {
            flpOrders.SuspendLayout();
            ClearCards();

            foreach (Order order in orders)
            {
                OrderCard card = new OrderCard(order);
                card.OrderSelected += Card_OrderSelected;
                flpOrders.Controls.Add(card);
            }

            flpOrders.ResumeLayout();

            lblCount.Text = "Всего заказов: " + orders.Count;
            lblEmpty.Visible = orders.Count == 0;

            if (lblEmpty.Visible)
            {
                lblEmpty.BringToFront();
            }
        }

        private void ClearCards()
        {
            while (flpOrders.Controls.Count > 0)
            {
                Control card = flpOrders.Controls[0];
                flpOrders.Controls.RemoveAt(0);
                card.Dispose();
            }
        }

        private void Card_OrderSelected(object sender, EventArgs e)
        {
            OrderCard card = (OrderCard)sender;
            OpenOrderEditor(card.CurrentOrder.OrderId);
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            OpenOrderEditor(0);
        }

                private void OpenOrderEditor(int orderId)
        {
            if (!AppSession.CanEditData)
            {
                MessageBox.Show(
                    "Добавлять, изменять и удалять заказы может только администратор.",
                    "Недостаточно прав",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

                        MessageBox.Show(
                "Форма добавления и редактирования заказа подключается на следующем шаге.",
                "Функционал в разработке",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}