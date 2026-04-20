using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace LAB1DB
{
    public partial class HoldingsForm : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Lab1DB;Integrated Security=True;TrustServerCertificate=True";

        public HoldingsForm()
        {
            InitializeComponent();
            this.Load += HoldingsForm_Load;
        }

        private void HoldingsForm_Load(object? sender, EventArgs e)
        {
            LoadHoldings();
        }

        private void LoadHoldings()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT HoldingId, ClientId, MasterId, Quantity, PurchaseDate FROM Holdings";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        dataGridView1.DataSource = table;
                    }
                }

                dataGridView1.Columns["HoldingId"].HeaderText = "Код";
                dataGridView1.Columns["ClientId"].HeaderText = "Код клієнта";
                dataGridView1.Columns["MasterId"].HeaderText = "Код компанії";
                dataGridView1.Columns["Quantity"].HeaderText = "Кількість";
                dataGridView1.Columns["PurchaseDate"].HeaderText = "Дата";
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }
    }
}