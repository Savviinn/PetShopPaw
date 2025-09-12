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
    public partial class EditProductForm : Form
    {
        private uint userID;
        private uint productID;
        private bool isAdmin = false;

        public EditProductForm(uint userID, uint productID) {
            InitializeComponent();
            this.productID = productID;
            this.userID = userID;

            // Одразу при вході перевіряємо чи адмін відкрив цю форму

            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                this.Close();
                return;
            }

            string query = "SELECT * FROM admin WHERE userID=@uID";
            var cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@uID", userID);

            var reader = cmd.ExecuteReader();
            if (reader.Read()) {
                isAdmin = true;
            }
            reader.Close();

            db.CloseConnection();
        }

        private void LoadProductData() {
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            string query;
            MySqlCommand cmd;
            MySqlDataReader reader;

            query = "SELECT name, description, price, stock FROM product WHERE id=@id";
            cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", productID);

            reader = cmd.ExecuteReader();
            if (reader.Read()) {
                ProductNameTextBox.Text = reader.GetString("name");
                ProductDescriptionTextBox.Text = reader.GetString("description");
                ProductPriceNumeric.Value = reader.GetDecimal("price");
                ProductStockNumeric.Value = reader.GetInt32("stock");
            }
            reader.Close();

            db.CloseConnection();
        }

        private void UpdateProductData() { 
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            // Ім'я товару повинно бути не порожнім,
            // Опис товару може бути порожнім,
            // Ціна повинна бути не порожньою, але NumericUpDown самостійно не дозволяє порожнє значення,
            // Кількість товарів повинна бути не порожньою, але NumericUpDown самостійно не дозволяє порожнє значення
            // Ідентифікатор користувача береться з основної форми
            if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text)) {
                return;
            }

            string query;
            MySqlCommand cmd;

            // Якщо це адмін, то дозволяємр оновити товар
            if (isAdmin) {
                query = "UPDATE product SET name=@n, description=@d, price=@p, stock=@s WHERE id=@id";

                cmd = new MySqlCommand(query, db.GetConnection());
            }
            // Інакше треба перевірити чи цей користувач є власником
            else {
                query = "UPDATE product SET name=@n, description=@d, price=@p, stock=@s WHERE id=@id AND userID=@uID";

                cmd = new MySqlCommand(query, db.GetConnection());
                cmd.Parameters.AddWithValue("@uID", userID);
            }
            cmd.Parameters.AddWithValue("@n", ProductNameTextBox.Text);
            cmd.Parameters.AddWithValue("@d", ProductDescriptionTextBox.Text);
            cmd.Parameters.AddWithValue("@p", Convert.ToDecimal(ProductPriceNumeric.Value));
            cmd.Parameters.AddWithValue("@s", Convert.ToInt32(ProductStockNumeric.Value));
            cmd.Parameters.AddWithValue("@id", productID);

            cmd.ExecuteNonQuery();
            db.CloseConnection();
        }

        private void ConfirmAddProductButton_Click(object sender, EventArgs e) {
            UpdateProductData();

            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        // Поверенення до основної форми без оновлення
        private void CancelAddProductButton_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void EditProductForm_Load(object sender, EventArgs e) {
            LoadProductData();
        }
    }
}
