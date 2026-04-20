using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using System.Drawing;

namespace LAB1DB
{
    public partial class Clients : Form
    {
        private string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Lab1DB;Integrated Security=True;TrustServerCertificate=True";

        private DataTable currentTable = new DataTable();

        public Clients()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadClients();
        }

        private void LoadClients(string searchText = "")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT ClientId, FullName, Address, Phone, PhotoPath FROM Clients " +
                                   "WHERE FullName LIKE @search";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            currentTable = new DataTable();
                            currentTable.Load(reader);
                            dataGridView1.DataSource = currentTable;
                        }
                    }
                }

               
                if (dataGridView1.Columns.Contains("ClientId"))
                    dataGridView1.Columns["ClientId"].HeaderText = "Код";

                if (dataGridView1.Columns.Contains("FullName"))
                    dataGridView1.Columns["FullName"].HeaderText = "ПІБ";

                if (dataGridView1.Columns.Contains("Address"))
                    dataGridView1.Columns["Address"].HeaderText = "Адреса";

                if (dataGridView1.Columns.Contains("Phone"))
                    dataGridView1.Columns["Phone"].HeaderText = "Телефон";

                if (dataGridView1.Columns.Contains("PhotoPath"))
                    dataGridView1.Columns["PhotoPath"].Visible = false;

                
                if (dataGridView1.Columns.Contains("Photo"))
                    dataGridView1.Columns.Remove("Photo");

               
                DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
                imageColumn.Name = "Photo";
                imageColumn.HeaderText = "Фото";
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dataGridView1.Columns.Add(imageColumn);

             
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow) continue;

                    string photoPath = dataGridView1.Rows[i].Cells["PhotoPath"].Value?.ToString() ?? "";

                    if (!string.IsNullOrWhiteSpace(photoPath) && File.Exists(photoPath))
                    {
                        using (var fs = new FileStream(photoPath, FileMode.Open, FileAccess.Read))
                        {
                            dataGridView1.Rows[i].Cells["Photo"].Value = Image.FromStream(fs);
                        }
                    }
                    else
                    {
                        dataGridView1.Rows[i].Cells["Photo"].Value = null;
                    }
                }

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.RowTemplate.Height = 80;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadClients(txtSearch.Text);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string query = @"UPDATE Clients 
                                         SET FullName = @name, 
                                             Address = @address, 
                                             Phone = @phone, 
                                             PhotoPath = @photo 
                                         WHERE ClientId = @id";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", row.Cells["ClientId"].Value);
                            command.Parameters.AddWithValue("@name", row.Cells["FullName"].Value?.ToString() ?? "");
                            command.Parameters.AddWithValue("@address", row.Cells["Address"].Value?.ToString() ?? "");
                            command.Parameters.AddWithValue("@phone", row.Cells["Phone"].Value?.ToString() ?? "");
                            command.Parameters.AddWithValue("@photo", row.Cells["PhotoPath"].Value?.ToString() ?? "");

                            command.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Зміни збережено!");
                LoadClients(txtSearch.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Лабораторна робота №1\n" +
                "Розробник: Дубровський Ярослав\n" +
                "Група: 326ст\n" +
                "ХАІ",
                "Про програму"
            );
        }

        private void helpContextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Ця програма призначена для роботи з базою даних клієнтів.\n" +
                "У наступній лабораторній роботі додаток буде розширено.",
                "Довідка"
            );
        }

        private void btnMaster_Click(object sender, EventArgs e)
        {
            MasterForm form = new MasterForm();
            form.Show();
        }

        private void btnHoldings_Click(object sender, EventArgs e)
        {
            HoldingsForm form = new HoldingsForm();
            form.ShowDialog();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int index = dataGridView1.CurrentRow.Index;
                if (index > 0)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[index - 1].Selected = true;
                    dataGridView1.CurrentCell = dataGridView1.Rows[index - 1].Cells[0];
                }
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 1)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[0].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[0].Cells[0];
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int index = dataGridView1.CurrentRow.Index;
                int lastIndex = dataGridView1.Rows.Count - 2;

                if (index < lastIndex)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[index + 1].Selected = true;
                    dataGridView1.CurrentCell = dataGridView1.Rows[index + 1].Cells[0];
                }
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            int lastIndex = dataGridView1.Rows.Count - 2;
            if (lastIndex >= 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[lastIndex].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[lastIndex].Cells[0];
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
    }
}