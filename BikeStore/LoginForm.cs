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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            picLogo.Image = AppImages.LoadResource("logo.png");
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(
                    "Заполните поля «Логин» и «Пароль».\nДанные для входа можно взять у администратора системы.",
                    "Не заполнены поля",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                const string sql = @"
SELECT u.UserID, u.FullName, r.RoleName
FROM Users u
INNER JOIN Roles r ON r.RoleID = u.RoleID
WHERE u.Login = @login AND u.Password = @password;";

                DataTable result = Db.Query(sql, Db.Param("@login", login), Db.Param("@password", password));

                if (result.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Неверный логин или пароль.\nПроверьте раскладку клавиатуры и регистр символов и повторите попытку.",
                        "Ошибка входа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                DataRow user = result.Rows[0];
                AppSession.SignIn(
                    Convert.ToInt32(user["UserID"]),
                    user["FullName"].ToString(),
                    AppSession.ParseRole(user["RoleName"].ToString()));

                OpenProductsForm();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\nПроверьте, что служба SQL Server запущена, и повторите попытку.\n\nПодробности: " + exception.Message,
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            AppSession.SignOut();
            OpenProductsForm();
        }

                        private void OpenProductsForm()
        {
            Hide();

            using (ProductsForm productsForm = new ProductsForm())
            {
                productsForm.ShowDialog();
            }

            AppSession.SignOut();
            txtPassword.Clear();
            Show();
        }
    }
}
