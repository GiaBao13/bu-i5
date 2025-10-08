using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi5
{
    public partial class Form1 : Form
    {
        string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();
        }
        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.ForeColor = fontDlg.Color;
                richTextBox1.Font = fontDlg.Font;
            }
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn lưu nội dung hiện tại trước khi tạo mới không?",
                "Xác nhận",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
                return;

            if (result == DialogResult.Yes)
                SaveFile();

            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14);
            richTextBox1.ForeColor = Color.Black;

            this.Text = "Untitled";

            currentFilePath = null;
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {
            if (toolStripComboBox2.Items.Count == 0)
            {
                int[] sizes = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
                foreach (int s in sizes)
                    toolStripComboBox2.Items.Add(s.ToString());
                toolStripComboBox2.SelectedItem = "14";
            }
        }
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void SaveFile()
        {
            try
            {
                if (string.IsNullOrEmpty(currentFilePath))
                {
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "Rich Text Format (*.rtf)|*.rtf|Text File (*.txt)|*.txt";
                        sfd.DefaultExt = "rtf";

                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            currentFilePath = sfd.FileName;
                        }
                        else
                        {
                            return; 
                        }
                    }
                }

                string ext = System.IO.Path.GetExtension(currentFilePath).ToLower();

                if (ext == ".rtf")
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);

                MessageBox.Show("Đã lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tệp: " + ex.Message);
            }
        }
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Rich Text Format (*.rtf)|*.rtf|Text File (*.txt)|*.txt|All files (*.*)|*.*";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string ext = System.IO.Path.GetExtension(ofd.FileName).ToLower();

                        if (ext == ".rtf")
                            richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                        else
                            richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);

                        currentFilePath = ofd.FileName;
                        this.Text = System.IO.Path.GetFileName(currentFilePath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở tệp: " + ex.Message);
            }
        }
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }
        private void ToggleFontStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont == null)
                return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
                newStyle = currentFont.Style & ~style; 
            else
                newStyle = currentFont.Style | style; 

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }
    }
}
