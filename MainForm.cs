using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FileManager
{
    public partial class MainForm : Form
    {
        // Список всех файлов (основное хранилище)
        private List<FileRecord> files = new List<FileRecord>();

        public MainForm()
        {
            InitializeComponent();
            SetupGrid();
            LoadSampleData();
            RefreshGrid(files);
        }

        // ───────────────────────────── Настройка таблицы ─────────────────────────────
        private void SetupGrid()
        {
            dgvFiles.Columns.Clear();
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Имя файла", DataPropertyName = "FileName" });
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBits", HeaderText = "Размер (бит)", DataPropertyName = "SizeInBits" });
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBytes", HeaderText = "Байт", ReadOnly = true });
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKB", HeaderText = "КБ", ReadOnly = true });
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMB", HeaderText = "МБ", ReadOnly = true });
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAttr", HeaderText = "Атрибуты", DataPropertyName = "Attributes" });
            dgvFiles.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Дата создания", DataPropertyName = "CreatedAt" });
        }

        // ───────────────────────────── Тестовые данные ───────────────────────────────
        private void LoadSampleData()
        {
            files.Add(new FileRecord("document.docx", 8_388_608, "Чтение/Запись", new DateTime(2024, 3, 15, 10, 30, 0)));
            files.Add(new FileRecord("photo.jpg", 40_960_000, "Только чтение", new DateTime(2024, 1, 7, 8, 0, 0)));
            files.Add(new FileRecord("backup.zip", 524_288_000, "Системный", new DateTime(2023, 11, 1, 23, 59, 0)));
            files.Add(new FileRecord("readme.txt", 32_768, "Чтение/Запись", new DateTime(2024, 5, 20, 12, 0, 0)));
            files.Add(new FileRecord("installer.exe", 1_073_741_824, "Только чтение", new DateTime(2024, 2, 28, 16, 45, 0)));
        }

        // ───────────────────────────── Обновление таблицы ────────────────────────────
        private void RefreshGrid(List<FileRecord> source)
        {
            dgvFiles.Rows.Clear();
            foreach (var f in source)
            {
                int idx = dgvFiles.Rows.Add();
                var row = dgvFiles.Rows[idx];
                row.Cells["colName"].Value = f.FileName;
                row.Cells["colBits"].Value = f.SizeInBits;
                row.Cells["colBytes"].Value = f.GetSizeInBytes().ToString("F2");
                row.Cells["colKB"].Value = f.GetSizeInKilobytes().ToString("F4");
                row.Cells["colMB"].Value = f.GetSizeInMegabytes().ToString("F6");
                row.Cells["colAttr"].Value = f.Attributes;
                row.Cells["colDate"].Value = f.CreatedAt.ToString("dd.MM.yyyy HH:mm");
                row.Tag = f; // сохраняем ссылку на объект
            }
            txtInfo.Text = $"Записей в таблице: {source.Count}";
        }

        // ───────────────────────────── Добавление ────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string attr = txtAttr.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                ShowError("Введите имя файла.");
                return;
            }

            if (!long.TryParse(txtSize.Text.Trim(), out long bits) || bits <= 0)
            {
                ShowError("Введите корректный размер в битах (целое положительное число).");
                return;
            }

            if (string.IsNullOrEmpty(attr))
            {
                ShowError("Введите атрибуты файла.");
                return;
            }

            var record = new FileRecord(name, bits, attr, dtpDate.Value);
            files.Add(record);
            RefreshGrid(files);

            // Очистка полей
            txtName.Clear();
            txtSize.Clear();
            txtAttr.Clear();
            dtpDate.Value = DateTime.Now;

            ShowInfo($"Файл «{name}» успешно добавлен.");
        }

        // ───────────────────────────── Удаление ──────────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFiles.SelectedRows.Count == 0)
            {
                ShowError("Выберите строку для удаления.");
                return;
            }

            var row = dgvFiles.SelectedRows[0];
            var record = row.Tag as FileRecord;
            if (record == null) return;

            var confirm = MessageBox.Show(
                $"Удалить файл «{record.FileName}»?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                files.Remove(record);
                RefreshGrid(files);
                ShowInfo($"Файл «{record.FileName}» удалён.");
            }
        }

        // ───────────────────────────── Информация ────────────────────────────────────
        private void btnInfo_Click(object sender, EventArgs e)
        {
            if (dgvFiles.SelectedRows.Count == 0)
            {
                ShowError("Выберите файл для просмотра информации.");
                return;
            }

            var record = dgvFiles.SelectedRows[0].Tag as FileRecord;
            if (record == null) return;

            txtInfo.Text = record.GetInfo();
        }

        // ───────────────────────────── Поиск ─────────────────────────────────────────
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(query))
            {
                ShowError("Введите строку для поиска.");
                return;
            }

            List<FileRecord> result;

            switch (cmbSearchField.SelectedIndex)
            {
                case 0: // Имя файла
                    result = files.Where(f => f.FileName.ToLower().Contains(query)).ToList();
                    break;
                case 1: // Атрибуты
                    result = files.Where(f => f.Attributes.ToLower().Contains(query)).ToList();
                    break;
                default:
                    result = files;
                    break;
            }

            RefreshGrid(result);
            ShowInfo($"Найдено записей: {result.Count} (по полю «{cmbSearchField.Text}», запрос: «{txtSearch.Text}»)");
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshGrid(files);
            ShowInfo($"Показаны все записи: {files.Count}");
        }

        // ───────────────────────────── Сортировка ────────────────────────────────────
        private void btnSortAsc_Click(object sender, EventArgs e) => Sort(ascending: true);
        private void btnSortDesc_Click(object sender, EventArgs e) => Sort(ascending: false);

        private void Sort(bool ascending)
        {
            List<FileRecord> sorted;
            switch (cmbSortField.SelectedIndex)
            {
                case 0: sorted = ascending ? files.OrderBy(f => f.FileName).ToList() : files.OrderByDescending(f => f.FileName).ToList(); break;
                case 1: sorted = ascending ? files.OrderBy(f => f.SizeInBits).ToList() : files.OrderByDescending(f => f.SizeInBits).ToList(); break;
                case 2: sorted = ascending ? files.OrderBy(f => f.Attributes).ToList() : files.OrderByDescending(f => f.Attributes).ToList(); break;
                case 3: sorted = ascending ? files.OrderBy(f => f.CreatedAt).ToList() : files.OrderByDescending(f => f.CreatedAt).ToList(); break;
                default: sorted = files; break;
            }

            string dir = ascending ? "↑ по возрастанию" : "↓ по убыванию";
            RefreshGrid(sorted);
            ShowInfo($"Сортировка {dir} по полю «{cmbSortField.Text}»");
        }

        // ───────────────────────────── Вспомогательные ───────────────────────────────
        private void ShowError(string msg)
        {
            txtInfo.ForeColor = Color.DarkRed;
            txtInfo.Text = "⚠ " + msg;
        }

        private void ShowInfo(string msg)
        {
            txtInfo.ForeColor = Color.DarkSlateGray;
            txtInfo.Text = msg;
        }
    }
}
