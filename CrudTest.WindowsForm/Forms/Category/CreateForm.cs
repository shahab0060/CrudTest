using CrudTest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrudTest.WindowsForm.Forms.Category
{
    public partial class CreateForm : Form
    {
        private HttpClient _client;
        public CreateForm()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("http://localhost:5266/category/");
            InitializeComponent();
        }

        private async void SaveBtn_Click(object sender, EventArgs e)
        {
            string? name = NameInput.Text;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("please isnert name", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Domain.Entities.Category category = new Domain.Entities.Category()
            {
                Name = name
            };
            var res = await _client.PostAsJsonAsync<Domain.Entities.Category>("create", category);
            string message = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
            {
                MessageBox.Show(message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show(message, "info", MessageBoxButtons.OK, MessageBoxIcon.Error);
            this.Close();
        }

        private void NameInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
