using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Cần thiết cho việc xử lý file

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        // Biến lưu đường dẫn file hiện tại. Null nếu là văn bản mới.
        private string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();
        }

        // =======================================================
        // # 1. Khởi tạo Form (Form_Load)
        // =======================================================
        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Tạo dữ liệu cho ComboBox Font (Giả sử tên control là cboFont)
            foreach (FontFamily font in FontFamily.Families)
            {
                cboFont.Items.Add(font.Name);
            }

            // 2. Tạo dữ liệu cho ComboBox Size (Giả sử tên control là cboSize)
            string[] fontSizes = { "8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72" };
            cboSize.Items.AddRange(fontSizes);

            // 3. Tạo giá trị mặc định ban đầu là Font Tahoma, Size 14.
            cboFont.SelectedItem = "Tahoma";
            cboSize.SelectedItem = "14";

            // Áp dụng Font mặc định cho RichTextBox (Giả sử tên control là richTextBox1)
            richTextBox1.Font = new Font("Tahoma", 14, FontStyle.Regular);
        }

        // =======================================================
        // # 2. Chức năng Hệ Thống (Menu và ToolStrip)
        // =======================================================

        // Tạo văn bản mới (newToolStripMenuItem_Click hoặc tsbNew_Click)
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            // Tạo lại các giá trị mặc định
            cboFont.SelectedItem = "Tahoma";
            cboSize.SelectedItem = "14";
            richTextBox1.Font = new Font("Tahoma", 14, FontStyle.Regular);

            currentFilePath = null;
        }

        // Mở tập tin (openToolStripMenuItem_Click hoặc tsbOpen_Click)
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog();

            openDlg.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";
            openDlg.Title = "Chọn tập tin văn bản để mở";

            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openDlg.FileName;

                if (currentFilePath.ToLower().EndsWith(".rtf"))
                {
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                }
                else
                {
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                }

                // Cập nhật ComboBox
                cboFont.SelectedItem = richTextBox1.Font.Name;
                cboSize.SelectedItem = richTextBox1.Font.Size.ToString();
            }
        }

        // Lưu nội dung văn bản (saveToolStripMenuItem_Click hoặc tsbSave_Click)
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Trường hợp 2: Đã có đường dẫn (Lưu đè)
            if (currentFilePath != null)
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            // Trường hợp 1: Chưa có đường dẫn (Mở SaveFileDialog)
            else
            {
                SaveFileDialog saveDlg = new SaveFileDialog();
                saveDlg.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveDlg.Title = "Lưu tập tin văn bản";
                saveDlg.DefaultExt = "rtf";

                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveDlg.FileName;
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Thoát chương trình (exitToolStripMenuItem_Click)
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =======================================================
        // # 3. Chức năng Định dạng (Bold, Italic, Underline)
        // =======================================================

        // Hàm chung để chuyển đổi trạng thái Font
        private void ToggleFontStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont == null)
                return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle = currentFont.Style;

            // Sử dụng phép toán bitwise để bật/tắt Style
            if (currentFont.Style.HasFlag(style))
            {
                // Loại bỏ style (tắt)
                newStyle &= ~style;
            }
            else
            {
                // Thêm style (bật)
                newStyle |= style;
            }

            // Áp dụng Font mới cho vùng đang chọn
            richTextBox1.SelectionFont = new Font(currentFont, newStyle);

            // Cập nhật trạng thái hiển thị của nút (Giả sử tên nút là tsbBold, tsbItalic, tsbUnderline)
            if (style == FontStyle.Bold) tsbBold.Checked = newStyle.HasFlag(FontStyle.Bold);
            if (style == FontStyle.Italic) tsbItalic.Checked = newStyle.HasFlag(FontStyle.Italic);
            if (style == FontStyle.Underline) tsbUnderline.Checked = newStyle.HasFlag(FontStyle.Underline);
        }

        // In đậm (tsbBold_Click)
        private void tsbBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        // In Nghiêng (tsbItalic_Click)
        private void tsbItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        // Gạch dưới (tsbUnderline_Click)
        private void tsbUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        // =======================================================
        // # 4. Chức năng Đổi Font và Size (ComboBox SelectedIndexChanged)
        // =======================================================

        private void cboFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont == null) return;

            // Lấy kích thước và kiểu Font hiện tại để giữ nguyên
            float currentSize = richTextBox1.SelectionFont.Size;
            FontStyle currentStyle = richTextBox1.SelectionFont.Style;

            // Áp dụng Font chữ mới, giữ nguyên kích thước và kiểu
            richTextBox1.SelectionFont = new Font(cboFont.SelectedItem.ToString(),
                                                    currentSize,
                                                    currentStyle);
        }

        private void cboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont == null) return;

            // Lấy tên và kiểu Font hiện tại để giữ nguyên
            string currentFontName = richTextBox1.SelectionFont.Name;
            FontStyle currentStyle = richTextBox1.SelectionFont.Style;

            // Áp dụng kích thước mới, giữ nguyên tên và kiểu Font
            richTextBox1.SelectionFont = new Font(currentFontName,
                                                    float.Parse(cboSize.SelectedItem.ToString()),
                                                    currentStyle);
        }
    }
}