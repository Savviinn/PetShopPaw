using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetShopPaw
{
    public partial class LoginForm : Form
    {
        internal string loggedUserName { get; private set; } = string.Empty;
        internal string loggedUserPassword { get; private set; } = string.Empty;

        public LoginForm() {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, EventArgs e) {
            // Забороняємо занадто короткий логін
            if (LoginTextBox.Text.Length < 4) {
                MessageBox.Show(this, "Логін має містити не менше 4 символів", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Забороняємо занадто короткий пароль
            if (PasswordTextBox.Text.Length < 6) {
                MessageBox.Show(this, "Пароль має містити не менше 6 символів", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            // Шукаємо користувача з таким логіном та паролем
            string query = "SELECT * FROM user WHERE login=@l AND password=SHA2(@p, 256)";
            var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@l", LoginTextBox.Text);
            cmd.Parameters.AddWithValue("@p", PasswordTextBox.Text);

            var reader = cmd.ExecuteReader();
            // Якщо такий користувач знайдено, то зберігаємо поточні введені дані для батьківської форми та закриваємо поточну
            if (reader.Read()) {
                this.Hide();
                loggedUserName = reader["login"].ToString();
                loggedUserPassword = PasswordTextBox.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();

            } 
            // Інакше виводимо помилку
            else {
                MessageBox.Show(this, "Неправильний логін або пароль", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            reader.Close();
            db.CloseConnection();
        }

        // Якщо в користувача немає аккаунту, він може обрати цю опцію
        private void AccountNotExistsLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            this.Hide();
            // Виведення форми для регістрації
            var registerForm = new RegisterForm();
            var result = registerForm.ShowDialog(this);
            // Якщо результат це не повернення до форми логіну та успішна регістрація(звичайне закриття форми), то закриваємо поточну форму
            if (result != DialogResult.Cancel && result != DialogResult.OK) {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }
            this.Show();
        }
    }
}
