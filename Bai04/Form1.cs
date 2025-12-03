using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai04
{
    public partial class Form1 : Form
    {
        string currentFilePath = null;
        public Form1()
        {
            InitializeComponent();
            openFileDialog1.Title = "Chọn file văn bản cần mở";
            openFileDialog1.Filter = "Rich Text (*.rtf)|*.rtf|Text file (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog1.Filter = openFileDialog1.Filter;
            LoadFontList();
            LoadFontSizeList();
        }

        
        //-------------------------CHỨC NĂNG HỆ THỐNG-------------------------------//

        private void OpenDocument()
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;
                string exe = Path.GetExtension(currentFilePath).ToLower();
                if(exe == "rtf")
                {
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                }else
                {
                    richTextBox1.Text = File.ReadAllText(currentFilePath);
                }
                this.Text = Path.GetFileName(currentFilePath);
            }
        }
        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                if (saveFileDialog1.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                currentFilePath = saveFileDialog1.FileName;
            }
            string exe = Path.GetExtension(currentFilePath).ToLower();
            if (exe == "rtf")
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
            }
            else
            {
                File.WriteAllText(currentFilePath, richTextBox1.Text);
            }
            this.Text = "Soạn thảo văn bản - " + Path.GetFileName(currentFilePath);
        }

        private void NewDocument()
        {
            richTextBox1.Clear();
            currentFilePath = String.Empty;
            this.Text = "Soạn thảo văn bản mới";
        }

        private void ApplyFontStyle(FontStyle style)
        {
            Font current = richTextBox1.SelectionFont ?? richTextBox1.Font;
            FontStyle newStyle = current.Style;

            if (current.Style.HasFlag(style))
            {
                // Đang có style này → bỏ nó đi
                newStyle &= ~style;
            }
            else
            {
                // Chưa có → thêm vào
                newStyle |= style;
            }

            Font newFont = new Font(current.FontFamily, current.Size, newStyle);

            if (richTextBox1.SelectionLength > 0)
                richTextBox1.SelectionFont = newFont;
            else
                richTextBox1.Font = newFont;
        }

        //Áp dụng định dạng font khi chọn font và size từ combobox
        private void ApplyFont(Font font)
        {
            if(richTextBox1.SelectionLength > 0)
            {
                richTextBox1.SelectionFont = font;
            }
            else
            {
                richTextBox1.Font = font;
            }
        }

        //Xác định font hiện tại cho comboboxFont
        private void LoadFontList()
        {
            toolStripComboBoxFont.Items.Clear();
            foreach (FontFamily font in System.Drawing.FontFamily.Families)
            {
                toolStripComboBoxFont.Items.Add(font.Name);
            }
            toolStripComboBoxFont.Text = richTextBox1.Font.FontFamily.Name;
        }
        //Xác định size hiện tại cho comboboxSize
        private void LoadFontSizeList()
        {
            toolStripComboBoxSize.Items.Clear();
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 28, 32 };
            foreach (int s in sizes)
                toolStripComboBoxSize.Items.Add(s.ToString());

            toolStripComboBoxSize.Text = ((int)richTextBox1.Font.Size).ToString();
        }
        //--------------------CHỨC NĂNG TRÊN CÁC CONTROL-------------------------//
        private void mnuNew_Click(object sender, EventArgs e)
        {
            NewDocument();
        }

        

        private void mnuOpen_Click(object sender, EventArgs e)
        {
            OpenDocument();
        }

        //Định dạng Font
        private void ToolScriptMenuFont_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                fontDialog1.Font = richTextBox1.SelectionFont;
            }
            else fontDialog1.Font = richTextBox1.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                //Nếu có vùng chọn thì đổi font vùng chọn, không thì đổi toàn bộ
                if (richTextBox1.SelectedText.Length > 0)
                {
                    richTextBox1.SelectionFont = fontDialog1.Font;
                }
                else richTextBox1.Font = fontDialog1.Font;
            }
            LoadFontList();
            LoadFontSizeList();
        }

        //Chọn font từ combobox
        private void toolStripComboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            string f = toolStripComboBoxFont.Text;
            float s = richTextBox1.SelectionFont != null ?
                richTextBox1.SelectionFont.Size :
                richTextBox1.Font.Size;
            ApplyFont(new Font(f, s));
        }
        //Chọn size từ combobox

        private void toolStripComboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            float s = float.Parse(toolStripComboBoxSize.Text);
            string f = richTextBox1.SelectionFont != null ?
                richTextBox1.SelectionFont.ToString() :
                richTextBox1.Font.ToString();
            ApplyFont(new Font(f, s));
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void imgBold_Click(object sender, EventArgs e)
        {
            ApplyFontStyle(FontStyle.Bold);
        }

        private void imgItalics_Click(object sender, EventArgs e)
        {
            ApplyFontStyle(FontStyle.Italic);
        }

        private void imgUnderlined_Click(object sender, EventArgs e)
        {
            ApplyFontStyle(FontStyle.Underline);
        }

        private void imgNew_Click(object sender, EventArgs e)
        {
            NewDocument();
        }

        private void imgSave_Click(object sender, EventArgs e)
        {
            SaveFile();
        }
    }
}
