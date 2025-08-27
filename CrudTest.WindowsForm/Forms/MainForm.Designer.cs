namespace CrudTest.WindowsForm.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            productBindingSource = new BindingSource(components);
            toolStrip1 = new ToolStrip();
            NavbarHomePageBtn = new ToolStripButton();
            NavbarCategoriesPageBtn = new ToolStripButton();
            NavbarProductPageBtn = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).BeginInit();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // productBindingSource
            // 
            productBindingSource.DataSource = typeof(Domain.Entities.Product);
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { NavbarHomePageBtn, NavbarCategoriesPageBtn, NavbarProductPageBtn });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1250, 34);
            toolStrip1.TabIndex = 5;
            toolStrip1.Text = "toolStrip1";
            // 
            // NavbarHomePageBtn
            // 
            NavbarHomePageBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarHomePageBtn.Image = (Image)resources.GetObject("NavbarHomePageBtn.Image");
            NavbarHomePageBtn.ImageTransparentColor = Color.Magenta;
            NavbarHomePageBtn.Name = "NavbarHomePageBtn";
            NavbarHomePageBtn.Size = new Size(65, 29);
            NavbarHomePageBtn.Text = "Home";
            // 
            // NavbarCategoriesPageBtn
            // 
            NavbarCategoriesPageBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarCategoriesPageBtn.Image = (Image)resources.GetObject("NavbarCategoriesPageBtn.Image");
            NavbarCategoriesPageBtn.ImageTransparentColor = Color.Magenta;
            NavbarCategoriesPageBtn.Name = "NavbarCategoriesPageBtn";
            NavbarCategoriesPageBtn.Size = new Size(100, 29);
            NavbarCategoriesPageBtn.Text = "Categories";
            NavbarCategoriesPageBtn.Click += NavbarCategoriesPageBtn_Click;
            // 
            // NavbarProductPageBtn
            // 
            NavbarProductPageBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarProductPageBtn.Image = (Image)resources.GetObject("NavbarProductPageBtn.Image");
            NavbarProductPageBtn.ImageTransparentColor = Color.Magenta;
            NavbarProductPageBtn.Name = "NavbarProductPageBtn";
            NavbarProductPageBtn.Size = new Size(86, 29);
            NavbarProductPageBtn.Text = "Products";
            NavbarProductPageBtn.Click += NavbarProductPageBtn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 740);
            Controls.Add(toolStrip1);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)productBindingSource).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView ProductsDataGridView;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn categoryIdDataGridViewTextBoxColumn;
        private BindingSource productBindingSource;
        private Button FirstPageBtn;
        private Button LastPageBtn;
        private Button NextPageBtn;
        private Button PreviousPageBtn;
        private ToolStrip toolStrip1;
        private ToolStripButton NavbarCreateBtn;
        private ToolStripButton NavbarProductPageBtn;
        private ToolStripButton NavbarCategoriesPageBtn;
        private ToolStripButton NavbarDeleteBtn;
        private Button CurrentPagIdBtn;
        private ToolStripButton NavbarHomePageBtn;
    }
}