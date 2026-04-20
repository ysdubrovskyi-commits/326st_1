using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB1DB
{
    public partial class HelpForm : Form
    {
        public HelpForm()
        {
            InitializeComponent();
            richTextBox1.LinkClicked += richTextBox1_LinkClicked;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            richTextBox1.Text = "";
            pictureBox1.Image = null;

            switch (listBox1.SelectedItem.ToString())
            {
                case "Головна форма Clients":
                    richTextBox1.Text =
                        "Головна форма призначена для роботи з таблицею клієнтів.\n" +
                        "Вона містить таблицю, кнопки навігації, пошук та збереження даних.\n\n" +
                        "Перейти до Master: http://master\n" +
                        "Додаткова довідка: http://popup";

                    pictureBox1.Image = Image.FromFile(@"C:\LabImage\clients.png");
                    break;

                case "Пошук":
                    richTextBox1.Text =
                        "Пошук виконується за полем ПІБ.\n" +
                        "Для цього потрібно ввести текст у поле пошуку та натиснути кнопку 'Пошук'.";
                    break;

                case "Збереження даних":
                    richTextBox1.Text =
                        "Після редагування даних необхідно натиснути кнопку 'Зберегти'.\n" +
                        "Це оновить інформацію у базі даних.";
                    break;

                case "Навігація":
                    richTextBox1.Text =
                        "Кнопки навігації дозволяють переміщатись між записами:\n" +
                        "< - попередній запис\n" +
                        "> - наступний запис\n" +
                        "|< - перший запис\n" +
                        ">| - останній запис";
                    break;

                case "Форма Master":
                    richTextBox1.Text =
                        "Форма Master містить інформацію про компанії.\n" +
                        "Вона відкривається через кнопку 'Master'.";

                    pictureBox1.Image = Image.FromFile(@"C:\LabImage\master.png");
                    break;

                case "Форма Holdings":
                    richTextBox1.Text =
                        "Форма Holdings містить інформацію про операції клієнтів.\n" +
                        "Вона відкривається через кнопку 'Holdings'.";

                    pictureBox1.Image = Image.FromFile(@"C:\LabImage\holdings.png");
                    break;

                case "Робота з фотографіями":
                    richTextBox1.Text =
                        "У таблиці клієнтів відображаються фотографії.\n" +
                        "Вони завантажуються з файлу за шляхом, який зберігається у базі даних.";
                    break;
            }
        }

        private void richTextBox1_LinkClicked(object? sender, LinkClickedEventArgs e)
        {
            if (e.LinkText == "http://master")
            {
                richTextBox1.Text =
                    "Це розділ Master.\n" +
                    "Тут відображається інформація про компанії.\n" +
                    "Дані виводяться у таблицю на окремій формі.";

                pictureBox1.Image = Image.FromFile(@"C:\LabImage\master.png");
            }

            if (e.LinkText == "http://popup")
            {
                MessageBox.Show(
                    "Це додаткове спливаюче вікно довідки.\n" +
                    "Воно відкривається без затирання основного вмісту.",
                    "Довідка"
                );
            }
        }
    }
}