using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace PackingListApp
{
    public partial class Form1 : Form
    {
        // نموذج كتاب (اسم + مؤلف)
        public class Book
        {
            public string Title
            {
                get; set;
            }
            public string Author
            {
                get; set;
            }
        }

        // قائمة الكتب
        private List<Book> books = new List<Book>
        {
            new Book { Title = "الفوائد", Author = "ابن قيم الجوزية" }
        };

        // ListBox لعرض الاقتراحات
        private ListBox suggestionListBox;

        public Form1()
        {
            InitializeComponent();
            SetupSuggestionListBox();
            SetupDataGridView();
        }

        // إعداد ListBox للاقتراحات
        private void SetupSuggestionListBox()
        {
            suggestionListBox = new ListBox
            {
                Visible = false,
                Height = 100,
                Width = txtBook.Width
            };

            suggestionListBox.Click += SuggestionListBox_Click;
            suggestionListBox.MouseDoubleClick += SuggestionListBox_Click;

            this.Controls.Add(suggestionListBox);
            suggestionListBox.BringToFront();

            txtBook.TextChanged += TxtBook_TextChanged;
            txtBook.KeyDown += TxtBook_KeyDown;
            txtBook.LostFocus += TxtBook_LostFocus;
        }

        // دالة لتوحيد النصوص (تجاهل همزات وأحرف خاصة)
        private string NormalizeText(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";
            return input
                .Replace("أ", "ا")
                .Replace("إ", "ا")
                .Replace("آ", "ا")
                .Replace("ى", "ي")
                .Replace("ئ", "ي")
                .Replace("ؤ", "و")
                .Replace("ء", "")
                .Replace("ة", "ه")
                .ToLower();
        }

        // تحديث قائمة الاقتراحات عند الكتابة
        private void TxtBook_TextChanged(object sender, EventArgs e)
        {
            string input = txtBook.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                suggestionListBox.Visible = false;
                txtAuthor.Text = "";
                return;
            }

            string normalizedInput = NormalizeText(input);

            var matches = books
                .Where(b => b.Title != null && NormalizeText(b.Title).Contains(normalizedInput))
                .Take(20)
                .ToList();

            if (matches.Any())
            {
                suggestionListBox.Items.Clear();
                suggestionListBox.Items.AddRange(matches.Select(b => b.Title).ToArray());
                suggestionListBox.SelectedIndex = 0;

                // وضع ListBox أسفل TextBox
                suggestionListBox.Left = txtBook.Left;
                suggestionListBox.Top = txtBook.Bottom;
                suggestionListBox.Width = txtBook.Width;
                suggestionListBox.Visible = true;

                // تحديث المؤلف للصف الأول
                txtAuthor.Text = matches[0].Author;
            }
            else
            {
                suggestionListBox.Visible = false;
                txtAuthor.Text = "";
            }
        }

        // اختيار الاقتراح
        private void SelectSuggestion()
        {
            if (suggestionListBox.Visible && suggestionListBox.SelectedItem != null)
            {
                string selectedTitle = suggestionListBox.SelectedItem.ToString();
                var book = books.FirstOrDefault(b => b.Title == selectedTitle);
                if (book != null)
                {
                    txtBook.Text = book.Title;
                    txtAuthor.Text = book.Author;
                }
                suggestionListBox.Visible = false;
                txtBook.Focus();
                txtBook.SelectionStart = txtBook.Text.Length;
            }
        }

        // التعامل مع الضغط على المفاتيح في TextBox
        private void TxtBook_KeyDown(object sender, KeyEventArgs e)
        {
            if (suggestionListBox.Visible)
            {
                if (e.KeyCode == Keys.Down)
                {
                    if (suggestionListBox.SelectedIndex < suggestionListBox.Items.Count - 1)
                        suggestionListBox.SelectedIndex++;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Up)
                {
                    if (suggestionListBox.SelectedIndex > 0)
                        suggestionListBox.SelectedIndex--;
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Tab)
                {
                    SelectSuggestion();
                    e.Handled = true; // منع الانتقال الافتراضي عند Tab
                }
            }
        }

        // عند النقر أو النقر المزدوج على ListBox
        private void SuggestionListBox_Click(object sender, EventArgs e)
        {
            SelectSuggestion();
        }

        // عند فقدان التركيز على TextBox
        private void TxtBook_LostFocus(object sender, EventArgs e)
        {
            if (suggestionListBox.Visible && suggestionListBox.Items.Count > 0)
            {
                suggestionListBox.SelectedIndex = 0;
                SelectSuggestion();
            }
        }

        // إعداد DataGridView
        private void SetupDataGridView()
        {
            dgvBooks.Columns.Add("PackageNo", "رقم الطرد");
            dgvBooks.Columns.Add("BookTitle", "اسم الكتاب");
            dgvBooks.Columns.Add("Author", "المؤلف");
            dgvBooks.Columns.Add("Quantity", "الكمية");

            foreach (DataGridViewColumn col in dgvBooks.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.DefaultCellStyle.Padding = new Padding(10);
            }

            dgvBooks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Red;
            dgvBooks.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(dgvBooks.Font, System.Drawing.FontStyle.Bold);
            dgvBooks.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBooks.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
        }

        // زر الإضافة
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBook.Text) || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("من فضلك أدخل اسم الكتاب والكمية.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("الكمية يجب أن تكون رقمًا صحيحًا.");
                return;
            }

            dgvBooks.Rows.Add(
                txtPackageNo.Text,
                txtBook.Text,
                txtAuthor.Text,
                quantity
            );

            txtBook.Clear();
            txtAuthor.Clear();
            txtQuantity.Clear();
            txtBook.Focus();
        }

        private void LoadBooksFromExcel(string filePath)
        {
            books.Clear();

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheets.First();
                int row = 3;

                while (!worksheet.Cell(row, 2).IsEmpty())
                {
                    string title = worksheet.Cell(row, 2).GetValue<string>();
                    string author = worksheet.Cell(row, 4).GetValue<string>();

                    books.Add(new Book { Title = title, Author = author });
                    row++;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadBooksFromExcel(@"F:\برنامج كشف التعبئة\قائمة سطور البحث العلمي بالريال 26-8-2025.xlsx");
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvBooks.Rows.Count == 0)
            {
                MessageBox.Show("لم يتم إدخال أي كتب.");
                return;
            }

            string customerName = string.IsNullOrWhiteSpace(txtCustomer.Text) ? "عميل" : txtCustomer.Text;
            string today = DateTime.Now.ToString("d-M-yyyy");
            string suggestedFileName = $"كشف تعبئة {customerName} {today}.xlsx";

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "اختر مكان حفظ كشف التعبئة",
                FileName = suggestedFileName
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string templatePath = @"F:\برنامج كشف التعبئة\كشف التعبئة.xlsx";
            string savePath = saveFileDialog.FileName;

            using (var workbook = new XLWorkbook(templatePath))
            {
                var ws = workbook.Worksheets.First();
                ws.Cell("B1").Value = txtCustomer.Text;

                int startRow = 3;
                int currentRow = startRow;

                foreach (DataGridViewRow row in dgvBooks.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    ws.Cell(currentRow, 1).Value = row.Cells["PackageNo"].Value?.ToString();
                    ws.Cell(currentRow, 2).Value = row.Cells["BookTitle"].Value?.ToString();

                    if (int.TryParse(row.Cells["Quantity"].Value?.ToString(), out int quantity))
                        ws.Cell(currentRow, 3).Value = quantity;
                    else
                        ws.Cell(currentRow, 3).Value = 0;

                    ws.Cell(currentRow, 4).Value = row.Cells["Author"].Value?.ToString();
                    currentRow++;
                }

                ws.Cell(currentRow, 2).Value = "الإجمالي:";
                ws.Cell(currentRow, 3).FormulaA1 = $"SUM(C{startRow}:C{currentRow - 1})";

                workbook.SaveAs(savePath);
            }

            System.Diagnostics.Process.Start("explorer.exe", "/select," + savePath);
        }
    }
}
