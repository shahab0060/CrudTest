using CrudTest.Domain.Dtos;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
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

namespace CrudTest.WindowsForm.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void NavbarCategoriesPageBtn_Click(object sender, EventArgs e)
        {
            Category.IndexForm indexForm = new Category.IndexForm();
            indexForm.Show();
        }

        private void NavbarProductPageBtn_Click(object sender, EventArgs e)
        {
            Products.IndexForm indexForm = new Products.IndexForm();
            indexForm.Show();
        }
    }
}
