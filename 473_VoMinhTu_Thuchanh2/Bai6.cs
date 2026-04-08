using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh2
{
    public partial class Bai6 : Form
    {
        public Bai6()
        {
            InitializeComponent();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTen.Text)) 
            {
                MessageBox.Show("Không được để trống họ tên!");
                return;
            }
            if(!Double.TryParse(txtHeight.Text,out Double height))
            {
                MessageBox.Show("Chiều cao phải là số > 0");
                return;
            }
            if(!Double.TryParse(txtWeight.Text,out Double weight))
            {
                MessageBox.Show("Cân nặng phải là số > 0");
                return;
            }
            int N;
            if (radNam.Checked)
            {
                N = 4;
            }
            else if(radNu.Checked)
            {
                N = 2;
            }
            else
            {
                MessageBox.Show("Chọn giới tính!");
                return;
            }
            Double res = height - 100 - (height - 150)/N;
            string cnt;
            if(weight < res)
            {
                cnt = "Bạn đang bị thiếu cân";
            }else if(weight > res)
            {
                cnt= "Bạn đang bị thừa cân"; ;
            }
            else
            {
                cnt= "Bạn có cân nặng chuẩn";
            }
            txtKetQua.Text =
                txtTen.Text + " có cân năng lý tưởng là: " + res.ToString()
                + Environment.NewLine + cnt;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtTen.Clear();
            txtHeight.Clear();
            txtWeight.Clear();
            txtKetQua.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có muốn thoát không?", "thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
