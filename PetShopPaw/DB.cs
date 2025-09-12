using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetShopPaw
{
    public class DB
    {
        // Поточна база даних localhost. Якщо це буде справжня база даних, то треба буде змінити ip в рядку з "server" та "port", якщо він буде іншим
        private MySqlConnection connection 
            = new MySqlConnection("server=127.0.0.1;user=user;password=;database=pet_shop_paw;");

        public MySqlConnection GetConnection() {
            return connection;
        }

        public void OpenConnection() {
            try {
                if (connection.State == System.Data.ConnectionState.Closed) {
                    connection.Open();
                }
            }
            catch(Exception ex) {
                MessageBox.Show("Помилка підключення до бази даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        public void CloseConnection() {
            try {
                if (connection.State == System.Data.ConnectionState.Open) {
                    connection.Close();
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Помилка закриття підключення до бази даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

    }
}
