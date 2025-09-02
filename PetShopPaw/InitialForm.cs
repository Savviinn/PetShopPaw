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
    public partial class InitialForm : Form
    {
        private Timer fadeInTimer;
        private Timer fadeOutTimer;

        public InitialForm() {
            InitializeComponent();
            this.Opacity = 0;
        }

        private void InitialForm_Load(object sender, EventArgs e) {
            fadeInTimer = new Timer();
            fadeInTimer.Interval = 30;
            fadeInTimer.Tick += FadeInTimer_Tick;
            fadeInTimer.Start();
        }

        private void FadeInTimer_Tick(object sender, EventArgs e) {
            // Кожні 30мс збільшуємо непрозорість на 5% допоки не стане 100%
            if (this.Opacity < 1.0) {
                this.Opacity += 0.05;
            }
            // Коли непрозорість стала 100%
            else {
                fadeInTimer.Stop(); // Зупиняємо поточний таймер
                Timer waitTimer = new Timer();
                waitTimer.Interval = 1500; // Чекаємо 1.5 секунд

                waitTimer.Tick += (s, ev) => {
                    waitTimer.Stop();
                    fadeOutTimer = new Timer();
                    fadeOutTimer.Interval = 30;
                    // Після цього запускаємо таймер зменшення непрозорості з таким же інтервалом
                    fadeOutTimer.Tick += FadeOutTimer_Tick;
                    fadeOutTimer.Start();
                };
                waitTimer.Start();
            }
        }

        private void FadeOutTimer_Tick(object sender, EventArgs e) {
            if (this.Opacity > 0.0) {
                this.Opacity -= 0.05;
            }
            else {
                fadeOutTimer.Stop();
                // Після закінчення усієї початкової анімації
                OpenMainForm();
            }
        }

        private void OpenMainForm() {
            this.Hide(); // Приховування початкової форми
            var mainForm = new ProductListForm();
            mainForm.ShowDialog(this); // Та запуск основної
            this.Close();
        }
    }
}
