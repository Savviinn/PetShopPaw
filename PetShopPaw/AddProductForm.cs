using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PetShopPaw
{
    public partial class AddProductForm : Form
    {
        private uint userID;
        public AddProductForm(uint userID) {
            InitializeComponent();
            this.userID = userID;
        }

        // Повернення до основної форми без змін
        private void CancelAddProductButton_Click(object sender, EventArgs e) {
            this.Close();            
        }

        public bool AddProduct() {
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return false;
            }

            // Ім'я товару повинно бути не порожнім,
            // Опис товару може бути порожнім,
            // Ціна повинна бути не порожньою, але NumericUpDown самостійно не дозволяє порожнє значення,
            // Кількість товарів повинна бути не порожньою, але NumericUpDown самостійно не дозволяє порожнє значення
            // Ідентифікатор користувача береться з основної форми
            if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text)) {
                return false;
            }

            // Формування запиту для вставлення нового рядку в базу даних
            string query = "INSERT INTO product (name, description, price, stock, userID) VALUES (@n, @d, @p, @s, @uID)";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@n", ProductNameTextBox.Text);
            cmd.Parameters.AddWithValue("@d", ProductDescriptionTextBox.Text);
            cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(ProductPriceNumeric.Value));
            cmd.Parameters.AddWithValue("@s", Convert.ToInt32(ProductStockNumeric.Value));
            cmd.Parameters.AddWithValue("@uID", userID);

            bool isSuccess = cmd.ExecuteNonQuery() > 0;
            db.CloseConnection();

            return isSuccess;
        }

        private void ConfirmAddProductButton_Click(object sender, EventArgs e) {
            if (AddProduct()) {
                this.DialogResult = DialogResult.OK;
            } else {
                MessageBox.Show("Не вдалося додати товар", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.Close();
        }
    }
}
