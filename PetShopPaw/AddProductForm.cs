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

        public void AddProduct() {
            DB db = new DB();
            db.OpenConnection();

            // Формування запиту для вставлення нового рядку в базу даних
            string query = "INSERT INTO product (name, description, price, stock, userID) VALUES (@n, @d, @p, @s, @uID)";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@n", ProductNameTextBox.Text);
            cmd.Parameters.AddWithValue("@d", ProductDescriptionTextBox.Text);
            cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(ProductPriceTextBox.Text));
            cmd.Parameters.AddWithValue("@s", Convert.ToInt32(ProductStockTextBox.Text));
            cmd.Parameters.AddWithValue("@uID", userID);

            cmd.ExecuteNonQuery();
            db.CloseConnection();

        }

        private void ConfirmAddProductButton_Click(object sender, EventArgs e) {
            AddProduct();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
