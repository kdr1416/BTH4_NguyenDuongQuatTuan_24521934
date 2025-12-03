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

namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string SelectPath()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    return dialog.SelectedPath;
                }
                return null;
            }
        }

        private void btnSource_Click(object sender, EventArgs e)
        {
            txtSource.Text = SelectPath();
        }

        private void btnDes_Click(object sender, EventArgs e)
        {
            txtDes.Text = SelectPath();
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            string source = txtSource.Text;
            string dest = txtDes.Text;

            if (!Directory.Exists(source))
            {
                MessageBox.Show("Thư mục nguồn không tồn tại!");
                return;
            }
            //Tạo thư mục nếu không tồn tại
            Directory.CreateDirectory(dest);

            string[] files = Directory.GetFiles(source);

            progressBar1.Minimum = 0;
            progressBar1.Maximum = files.Length;
            progressBar1.Value = 0;

            lbStatus.Text = "Đang sao chép...";

            try
            {
                int i = 0;
                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(dest, fileName);

                    File.Copy(file, destFile, true);

                    i++;
                    progressBar1.Value = i;
                    lbStatus.Text = "Đang sao chép: " + fileName;
                }

                lbStatus.Text = "Hoàn tất sao chép!";
                MessageBox.Show("Đã sao chép xong " + files.Length + " file.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sao chép: " + ex.Message);
            }
        }
    }
}
