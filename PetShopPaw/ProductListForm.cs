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
    public partial class ProductListForm : Form
    {
        internal string currentUserName { get; private set; } = string.Empty;
        internal string currentUserPassword { get; private set; } = string.Empty;
        internal uint currentUserID { get; private set; } = 0;
        internal bool isAdmin { get; private set; } = false;
        internal bool isAutorized { get; private set; } = false;

        public ProductListForm() {
            InitializeComponent();

            var viewFunction = new Action(() => {
                // Якщо є товар для обробки
                if (ProductList.Tag != null) {
                    uint productID = Convert.ToUInt32(ProductList.Tag);
                    this.Hide(); 
                    // Відкриваємо іншу форму для переглядання товару
                    ViewProductForm viewProductForm = new ViewProductForm(productID);
                    viewProductForm.Location = this.Location;
                    viewProductForm.ShowDialog();
                    this.Show();
                }
            });
            SomeoneProductContextMenuStrip.Hide();
            SomeoneProductContextMenuStrip.Items.Add(
                "Переглянути", null, (s, e) => viewFunction()
            );

            OwnProductContextMenuStrip.Hide();
            OwnProductContextMenuStrip.Items.Add(
                "Переглянути", null, (s, e) => viewFunction()
            );
            OwnProductContextMenuStrip.Items.Add("Редагувати", null, (s, e) => {
                // Якщо є товар для обробки
                if (ProductList.Tag != null && isAutorized) {
                    uint productID = Convert.ToUInt32(ProductList.Tag);
                    this.Hide();
                    // Відкриваємо іншу форму для редагування товару
                    EditProductForm editProductForm = new EditProductForm(currentUserID, productID);
                    editProductForm.Location = this.Location;
                    // Оновлюємо основний список товарів, якщо були підтвердженні зміни
                    if (editProductForm.ShowDialog() == DialogResult.OK) {
                         ProductListLoad();
                    }
                    this.Show();
                }
            });
            OwnProductContextMenuStrip.Items.Add("Видалити", null, (s, e) => {
                // Якщо є товар для обробки
                if (ProductList.Tag != null && isAutorized) {
                    uint productID = Convert.ToUInt32(ProductList.Tag);

                    // Виведення вікна підтвердження дії
                    var confirmResult = MessageBox.Show(
                        this, 
                        "Ви впевнені, що хочете видалити цей товар?", 
                        "Підтвердження видалення", 
                        MessageBoxButtons.YesNo
                    );

                    // Якщо підтвердженно, то видаляємо товар та оновлюємо таблицю
                    if (confirmResult == DialogResult.Yes) {
                        ProductDelete(productID);
                        ProductListLoad();
                    }
                }
            });
        }

        public bool UpdateCurrentUser(string userName, string password) {
            // Забороняємо занадто короткий логін та пароль
            if (userName.Length < 4 || password.Length < 6) {
                return false;
            }
            bool updated = false;

            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return false;
            }

            // Формуємо запит для отримання користувача з таким логіном та паролем
            string query = "SELECT * FROM user WHERE login=@l AND password=SHA2(@p, 256)";
            // Формуємо команду для відкритої бази даних
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            // Вносимо безпечні дані, щоб уберегтися від несанкціонованих SQL-ін'єкцій
            cmd.Parameters.AddWithValue("@l", userName); 
            cmd.Parameters.AddWithValue("@p", password);
            
            // Зчитуємо дані отримані з виконання команди
            MySqlDataReader reader = cmd.ExecuteReader();
            // Якщо такий користувач є, то оновлюємо дані
            if (reader.Read()) {
                currentUserName = reader["login"].ToString();
                currentUserPassword = password;
                currentUserID = Convert.ToUInt32(reader["id"]);
                updated = true;
            } 
            reader.Close();

            // Якщо оновили дані форми, то також перевіряємо чи є даний користувач адміністратором
            if (updated) {
                query = "SELECT * FROM admin WHERE userID=@uID";
                cmd = new MySqlCommand(query, db.GetConnection());
                cmd.Parameters.AddWithValue("@uID", currentUserID);

                reader = cmd.ExecuteReader();
                if (reader.Read()) {
                    isAdmin = true;
                } 
                else {
                    isAdmin = false;
                }
                reader.Close();

                isAutorized = true;
            } 
            // Якщо оновлення не було, виводимо відповідну помилку
            else {
                //currentUser = "";
                MessageBox.Show(this, "Не вдалося оновити інформацію про користувача", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            db.CloseConnection();
            return updated;
        }
        private void ProductDelete(uint productID) {
            DB db = new DB();
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            string query;
            MySqlCommand cmd;

            // Якщо це адмін, то він може видалити без обмежень
            if (isAdmin) {
                query = "DELETE FROM product WHERE id=@id";
                cmd = new MySqlCommand(query, db.GetConnection());
                cmd.Parameters.AddWithValue("@id", productID);
            }
            // Якщо це звичайний користувач, то це може робити тільки власник товару
            else {
                query = "DELETE FROM product WHERE id=@id AND userID = @uID";
                cmd = new MySqlCommand(query, db.GetConnection());
                cmd.Parameters.AddWithValue("@id", productID);
                cmd.Parameters.AddWithValue("@uID", currentUserID);

            }

            // Виконання команди
            cmd.ExecuteNonQuery();
            db.CloseConnection();
        }

        private void ProductListLoad() {
            DB db = new DB();
            // Відкриваємо доступ до серверу
            db.OpenConnection();
            if (db.GetConnection().State != ConnectionState.Open) {
                return;
            }

            // Формуємо строку запиту отримання деяких стовпців з бази даних
            string query = "SELECT id, name, description, price, stock, userID FROM product";
            // Формуємо команду для поточного серверу
            var cmd = new MySqlCommand(query, db.GetConnection());
            var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            
            // Заповнюємо внутрішню таблицю отриманними даними з сервера
            adapter.Fill(table);

            ProductList.DataSource = table;
            // Приховуємо стовпці з ідентифікаторами користувачей
            if (ProductList.Columns.Contains("userID")) {
                ProductList.Columns["userID"].Visible = false;
            }
            // Приховуємо стовпці з ідентифікаторами товарів
            if (ProductList.Columns.Contains("id")) {
                ProductList.Columns["id"].Visible = false;
            }

            // Записуємо загальну кількість отриманих товарів
            ProductCount.Text = table.Rows.Count.ToString();

            // Закриваємо доступ до серверу
            db.CloseConnection();

            // Форматуємо таблицю так, щоб всі стовпці автоматично змінювали свій розмір за змістом, а "опис" товару був на всю ширину
            if (ProductList.Columns.Count > 0) {                
                ProductList.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                ProductList.Columns["name"].HeaderText = "Назва";
                ProductList.Columns["price"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                ProductList.Columns["price"].HeaderText = "Ціна";
                ProductList.Columns["stock"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                ProductList.Columns["stock"].HeaderText = "В наявності";

                ProductList.Columns["description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                ProductList.Columns["description"].HeaderText = "Опис";
            }
        }

        private void ProductListForm_Load(object sender, EventArgs e) {
            // Тільки після цього всього завантажуємо список товарів
            ProductListLoad();
            ProductList.ClearSelection();
        }

        private void ProductList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e) {
            // Припиняємо обробку, якщо було натиснення на "Header" таблиці
            if (e.RowIndex < 0) {
                ProductList.Tag = null;
                return;
            }

            int productID = Convert.ToInt32(ProductList.Rows[e.RowIndex].Cells["id"].Value);
            ProductList.Tag = productID; // Зберігаємо поточний ідентифікатор товару в самій таблиці

            uint ownerID = 0;
            // Шукаємо ідентифікатор власника поточного товару
            if (ProductList.Columns.Contains("userID")) {
                var val = ProductList.Rows[e.RowIndex].Cells["userID"].Value;
                if (val != DBNull.Value) {
                    ownerID = Convert.ToUInt32(val);
                }
            }

            // Якщо було натиснуто праву кнопку миші
            if (e.Button == MouseButtons.Right) {
                ProductList.ClearSelection(); // Прибираємо усі поточні виділення
                ProductList.Rows[e.RowIndex].Selected = true; // Та робимо поточний рядок виділенним
                ProductList.CurrentCell 
                    = ProductList.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];

                // Якщо це адмін або власник цього товару, то вилазить меню з усіма можливостями
                if (isAdmin || ownerID == currentUserID) {
                    OwnProductContextMenuStrip.Show(Cursor.Position);
                } 
                // Інакше показуємо меню тільки з переглядом
                else {
                    SomeoneProductContextMenuStrip.Show(Cursor.Position);
                }
            }
        }

        private void PersonalAccountButton_Click(object sender, EventArgs e) {
            this.Hide(); // Приховуємо основну форму 

            // Якщо користувач не був авторизований, то виводимо форму для входу в аккаунт замість особистого кабінету
            if (!isAutorized) {
                LoginForm loginForm = new LoginForm();
                loginForm.Location = this.Location;
                // Якщо не було входу в аккаунт, то закриваємо форму логіну
                if (loginForm.ShowDialog(this) != DialogResult.OK) {
                    loginForm.Hide();
                    loginForm.Close();
                    this.Show();
                    return;
                }
                // Намагаємося оновити поточного користувача
                if (!UpdateCurrentUser(loginForm.loggedUserName, loginForm.loggedUserPassword)) {
                    this.Show();
                    return;
                }
                // Якщо вхід успішний, то намагаємося завантажити особистий кабінет користувача
            }

            var personalAccountForm = new PersonalAccountForm(currentUserID);
            personalAccountForm.Location = this.Location;
            // Виводимо форму особистого кабінету та оновлюємо таблицю цієї форми, якщо були зміни в тій
            if (personalAccountForm.ShowDialog(this) == DialogResult.OK) {
                ProductListLoad();
            }
            this.Show();
        }
    }
}
