namespace CRS_Practice
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvClients = new DataGridView();
            btnShowAll = new Button();
            rbSorted = new RadioButton();
            rbUnsorted = new RadioButton();
            txtSearch = new TextBox();
            cmbFilter = new ComboBox();
            btnSearch = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            SuspendLayout();
            // 
            // dgvClients
            // 
            dgvClients.AllowUserToAddRows = false;
            dgvClients.AllowUserToDeleteRows = false;
            dgvClients.AllowUserToResizeColumns = false;
            dgvClients.AllowUserToResizeRows = false;
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClients.BackgroundColor = Color.AntiqueWhite;
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Location = new Point(45, 133);
            dgvClients.Name = "dgvClients";
            dgvClients.ReadOnly = true;
            dgvClients.RowHeadersVisible = false;
            dgvClients.RowHeadersWidth = 62;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.Size = new Size(1263, 488);
            dgvClients.TabIndex = 0;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(996, 12);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(131, 45);
            btnShowAll.TabIndex = 1;
            btnShowAll.Text = "Show All Clients";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // rbSorted
            // 
            rbSorted.AutoSize = true;
            rbSorted.Location = new Point(996, 98);
            rbSorted.Name = "rbSorted";
            rbSorted.Size = new Size(164, 29);
            rbSorted.TabIndex = 2;
            rbSorted.Text = "Sorted by name";
            rbSorted.UseVisualStyleBackColor = true;
            rbSorted.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // rbUnsorted
            // 
            rbUnsorted.AutoSize = true;
            rbUnsorted.Checked = true;
            rbUnsorted.Location = new Point(996, 63);
            rbUnsorted.Name = "rbUnsorted";
            rbUnsorted.Size = new Size(113, 29);
            rbUnsorted.TabIndex = 3;
            rbUnsorted.TabStop = true;
            rbUnsorted.Text = "As stored";
            rbUnsorted.UseVisualStyleBackColor = true;
            rbUnsorted.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(144, 82);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(215, 31);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Name", "ID", "Category" });
            cmbFilter.Location = new Point(392, 82);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(358, 33);
            cmbFilter.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(788, 85);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tw Cen MT", 8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.ForeColor = SystemColors.InfoText;
            label1.Location = new Point(421, 54);
            label1.Name = "label1";
            label1.Size = new Size(232, 19);
            label1.TabIndex = 7;
            label1.Text = "Search by (Name, ID or Category):";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tw Cen MT", 8F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(158, 54);
            label2.Name = "label2";
            label2.Size = new Size(153, 19);
            label2.TabIndex = 8;
            label2.Text = "Type your search here:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1751, 677);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(cmbFilter);
            Controls.Add(txtSearch);
            Controls.Add(rbUnsorted);
            Controls.Add(rbSorted);
            Controls.Add(btnShowAll);
            Controls.Add(dgvClients);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Client Registration System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClients;
        private Button btnShowAll;
        private RadioButton rbSorted;
        private RadioButton rbUnsorted;
        private TextBox txtSearch;
        private ComboBox cmbFilter;
        private Button btnSearch;
        private Label label1;
        private Label label2;
    }
}
