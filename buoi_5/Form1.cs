using System;
using System.Drawing;
using System.Drawing.Text;   // lấy danh sách font hệ thống
using System.IO;            // làm việc với file
using System.Windows.Forms;

namespace buoi_5
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";   // đường dẫn file hiện tại
        private bool isNewDocument = true;     // true nếu là văn bản mới

        public Form1()
        {
            InitializeComponent();
        }

        // ================== HÀM TIỆN ÍCH ==================

        // nạp danh sách font vào combobox
        private void LoadFontsToComboBox()
        {
            cmbFonts.Items.Clear();
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily f in fonts.Families)
            {
                cmbFonts.Items.Add(f.Name);
            }
        }

        // nạp danh sách size vào combobox
        private void LoadSizesToComboBox()
        {
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            cmbSize.Items.Clear();
            foreach (int s in sizes)
            {
                cmbSize.Items.Add(s.ToString());
            }
        }

        // đặt font mặc định Tahoma 14
        private void SetDefaultFont()
        {
            string defaultFontName = "Tahoma";
            float defaultSize = 14f;

            richText.Font = new Font(defaultFontName, defaultSize);

            if (cmbFonts.Items.Contains(defaultFontName))
                cmbFonts.SelectedItem = defaultFontName;
            else
                cmbFonts.Text = defaultFontName;

            cmbSize.SelectedItem = defaultSize.ToString();

            btnBold.Checked = false;
            btnItalic.Checked = false;
            btnUnderline.Checked = false;

            currentFilePath = "";
            isNewDocument = true;
        }

        // tạo văn bản mới
        private void NewDocument()
        {
            richText.Clear();
            SetDefaultFont();
        }

        // mở tập tin
        private void OpenDocument()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Mở tập tin";
                ofd.Filter = "Rich Text (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(ofd.FileName).ToLower();
                    if (ext == ".rtf")
                    {
                        richText.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        richText.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
                    }

                    currentFilePath = ofd.FileName;
                    isNewDocument = false;
                }
            }
        }

        // lưu nội dung văn bản
        private void SaveDocument()
        {
            if (isNewDocument || string.IsNullOrEmpty(currentFilePath))
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Lưu văn bản";
                    sfd.Filter = "Rich Text Format (*.rtf)|*.rtf";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        richText.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                        currentFilePath = sfd.FileName;
                        isNewDocument = false;

                        MessageBox.Show("Lưu văn bản thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                richText.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // cập nhật style B/I/U theo trạng thái 3 nút
        private void UpdateStyleFromButtons()
        {
            Font currentFont = richText.SelectionFont ?? richText.Font;

            FontStyle style = FontStyle.Regular;
            if (btnBold.Checked) style |= FontStyle.Bold;
            if (btnItalic.Checked) style |= FontStyle.Italic;
            if (btnUnderline.Checked) style |= FontStyle.Underline;

            richText.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, style);
        }

        // đổi font family theo combo
        private void ApplyFontFromCombo()
        {
            string fontName = cmbFonts.Text;
            if (string.IsNullOrEmpty(fontName)) return;

            Font currentFont = richText.SelectionFont ?? richText.Font;
            FontStyle style = currentFont.Style;

            float size = currentFont.Size;
            if (float.TryParse(cmbSize.Text, out float s))
                size = s;

            richText.SelectionFont = new Font(fontName, size, style);
        }

        // đổi size theo combo
        private void ApplySizeFromCombo()
        {
            if (!float.TryParse(cmbSize.Text, out float size)) return;

            Font currentFont = richText.SelectionFont ?? richText.Font;
            FontStyle style = currentFont.Style;
            string fontName = currentFont.FontFamily.Name;

            richText.SelectionFont = new Font(fontName, size, style);
        }

        // ================== CÁC SỰ KIỆN ==================

        // Form load
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFontsToComboBox();
            LoadSizesToComboBox();
            SetDefaultFont();
        }

        // menu: Tạo văn bản mới
        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewDocument();
        }

        // menu: Mở tập tin
        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDocument();
        }

        // menu: Lưu nội dung văn bản
        private void mnuSave_Click(object sender, EventArgs e)
        {
            SaveDocument();
        }

        // menu: Thoát
        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // nút New trên ToolStrip
        private void btnNew_Click(object sender, EventArgs e)
        {
            NewDocument();
        }

        // menu Định dạng (FontDialog)
        private void mnuDinhDang_Click(object sender, EventArgs e)
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.ShowColor = true;
                fd.Font = richText.SelectionFont ?? richText.Font;
                fd.Color = richText.ForeColor;

                if (fd.ShowDialog() == DialogResult.OK)
                {
                    richText.SelectionFont = fd.Font;
                    richText.SelectionColor = fd.Color;
                }
            }
        }

        // nút Open trên ToolStrip
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenDocument();
        }

        // nút Save trên ToolStrip
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveDocument();
        }

        // combobox Fonts
        private void cmbFonts_Click(object sender, EventArgs e)
        {
            ApplyFontFromCombo();
            UpdateStyleFromButtons();
        }

        // combobox Size
        private void cmbSize_Click(object sender, EventArgs e)
        {
            ApplySizeFromCombo();
            UpdateStyleFromButtons();
        }

        // nút Bold
        private void btnBold_Click(object sender, EventArgs e)
        {
            UpdateStyleFromButtons();
        }

        // nút Italic
        private void btnItalic_Click(object sender, EventArgs e)
        {
            UpdateStyleFromButtons();
        }

        // nút Underline
        private void btnUnderline_Click(object sender, EventArgs e)
        {
            UpdateStyleFromButtons();
        }

        // RichTextBox TextChanged
        private void richText_TextChanged(object sender, EventArgs e)
        {
            // để trống cũng được
        }

        // ----- CẦU NỐI CHO SỰ KIỆN CŨ -----
        private void cmbFonts_Click_1(object sender, EventArgs e)
        {
            // Designer đang gọi cmbFonts_Click_1, mình chuyển tiếp về cmbFonts_Click
            cmbFonts_Click(sender, e);
        }

        private void cmbSize_Click_1(object sender, EventArgs e)
        {
            // Designer đang gọi cmbSize_Click_1, mình chuyển tiếp về cmbSize_Click
            cmbSize_Click(sender, e);
        }
    }
}
