using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class AddSV : Form
    {
        public SinhVien sinhvien {  get;private set; }
        public AddSV()
        {
            InitializeComponent();
        }

        private void AddSV_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void ErrorBox()
        {
            MessageBox.Show("Lỗi input không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboBoxKhoa.Text) || String.IsNullOrEmpty(txtHoTen.Text)
                || String.IsNullOrEmpty(txtMaSo.Text)) 
            {
                ErrorBox();
                return;
            }
            if(!float.TryParse(txtDiem.Text, out float diem))
            {
                ErrorBox();
                return;
            }
            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải trong khoảng 0 - 10");
                return;
            }
            sinhvien = new SinhVien();
            sinhvien.MSSV = txtMaSo.Text;
            sinhvien.HoTen = txtHoTen.Text;
            sinhvien.Diem = diem;
            sinhvien.Khoa = comboBoxKhoa.Text;
            MessageBox.Show("Oke");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
