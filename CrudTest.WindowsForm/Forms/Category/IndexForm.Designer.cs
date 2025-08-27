namespace CrudTest.WindowsForm.Forms.Category
{
    partial class IndexForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IndexForm));
            CurrentPagIdBtn = new Button();
            toolStrip1 = new ToolStrip();
            NavbarCreateBtn = new ToolStripButton();
            NavbarUpdateBtn = new ToolStripButton();
            NavbarDeleteBtn = new ToolStripButton();
            PreviousPageBtn = new Button();
            NextPageBtn = new Button();
            LastPageBtn = new Button();
            FirstPageBtn = new Button();
            CategoriesDataGridView = new DataGridView();
            toolStrip2 = new ToolStrip();
            NavbarHomePageBtn = new ToolStripButton();
            NavbarCategoriesPageBtn = new ToolStripButton();
            NavbarProductPageBtn = new ToolStripButton();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CategoriesDataGridView).BeginInit();
            toolStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // CurrentPagIdBtn
            // 
            CurrentPagIdBtn.Location = new Point(422, 652);
            CurrentPagIdBtn.Name = "CurrentPagIdBtn";
            CurrentPagIdBtn.Size = new Size(112, 34);
            CurrentPagIdBtn.TabIndex = 13;
            CurrentPagIdBtn.Text = "1";
            CurrentPagIdBtn.UseVisualStyleBackColor = true;
            CurrentPagIdBtn.Click += CurrentPagIdBtn_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { NavbarCreateBtn, NavbarUpdateBtn, NavbarDeleteBtn });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1318, 34);
            toolStrip1.TabIndex = 12;
            toolStrip1.Text = "toolStrip1";
            // 
            // NavbarCreateBtn
            // 
            NavbarCreateBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarCreateBtn.Image = (Image)resources.GetObject("NavbarCreateBtn.Image");
            NavbarCreateBtn.ImageTransparentColor = Color.Magenta;
            NavbarCreateBtn.Name = "NavbarCreateBtn";
            NavbarCreateBtn.Size = new Size(66, 29);
            NavbarCreateBtn.Text = "Create";
            NavbarCreateBtn.Click += NavbarCreateBtn_Click;
            // 
            // NavbarUpdateBtn
            // 
            NavbarUpdateBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarUpdateBtn.Image = (Image)resources.GetObject("NavbarUpdateBtn.Image");
            NavbarUpdateBtn.ImageTransparentColor = Color.Magenta;
            NavbarUpdateBtn.Name = "NavbarUpdateBtn";
            NavbarUpdateBtn.Size = new Size(74, 29);
            NavbarUpdateBtn.Text = "Update";
            NavbarUpdateBtn.Click += NavbarUpdateBtn_Click;
            // 
            // NavbarDeleteBtn
            // 
            NavbarDeleteBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarDeleteBtn.Image = (Image)resources.GetObject("NavbarDeleteBtn.Image");
            NavbarDeleteBtn.ImageTransparentColor = Color.Magenta;
            NavbarDeleteBtn.Name = "NavbarDeleteBtn";
            NavbarDeleteBtn.Size = new Size(66, 29);
            NavbarDeleteBtn.Text = "Delete";
            // 
            // PreviousPageBtn
            // 
            PreviousPageBtn.Location = new Point(271, 652);
            PreviousPageBtn.Name = "PreviousPageBtn";
            PreviousPageBtn.Size = new Size(112, 34);
            PreviousPageBtn.TabIndex = 11;
            PreviousPageBtn.Text = "<";
            PreviousPageBtn.UseVisualStyleBackColor = true;
            PreviousPageBtn.Click += PreviousPageBtn_Click_1;
            // 
            // NextPageBtn
            // 
            NextPageBtn.Location = new Point(568, 652);
            NextPageBtn.Name = "NextPageBtn";
            NextPageBtn.Size = new Size(112, 34);
            NextPageBtn.TabIndex = 10;
            NextPageBtn.Text = ">";
            NextPageBtn.UseVisualStyleBackColor = true;
            NextPageBtn.Click += NextPageBtn_Click_1;
            // 
            // LastPageBtn
            // 
            LastPageBtn.Location = new Point(723, 652);
            LastPageBtn.Name = "LastPageBtn";
            LastPageBtn.Size = new Size(112, 34);
            LastPageBtn.TabIndex = 9;
            LastPageBtn.UseVisualStyleBackColor = true;
            LastPageBtn.Click += LastPageBtn_Click_1;
            // 
            // FirstPageBtn
            // 
            FirstPageBtn.Location = new Point(128, 652);
            FirstPageBtn.Name = "FirstPageBtn";
            FirstPageBtn.Size = new Size(112, 34);
            FirstPageBtn.TabIndex = 8;
            FirstPageBtn.UseVisualStyleBackColor = true;
            FirstPageBtn.Click += FirstPageBtn_Click_1;
            // 
            // CategoriesDataGridView
            // 
            CategoriesDataGridView.AllowUserToAddRows = false;
            CategoriesDataGridView.AllowUserToDeleteRows = false;
            CategoriesDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CategoriesDataGridView.Location = new Point(128, 136);
            CategoriesDataGridView.Name = "CategoriesDataGridView";
            CategoriesDataGridView.ReadOnly = true;
            CategoriesDataGridView.RowHeadersWidth = 62;
            CategoriesDataGridView.Size = new Size(734, 432);
            CategoriesDataGridView.TabIndex = 7;
            // 
            // toolStrip2
            // 
            toolStrip2.ImageScalingSize = new Size(24, 24);
            toolStrip2.Items.AddRange(new ToolStripItem[] { NavbarHomePageBtn, NavbarCategoriesPageBtn, NavbarProductPageBtn });
            toolStrip2.Location = new Point(0, 34);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(1318, 34);
            toolStrip2.TabIndex = 14;
            toolStrip2.Text = "toolStrip2";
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
            // 
            // NavbarProductPageBtn
            // 
            NavbarProductPageBtn.DisplayStyle = ToolStripItemDisplayStyle.Text;
            NavbarProductPageBtn.Image = (Image)resources.GetObject("NavbarProductPageBtn.Image");
            NavbarProductPageBtn.ImageTransparentColor = Color.Magenta;
            NavbarProductPageBtn.Name = "NavbarProductPageBtn";
            NavbarProductPageBtn.Size = new Size(86, 29);
            NavbarProductPageBtn.Text = "Products";
            // 
            // IndexForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1318, 691);
            Controls.Add(toolStrip2);
            Controls.Add(CurrentPagIdBtn);
            Controls.Add(toolStrip1);
            Controls.Add(PreviousPageBtn);
            Controls.Add(NextPageBtn);
            Controls.Add(LastPageBtn);
            Controls.Add(FirstPageBtn);
            Controls.Add(CategoriesDataGridView);
            Name = "IndexForm";
            Text = "IndexForm";
            Load += IndexForm_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CategoriesDataGridView).EndInit();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CurrentPagIdBtn;
        private ToolStrip toolStrip1;
        private ToolStripButton NavbarCreateBtn;
        private ToolStripButton NavbarUpdateBtn;
        private ToolStripButton NavbarDeleteBtn;
        private Button PreviousPageBtn;
        private Button NextPageBtn;
        private Button LastPageBtn;
        private Button FirstPageBtn;
        private DataGridView CategoriesDataGridView;
        private ToolStrip toolStrip2;
        private ToolStripButton NavbarHomePageBtn;
        private ToolStripButton NavbarCategoriesPageBtn;
        private ToolStripButton NavbarProductPageBtn;
    }
}