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
    public partial class Bai4 : Form
    {
        public Bai4()
        {
            InitializeComponent();
        }

        private void txtOld_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double old = Convert.ToDouble(txtOld.Text);
                if(old < 0)
                {
                    errorProvider1.SetError(txtOld, "Lỗi nhập liệu");
                    return;
                }
                errorProvider1.Clear();
            }
            catch
            {
                errorProvider1.SetError(txtOld, "Lỗi nhập liệu");
            }
        }
        private void txtNew_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double New = Convert.ToDouble(txtNew.Text);
                double old = Convert.ToDouble(txtOld.Text);
                if (New < 0||New<old)
                {
                    errorProvider1.SetError(txtNew, "Lỗi nhập liệu");
                    return;
                }
                errorProvider1.Clear();
                Tinh();
            }
            catch
            {
                errorProvider1.SetError(txtNew, "Lỗi nhập liệu");
            }
        }
        void Tinh()
        {
            double New = Convert.ToDouble(txtNew.Text);
            double old = Convert.ToDouble(txtOld.Text);
            double res=New - old;
            txtAfter.Text = res.ToString();
            txtAfter.ReadOnly=true;
            if (res > 50)
            {
                txtTrongDinhMuc.Text = "50";
                txtVuotDinhMuc.Text= (res-50).ToString();
            }
            else
            {
                txtTrongDinhMuc.Text=res.ToString();
                txtVuotDinhMuc.Text = "0";
            }
            txtVuotDinhMuc.ReadOnly = true;
            txtTrongDinhMuc.ReadOnly = true;
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            double New = Convert.ToDouble(txtNew.Text);
            double old = Convert.ToDouble(txtOld.Text);
            double res = ((New - old)<=50? (New - old)*500: (50*500)+(((New - old)-50)*1000));
            txtKetQua.Text = res.ToString();
            txtKetQua.ReadOnly = true;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            txtThongTin.Text=
                cmbbTenKH.Text+Environment.NewLine
                +"Số kw tiêu thụ: " + txtAfter.Text +Environment.NewLine
                +"Tổng tiền: "+ txtKetQua.Text + Environment.NewLine;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var res=MessageBox.Show("bạn có muốn thoát không","thoát",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (res == DialogResult.Yes) { 
                this.Close();
            }
        }
    }
}
