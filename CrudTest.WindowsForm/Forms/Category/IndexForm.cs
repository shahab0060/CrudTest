using CrudTest.Domain.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrudTest.WindowsForm.Forms.Category
{
    public partial class IndexForm : Form
    {
        private readonly HttpClient _client;
        public IndexForm()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("http://localhost:5266/Category/");
            InitializeComponent();
        }

        private async void LastPageBtn_Click(object sender, EventArgs e)
        {
            
        }


        async Task LoadCategories(FilterCategoriesDto filter)
        {
            var result = await _client.GetAsync($"list?{nameof(filter.PageId)}={filter.PageId}");
            if (!result.IsSuccessStatusCode)
            {
                MessageBox.Show("failed to load data", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FilterCategoriesResultDto filterCategoriesResult = JsonSerializer.Deserialize<FilterCategoriesResultDto>(await result.Content.ReadAsStringAsync());
            if (filterCategoriesResult is null) return;
            CategoriesDataGridView.DataSource = filterCategoriesResult.Items;
            CurrentPagIdBtn.Text = filterCategoriesResult.PageId.ToString();
            FirstPageBtn.Text = filterCategoriesResult.StartPage.ToString();
            LastPageBtn.Text = filterCategoriesResult.EndPage.ToString();
            PreviousPageBtn.Enabled = filterCategoriesResult.PageId > 1;
            NextPageBtn.Enabled = filterCategoriesResult.PageId < filterCategoriesResult.EndPage;
            CategoriesDataGridView.Refresh();
        }

        private async void FirstPageBtn_Click(object sender, EventArgs e)
        {
           
        }

        private async void PreviousPageBtn_Click(object sender, EventArgs e)
        {
            
        }

        private async void NextPageBtn_Click(object sender, EventArgs e)
        {
           
        }

        private async void NavbarDeleteBtn_Click(object sender, EventArgs e)
        {
            if (CategoriesDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("please selecta  row", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var id = int.Parse(CategoriesDataGridView.SelectedRows[0].Cells[0].Value.ToString());
            var result = await _client.DeleteAsync($"{id}");
            if (!result.IsSuccessStatusCode)
            {
                MessageBox.Show("failed to load dat", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string message = await result.Content.ReadAsStringAsync();
            MessageBox.Show(message, "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadCategories(new FilterCategoriesDto());
        }

        private async void IndexForm_Load(object sender, EventArgs e)
        {

            FilterCategoriesDto filter = new FilterCategoriesDto()
            {
                PageId = 1,
            };
            await LoadCategories(filter);
        }

        private void NavbarCategoriesPageBtn_Click(object sender, EventArgs e)
        {
            Category.IndexForm indexForm = new Category.IndexForm();
            indexForm.Show();
        }

        private void NavbarCategoryPageBtn_Click(object sender, EventArgs e)
        {
            Products.IndexForm indexForm = new Products.IndexForm();
            indexForm.Show();
        }

        private void NavbarCreateBtn_Click(object sender, EventArgs e)
        {
            Category.CreateForm createForm = new CreateForm();
            createForm.ShowDialog();
        }

        private void NavbarUpdateBtn_Click(object sender, EventArgs e)
        {
            if (CategoriesDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("please select a row to edit", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var id = int.Parse(CategoriesDataGridView.SelectedRows[0].Cells[0].Value.ToString());
            UpdateForm update = new UpdateForm(id);
            update.ShowDialog();
        }

        private async Task NavbarDeleteBtn_Click_1(object sender, EventArgs e)
        {
            if (CategoriesDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("please select a row to delete", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var id = int.Parse(CategoriesDataGridView.SelectedRows[0].Cells[0].Value.ToString());
            var res = await _client.DeleteAsync($"{id}");
            string message = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
            {
                MessageBox.Show(message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show(message, "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadCategories(new FilterCategoriesDto() { PageId = int.Parse(CurrentPagIdBtn.Text) });
        }

        private async void NextPageBtn_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(CurrentPagIdBtn.Text, out int pageId)) return;
            FilterCategoriesDto filter = new FilterCategoriesDto()
            {
                PageId = pageId + 1,
            };
            await LoadCategories(filter);
        }

        private async void LastPageBtn_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(this.Text, out int pageId)) return;
            FilterCategoriesDto filter = new FilterCategoriesDto()
            {
                PageId = pageId,
            };
            await LoadCategories(filter);
        }

        private async void CurrentPagIdBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(this.Text, out int pageId)) return;
            FilterCategoriesDto filter = new FilterCategoriesDto()
            {
                PageId = pageId,
            };
            await LoadCategories(filter);
        }

        private async void PreviousPageBtn_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(CurrentPagIdBtn.Text, out int pageId)) return;
            FilterCategoriesDto filter = new FilterCategoriesDto()
            {
                PageId = pageId - 1,
            };
            await LoadCategories(filter);
        }

        private async void FirstPageBtn_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(this.Text, out int pageId)) return;
            FilterCategoriesDto filter = new FilterCategoriesDto()
            {
                PageId = pageId,
            };
            await LoadCategories(filter);
        }
    }
}
