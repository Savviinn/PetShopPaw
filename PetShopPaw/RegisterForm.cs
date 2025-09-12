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
    public partial class RegisterForm : Form
    {
        public RegisterForm() {
            InitializeComponent();
        }

        // Якщо в користувача вже є аккаунт, він може обрати цю опцію
        private void HasAccountLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            this.Hide();
            this.Close();
            this.DialogResult = DialogResult.Cancel;
            // Повернення до форми логіну
        }

        private void RegisterButton_Click(object sender, EventArgs e) {
            // Заборона створення аккаунту з ім'ям меншим за 4 символи
            if (LoginTextBox.Text.Length < 4) {
                MessageBox.Show(this, "Логін має містити не менше 4 символів", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Заборона створення аккаунту з паролем меншим за 6 символів
            if (PasswordConfirmTextBox.Text.Length < 6) {
                MessageBox.Show(this, "Пароль має містити не менше 6 символів", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Заборона створення аккаунту, якщо паролі не співпадають
            if (PasswordConfirmTextBox.Text != PasswordTextBox.Text) {
                MessageBox.Show(this, "Паролі не співпадають", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            // Пошук аккаунта з даним логіном
            string query = "SELECT * FROM user WHERE login=@l";
            var cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@l", LoginTextBox.Text);

            var reader = cmd.ExecuteReader();
            // Якщо користувач з таким логіном існує, то повідомляємо про помилку створення нового аккаунту
            if (reader.Read()) {
                MessageBox.Show(this, "Користувач з таким логіном вже існує", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                reader.Close();
                db.CloseConnection();
                return;
            }
            reader.Close();

            // Додавання нового аккаунта
            query = "INSERT INTO user (login, password) VALUES (@l, SHA2(@p, 256))";
            cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@l", LoginTextBox.Text);
            cmd.Parameters.AddWithValue("@p", PasswordConfirmTextBox.Text);

            cmd.ExecuteNonQuery();
            db.CloseConnection();

            MessageBox.Show(this, "Реєстрація пройшла успішно", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            this.Close();
            // Успішне повернення до форми логіну
            this.DialogResult = DialogResult.OK;
        }
    }
}
