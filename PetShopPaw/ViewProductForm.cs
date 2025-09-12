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

namespace PetShopPaw
{
    public partial class ViewProductForm : Form
    {
        private uint productID;

        public ViewProductForm(uint id) {
            InitializeComponent();
            productID = id;
        }

        private void LoadProductData() {
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            uint userID = 0;
            
            // Пошук товару в базі даних
            string query = "SELECT name, description, price, stock, userID FROM product WHERE id=@id";
            var cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", productID);

            MySqlDataReader reader = cmd.ExecuteReader();
            // Якщо такий товар існує, то записуємо дані в форму
            if (reader.Read()) {
                ProductNameTextBox.Text = reader.GetString("name");
                ProductDescriptionTextBox.Text = reader.GetString("description");
                ProductPriceTextBox.Text = reader.GetDecimal("price").ToString();
                ProductStockTextBox.Text = reader.GetInt32("stock").ToString();
                userID = reader.GetUInt32("userID");
            }
            reader.Close();

            // Шукаємо користувача(продавця) цього товару
            query = "SELECT login FROM user WHERE id=@uID";
            cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@uID", userID);

            reader = cmd.ExecuteReader();
            if (reader.Read()) {
                ProductSellerLabel.Text = $"Перегляд товару користувача \"{reader.GetString("login")}\"";
            }
            reader.Close();

            db.CloseConnection();
        }

        private void ViewProductForm_Load(object sender, EventArgs e) {
            LoadProductData();
        }

        // Повернення до основної форми
        private void ReturnButton_Click(object sender, EventArgs e) {
            this.Close();
        }
    }
}
