namespace BikeStore
{
    partial class OrderCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором

        private void InitializeComponent()
        {
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.lblArticles = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.pnlDelivery = new System.Windows.Forms.Panel();
            this.lblDeliveryCaption = new System.Windows.Forms.Label();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.pnlInfo.SuspendLayout();
            this.pnlDelivery.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlInfo
            // 
            this.pnlInfo.BackColor = System.Drawing.Color.White;
            this.pnlInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInfo.Controls.Add(this.lblArticles);
            this.pnlInfo.Controls.Add(this.lblStatus);
            this.pnlInfo.Controls.Add(this.lblAddress);
            this.pnlInfo.Controls.Add(this.lblOrderDate);
            this.pnlInfo.Location = new System.Drawing.Point(10, 10);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(755, 108);
            this.pnlInfo.TabIndex = 0;
            // 
            // lblArticles
            // 
            this.lblArticles.AutoEllipsis = true;
            this.lblArticles.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblArticles.ForeColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.lblArticles.Location = new System.Drawing.Point(10, 8);
            this.lblArticles.Name = "lblArticles";
            this.lblArticles.Size = new System.Drawing.Size(733, 24);
            this.lblArticles.TabIndex = 0;
            this.lblArticles.Text = "Артикул заказа";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 34);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(733, 20);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Статус заказа";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoEllipsis = true;
            this.lblAddress.Location = new System.Drawing.Point(10, 56);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(733, 20);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "Адрес пункта выдачи (текст)";
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoEllipsis = true;
            this.lblOrderDate.Location = new System.Drawing.Point(10, 78);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(733, 20);
            this.lblOrderDate.TabIndex = 3;
            this.lblOrderDate.Text = "Дата заказа";
            // 
            // pnlDelivery
            // 
            this.pnlDelivery.BackColor = System.Drawing.Color.White;
            this.pnlDelivery.Controls.Add(this.lblDeliveryCaption);
            this.pnlDelivery.Controls.Add(this.lblDeliveryDate);
            this.pnlDelivery.Location = new System.Drawing.Point(780, 10);
            this.pnlDelivery.Name = "pnlDelivery";
            this.pnlDelivery.Size = new System.Drawing.Size(180, 108);
            this.pnlDelivery.TabIndex = 1;
            this.pnlDelivery.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDelivery_Paint);
            // 
            // lblDeliveryCaption
            // 
            this.lblDeliveryCaption.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryCaption.Location = new System.Drawing.Point(5, 26);
            this.lblDeliveryCaption.Name = "lblDeliveryCaption";
            this.lblDeliveryCaption.Size = new System.Drawing.Size(168, 20);
            this.lblDeliveryCaption.TabIndex = 0;
            this.lblDeliveryCaption.Text = "Дата доставки";
            this.lblDeliveryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblDeliveryDate.ForeColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.lblDeliveryDate.Location = new System.Drawing.Point(5, 50);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(168, 32);
            this.lblDeliveryDate.TabIndex = 1;
            this.lblDeliveryDate.Text = "01.01.2026";
            this.lblDeliveryDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OrderCard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlDelivery);
            this.Controls.Add(this.pnlInfo);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.Name = "OrderCard";
            this.Size = new System.Drawing.Size(975, 130);
            this.pnlInfo.ResumeLayout(false);
            this.pnlDelivery.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblArticles;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.Panel pnlDelivery;
        private System.Windows.Forms.Label lblDeliveryCaption;
        private System.Windows.Forms.Label lblDeliveryDate;
    }
}