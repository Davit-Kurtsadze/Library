using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json; // NuGet

namespace LibraryClient
{
    public partial class Form1 : Form
    {
        string baseUri = "http://localhost:60845/Service1.svc/";

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string json = await client.GetStringAsync(baseUri + "GetBooks");
                    var books = JsonConvert.DeserializeObject<List<Book>>(json);
                    dgvBooks.DataSource = books;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ჩატვირთვის შეცდომა: " + ex.Message);
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("გთხოვთ, შეავსოთ სათაური");
                return;
            }

            var newBook = new Book
            {
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Year = int.TryParse(txtYear.Text, out int y) ? y : 0,
                Price = decimal.TryParse(txtPrice.Text, out decimal p) ? p : 0
            };

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var json = JsonConvert.SerializeObject(newBook);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(baseUri + "AddBook", content);
                    var result = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(result); 
                    btnLoad_Click(null, null); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("დამატების შეცდომა: " + ex.Message);
                }
            }
        }
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                var id = dgvBooks.SelectedRows[0].Cells["Id"].Value.ToString();

                var confirm = MessageBox.Show("ნამდვილად გსურთ წაშლა?", "დადასტურება", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (HttpClient client = new HttpClient())
                    {
                        try
                        {
                            var response = await client.DeleteAsync(baseUri + "DeleteBook/" + id);
                            var result = await response.Content.ReadAsStringAsync();
                            MessageBox.Show(result);
                            btnLoad_Click(null, null);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("წაშლის შეცდომა: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("გთხოვთ, მონიშნოთ წიგნი ცხრილში (მთლიანი სტრიქონი)!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                var updatedBook = new Book
                {
                    Id = (int)dgvBooks.SelectedRows[0].Cells["Id"].Value, 
                    Title = txtTitle.Text,
                    Author = txtAuthor.Text,
                    Year = int.Parse(txtYear.Text),
                    Price = decimal.Parse(txtPrice.Text)
                };

                using (HttpClient client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(updatedBook);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(baseUri + "UpdateBook", content);
                    MessageBox.Show(await response.Content.ReadAsStringAsync());
                    btnLoad_Click(null, null);
                }
            }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

                txtTitle.Text = row.Cells["Title"].Value?.ToString();
                txtAuthor.Text = row.Cells["Author"].Value?.ToString();
                txtYear.Text = row.Cells["Year"].Value?.ToString();
                txtPrice.Text = row.Cells["Price"].Value?.ToString();
            }
        }
    }
}