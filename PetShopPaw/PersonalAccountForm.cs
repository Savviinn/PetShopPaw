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
    public partial class PersonalAccountForm : Form
    {
        private uint userID;
        private bool isChanged = false;

        public PersonalAccountForm(uint userID) {
            InitializeComponent();
            this.userID = userID;

            ProductContextMenuStrip.Hide();
            ProductContextMenuStrip.Items.Add(
                "Переглянути", null, (s, e) => {
                    if (ProductList.Tag != null) {
                        uint productID = Convert.ToUInt32(ProductList.Tag);
                        this.Hide();
                        ViewProductForm viewProductForm = new ViewProductForm(productID);
                        viewProductForm.Location = this.Location;
                        viewProductForm.ShowDialog();
                        this.Show();
                    }
                }
            );
            ProductContextMenuStrip.Items.Add("Редагувати", null, (s, e) => {
                if (ProductList.Tag != null) {
                    uint productID = Convert.ToUInt32(ProductList.Tag);
                    this.Hide();
                    EditProductForm editProductForm = new EditProductForm(userID, productID);
                    editProductForm.Location = this.Location;
                    if (editProductForm.ShowDialog() == DialogResult.OK) {
                        ProductListLoad();
                        isChanged = true;
                    }
                    this.Show();
                }
            });
            ProductContextMenuStrip.Items.Add("Видалити", null, (s, e) => {
                if (ProductList.Tag != null) {
                    uint productID = Convert.ToUInt32(ProductList.Tag);

                    var confirmResult = MessageBox.Show(
                        this,
                        "Ви впевнені, що хочете видалити цей товар?",
                        "Підтвердження видалення",
                        MessageBoxButtons.YesNo
                    );

                    if (confirmResult == DialogResult.Yes) {
                        ProductDelete(productID);
                        ProductListLoad();
                        isChanged = true;
                    }
                }
            });
        }

        private void ProductDelete(uint id) {
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            string query = "DELETE FROM product WHERE id=@id AND userID = @uID";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@uID", userID);

            cmd.ExecuteNonQuery();
            db.CloseConnection();
        }

        private void ProductListLoad() {
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            //Завантаження товарів з БД конкретного користувача
            string query = "SELECT id, name, description, price, stock FROM product WHERE userID = @uID";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.Add("@uID", MySqlDbType.UInt32).Value = userID;

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            ProductList.DataSource = table;
            // Приховання ідентифікатору товарів
            if (ProductList.Columns.Contains("id")) {
                ProductList.Columns["id"].Visible = false;
            }

            ProductCount.Text = table.Rows.Count.ToString();

            db.CloseConnection();

            // Форматування стовпців товарів
            if (ProductList.Columns.Count > 0) {
                ProductList.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                ProductList.Columns["name"].HeaderText = "Назва";
                ProductList.Columns["price"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                ProductList.Columns["price"].HeaderText = "Ціна";
                ProductList.Columns["stock"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                ProductList.Columns["stock"].HeaderText = "В наявністі";

                ProductList.Columns["description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                ProductList.Columns["description"].HeaderText = "Опис";
            }
        }

        // Повернення на основну форму при натисканні на кнопку
        private void ReturnButton_Click(object sender, EventArgs e) {
            this.Hide();
            //if (isChanged) {
            //    this.DialogResult = DialogResult.OK;
            //} else {
            //    this.DialogResult = DialogResult.Cancel;
            //}
            this.Close();
        }

        private void PersonalAccountForm_Load(object sender, EventArgs e) {
            ProductListLoad();
            ProductList.ClearSelection();
        }

        private void AddProductButton_Click(object sender, EventArgs e) {
            this.Hide();
            AddProductForm addProductForm = new AddProductForm(userID);
            addProductForm.Location = this.Location;
            // Відкриття форми для додавання товару та оновлення поточної форми, якщо було додавання
            if (addProductForm.ShowDialog() == DialogResult.OK) {
                ProductListLoad();
                isChanged = true;
            }
            this.Show();
        }

        // Повернення результатів змін при закритті форми
        private void PersonalAccountForm_FormClosed(object sender, FormClosedEventArgs e) {
            if (isChanged) {
                this.DialogResult = DialogResult.OK;
            } else {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void ProductList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e) {
            if (e.RowIndex < 0) {
                ProductList.Tag = null;
                return;
            }
            int productID = Convert.ToInt32(ProductList.Rows[e.RowIndex].Cells["id"].Value);
            ProductList.Tag = productID;

            ProductList.ClearSelection();
            ProductList.Rows[e.RowIndex].Selected = true;
            ProductList.CurrentCell
                = ProductList.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];

            if (e.Button == MouseButtons.Right) {
                ProductContextMenuStrip.Show(Cursor.Position);
            }
        }
    }
}
