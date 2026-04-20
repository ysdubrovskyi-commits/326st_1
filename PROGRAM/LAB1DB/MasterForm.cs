using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace LAB1DB
{
    public partial class MasterForm : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Lab1DB;Integrated Security=True;TrustServerCertificate=True";

        public MasterForm()
        {
            InitializeComponent();
            this.Load += MasterForm_Load;
        }

        private void MasterForm_Load(object? sender, EventArgs e)
        {
            LoadMaster();
        }

        private void LoadMaster()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT MasterId, CompanyName, Category, Price, Description FROM Master";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        dataGridView1.DataSource = table;
                    }
                }

                dataGridView1.Columns["MasterId"].HeaderText = "Код";
                dataGridView1.Columns["CompanyName"].HeaderText = "Компанія";
                dataGridView1.Columns["Category"].HeaderText = "Категорія";
                dataGridView1.Columns["Price"].HeaderText = "Ціна";
                dataGridView1.Columns["Description"].HeaderText = "Опис";
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }
    }
}