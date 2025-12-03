//Form1.cs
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
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSach = new List<SinhVien>();
        public Form1()
        {
            InitializeComponent();
        }
        private void ThemMoi()
        {
            AddSV themMoi = new AddSV();
            if (themMoi.ShowDialog() == DialogResult.OK)
            {
                themMoi.sinhvien.STT = danhSach.Count + 1;
                danhSach.Add(themMoi.sinhvien);
                CapNhatGrid();
            }
        }
        private void CapNhatGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = danhSach;
        }

        private void toolStripButtonAdd_Click(object sender, EventArgs e)
        {
            ThemMoi();
        }

        private void toolStripLabelAdd_Click(object sender, EventArgs e)
        {
            ThemMoi();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns.Add("STT", "Số TT");
            dataGridView1.Columns["STT"].DataPropertyName = "STT";

            dataGridView1.Columns.Add("MaSV", "Mã Số SV");
            dataGridView1.Columns["MaSV"].DataPropertyName = "MSSV";

            dataGridView1.Columns.Add("TenSV", "Tên Sinh Viên");
            dataGridView1.Columns["TenSV"].DataPropertyName = "HoTen";

            dataGridView1.Columns.Add("Khoa", "Khoa");
            dataGridView1.Columns["Khoa"].DataPropertyName = "Khoa";

            dataGridView1.Columns.Add("DiemTB", "Điểm TB");
            dataGridView1.Columns["DiemTB"].DataPropertyName = "Diem";
        }

        private void toolStripTextBoxTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = toolStripTextBoxTimKiem.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = danhSach;
                return;
            }

            var ketQua = danhSach
                .Where(sv => sv.HoTen != null &&
                             sv.HoTen.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = ketQua;
        }
    }
}
