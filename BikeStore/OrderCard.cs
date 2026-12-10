using System;
using System.Drawing;
using System.Windows.Forms;

namespace BikeStore
{
    public partial class OrderCard : UserControl
    {
        public event EventHandler OrderSelected;

        public Order CurrentOrder { get; private set; }

        public OrderCard(Order order)
        {
            InitializeComponent();
            CurrentOrder = order;
            FillCard();
            ConnectClicks(this);
        }

        private void FillCard()
        {
            lblArticles.Text = "Артикул заказа: " + CurrentOrder.Articles;
            lblStatus.Text = "Статус заказа: " + CurrentOrder.StatusName;
            lblAddress.Text = "Адрес пункта выдачи: " + CurrentOrder.PickupAddress;
            lblOrderDate.Text = "Дата заказа: " + CurrentOrder.OrderDate.ToString("dd.MM.yyyy");

                        lblDeliveryDate.Text = CurrentOrder.DeliveryDate.ToString("dd.MM.yyyy");
        }

        private void pnlDelivery_Paint(object sender, PaintEventArgs e)
        {
                        using (Pen pen = new Pen(Color.FromArgb(75, 0, 130), 2))
            {
                e.Graphics.DrawRectangle(pen, 1, 1, pnlDelivery.Width - 3, pnlDelivery.Height - 3);
            }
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
            if (OrderSelected != null)
            {
                OrderSelected(this, EventArgs.Empty);
            }
        }
    }
}