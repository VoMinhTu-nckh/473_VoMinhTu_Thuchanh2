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
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }
        private void btnNhap_Click(object sender, EventArgs e)
        {
            txtThongTinKhachHang.Text=
                    "Khách Hàng : " + txtKhachHang.Text + Environment.NewLine
                    + "Ngày sinh : " + dateBirth.Text + Environment.NewLine
                    + "Địa chỉ : " + txtDiaChi.Text + Environment.NewLine
                    + "Địa điểm xuất phát : " + dateDi.Text + Environment.NewLine
                    + "Địa điểm đến : " + dateVe.Text + Environment.NewLine;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtThongTinKhachHang.Clear();
            txtKhachHang.Clear();
            txtDiaChi.Clear();
            lbxDiaDiemDi.ClearSelected();
            lbxDiaDiemDen.ClearSelected();
            txtNgay.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var res=MessageBox.Show("Bạn có muốn thoát không?","thoát",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dateDi_ValueChanged(object sender, EventArgs e)
        {
            DateTime date = dateDi.Value;
            if(date < DateTime.Now)
            {
                errorProvider1.SetError(dateDi, "Ngày không hợp lệ");
            }
            else
            {
                errorProvider1.Clear();
            }

        }

        private void dateVe_ValueChanged(object sender, EventArgs e)
        {
            DateTime date =dateVe.Value;
            DateTime date1 = dateDi.Value;
            if (date < date1)
            {
                errorProvider1.SetError(dateVe, "Ngày không hợp lệ");
                return;
            }
            else
            {
                errorProvider1.Clear();
                TinhNgay();
            }
        }
        void TinhNgay()
        {
            DateTime date = dateVe.Value;
            DateTime date1 = dateDi.Value;
            int res = (date - date1).Days;
            if (res == 0)
            {
                txtNgay.Text = "1";
            }
            else
            {
                txtNgay.Text = res.ToString();
            }
            txtNgay.ReadOnly = true;
        }
    }
}
