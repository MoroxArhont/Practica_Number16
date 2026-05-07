namespace FileManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            lblTitle = new System.Windows.Forms.Label();
            dgvFiles = new System.Windows.Forms.DataGridView();
            grpAdd = new System.Windows.Forms.GroupBox();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblSize = new System.Windows.Forms.Label();
            txtSize = new System.Windows.Forms.TextBox();
            lblAttr = new System.Windows.Forms.Label();
            txtAttr = new System.Windows.Forms.TextBox();
            lblDate = new System.Windows.Forms.Label();
            dtpDate = new System.Windows.Forms.DateTimePicker();
            btnAdd = new System.Windows.Forms.Button();
            grpActions = new System.Windows.Forms.GroupBox();
            btnDelete = new System.Windows.Forms.Button();
            btnInfo = new System.Windows.Forms.Button();
            grpSearch = new System.Windows.Forms.GroupBox();
            lblSearchBy = new System.Windows.Forms.Label();
            cmbSearchField = new System.Windows.Forms.ComboBox();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            btnShowAll = new System.Windows.Forms.Button();
            grpSort = new System.Windows.Forms.GroupBox();
            lblSortBy = new System.Windows.Forms.Label();
            cmbSortField = new System.Windows.Forms.ComboBox();
            btnSortAsc = new System.Windows.Forms.Button();
            btnSortDesc = new System.Windows.Forms.Button();
            txtInfo = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            grpAdd.SuspendLayout();
            grpActions.SuspendLayout();
            grpSearch.SuspendLayout();
            grpSort.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = System.Drawing.Color.FromArgb(33, 115, 180);
            lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(796, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Файловый менеджер";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvFiles
            // 
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvFiles.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvFiles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvFiles.EnableHeadersVisualStyles = false;
            dgvFiles.Location = new System.Drawing.Point(12, 50);
            dgvFiles.MultiSelect = false;
            dgvFiles.Name = "dgvFiles";
            dgvFiles.ReadOnly = true;
            dgvFiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.Size = new System.Drawing.Size(770, 200);
            dgvFiles.TabIndex = 1;
            // 
            // grpAdd
            // 
            grpAdd.Controls.Add(lblName);
            grpAdd.Controls.Add(txtName);
            grpAdd.Controls.Add(lblSize);
            grpAdd.Controls.Add(txtSize);
            grpAdd.Controls.Add(lblAttr);
            grpAdd.Controls.Add(txtAttr);
            grpAdd.Controls.Add(lblDate);
            grpAdd.Controls.Add(dtpDate);
            grpAdd.Controls.Add(btnAdd);
            grpAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            grpAdd.Location = new System.Drawing.Point(12, 260);
            grpAdd.Name = "grpAdd";
            grpAdd.Size = new System.Drawing.Size(520, 125);
            grpAdd.TabIndex = 2;
            grpAdd.TabStop = false;
            grpAdd.Text = "Добавить файл";
            // 
            // lblName
            // 
            lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblName.Location = new System.Drawing.Point(10, 25);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(85, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Имя файла:";
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(100, 22);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(180, 23);
            txtName.TabIndex = 1;
            // 
            // lblSize
            // 
            lblSize.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSize.Location = new System.Drawing.Point(10, 55);
            lblSize.Name = "lblSize";
            lblSize.Size = new System.Drawing.Size(85, 20);
            lblSize.TabIndex = 2;
            lblSize.Text = "Размер (бит):";
            // 
            // txtSize
            // 
            txtSize.Location = new System.Drawing.Point(100, 52);
            txtSize.Name = "txtSize";
            txtSize.Size = new System.Drawing.Size(180, 23);
            txtSize.TabIndex = 3;
            // 
            // lblAttr
            // 
            lblAttr.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblAttr.Location = new System.Drawing.Point(295, 25);
            lblAttr.Name = "lblAttr";
            lblAttr.Size = new System.Drawing.Size(70, 20);
            lblAttr.TabIndex = 4;
            lblAttr.Text = "Атрибуты:";
            // 
            // txtAttr
            // 
            txtAttr.Location = new System.Drawing.Point(370, 22);
            txtAttr.Name = "txtAttr";
            txtAttr.Size = new System.Drawing.Size(130, 23);
            txtAttr.TabIndex = 5;
            // 
            // lblDate
            // 
            lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblDate.Location = new System.Drawing.Point(295, 55);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(70, 20);
            lblDate.TabIndex = 6;
            lblDate.Text = "Дата созд.:";
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDate.Location = new System.Drawing.Point(370, 52);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new System.Drawing.Size(130, 23);
            dtpDate.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(40, 160, 80);
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(200, 88);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(110, 28);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "➕ Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // grpActions
            // 
            grpActions.Controls.Add(btnDelete);
            grpActions.Controls.Add(btnInfo);
            grpActions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            grpActions.Location = new System.Drawing.Point(545, 260);
            grpActions.Name = "grpActions";
            grpActions.Size = new System.Drawing.Size(237, 125);
            grpActions.TabIndex = 3;
            grpActions.TabStop = false;
            grpActions.Text = "Действия";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location = new System.Drawing.Point(15, 25);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(200, 35);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "🗑 Удалить выбранный";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnInfo
            // 
            btnInfo.BackColor = System.Drawing.Color.FromArgb(33, 115, 180);
            btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            btnInfo.ForeColor = System.Drawing.Color.White;
            btnInfo.Location = new System.Drawing.Point(15, 70);
            btnInfo.Name = "btnInfo";
            btnInfo.Size = new System.Drawing.Size(200, 35);
            btnInfo.TabIndex = 1;
            btnInfo.Text = "ℹ Информация о файле";
            btnInfo.UseVisualStyleBackColor = false;
            btnInfo.Click += btnInfo_Click;
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(lblSearchBy);
            grpSearch.Controls.Add(cmbSearchField);
            grpSearch.Controls.Add(txtSearch);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(btnShowAll);
            grpSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            grpSearch.Location = new System.Drawing.Point(12, 395);
            grpSearch.Name = "grpSearch";
            grpSearch.Size = new System.Drawing.Size(520, 70);
            grpSearch.TabIndex = 4;
            grpSearch.TabStop = false;
            grpSearch.Text = "Поиск";
            // 
            // lblSearchBy
            // 
            lblSearchBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSearchBy.Location = new System.Drawing.Point(10, 28);
            lblSearchBy.Name = "lblSearchBy";
            lblSearchBy.Size = new System.Drawing.Size(50, 20);
            lblSearchBy.TabIndex = 0;
            lblSearchBy.Text = "Поле:";
            // 
            // cmbSearchField
            // 
            cmbSearchField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSearchField.Items.AddRange(new object[] { "Имя файла", "Атрибуты" });
            cmbSearchField.Location = new System.Drawing.Point(65, 25);
            cmbSearchField.Name = "cmbSearchField";
            cmbSearchField.Size = new System.Drawing.Size(120, 23);
            cmbSearchField.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(200, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Введите значение...";
            txtSearch.Size = new System.Drawing.Size(155, 23);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = System.Drawing.Color.FromArgb(33, 115, 180);
            btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(365, 24);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(70, 26);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "🔍 Найти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
            btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnShowAll.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            btnShowAll.ForeColor = System.Drawing.Color.White;
            btnShowAll.Location = new System.Drawing.Point(443, 24);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(65, 26);
            btnShowAll.TabIndex = 4;
            btnShowAll.Text = "Все";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // grpSort
            // 
            grpSort.Controls.Add(lblSortBy);
            grpSort.Controls.Add(cmbSortField);
            grpSort.Controls.Add(btnSortAsc);
            grpSort.Controls.Add(btnSortDesc);
            grpSort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            grpSort.Location = new System.Drawing.Point(545, 395);
            grpSort.Name = "grpSort";
            grpSort.Size = new System.Drawing.Size(237, 70);
            grpSort.TabIndex = 5;
            grpSort.TabStop = false;
            grpSort.Text = "Сортировка";
            // 
            // lblSortBy
            // 
            lblSortBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSortBy.Location = new System.Drawing.Point(10, 28);
            lblSortBy.Name = "lblSortBy";
            lblSortBy.Size = new System.Drawing.Size(40, 20);
            lblSortBy.TabIndex = 0;
            lblSortBy.Text = "По:";
            // 
            // cmbSortField
            // 
            cmbSortField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSortField.Items.AddRange(new object[] { "Имя", "Размер", "Атрибуты", "Дата" });
            cmbSortField.Location = new System.Drawing.Point(40, 25);
            cmbSortField.Name = "cmbSortField";
            cmbSortField.Size = new System.Drawing.Size(110, 23);
            cmbSortField.TabIndex = 1;
            // 
            // btnSortAsc
            // 
            btnSortAsc.BackColor = System.Drawing.Color.FromArgb(33, 115, 180);
            btnSortAsc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSortAsc.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnSortAsc.ForeColor = System.Drawing.Color.White;
            btnSortAsc.Location = new System.Drawing.Point(158, 24);
            btnSortAsc.Name = "btnSortAsc";
            btnSortAsc.Size = new System.Drawing.Size(30, 26);
            btnSortAsc.TabIndex = 2;
            btnSortAsc.Text = "↑";
            btnSortAsc.UseVisualStyleBackColor = false;
            btnSortAsc.Click += btnSortAsc_Click;
            // 
            // btnSortDesc
            // 
            btnSortDesc.BackColor = System.Drawing.Color.FromArgb(33, 115, 180);
            btnSortDesc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSortDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnSortDesc.ForeColor = System.Drawing.Color.White;
            btnSortDesc.Location = new System.Drawing.Point(195, 24);
            btnSortDesc.Name = "btnSortDesc";
            btnSortDesc.Size = new System.Drawing.Size(30, 26);
            btnSortDesc.TabIndex = 3;
            btnSortDesc.Text = "↓";
            btnSortDesc.UseVisualStyleBackColor = false;
            btnSortDesc.Click += btnSortDesc_Click;
            // 
            // txtInfo
            // 
            txtInfo.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            txtInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtInfo.Font = new System.Drawing.Font("Consolas", 9.5F);
            txtInfo.Location = new System.Drawing.Point(12, 475);
            txtInfo.Name = "txtInfo";
            txtInfo.ReadOnly = true;
            txtInfo.Size = new System.Drawing.Size(770, 130);
            txtInfo.TabIndex = 6;
            txtInfo.Text = "";
            // 
            // MainForm
            // 
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(796, 621);
            Controls.Add(lblTitle);
            Controls.Add(dgvFiles);
            Controls.Add(grpAdd);
            Controls.Add(grpActions);
            Controls.Add(grpSearch);
            Controls.Add(grpSort);
            Controls.Add(txtInfo);
            Font = new System.Drawing.Font("Segoe UI", 9F);
            MinimumSize = new System.Drawing.Size(812, 660);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Файловый менеджер";
            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            grpAdd.ResumeLayout(false);
            grpAdd.PerformLayout();
            grpActions.ResumeLayout(false);
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            grpSort.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Label lblAttr;
        private System.Windows.Forms.TextBox txtAttr;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnInfo;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.ComboBox cmbSearchField;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.GroupBox grpSort;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cmbSortField;
        private System.Windows.Forms.Button btnSortAsc;
        private System.Windows.Forms.Button btnSortDesc;
        private System.Windows.Forms.RichTextBox txtInfo;
    }
}
