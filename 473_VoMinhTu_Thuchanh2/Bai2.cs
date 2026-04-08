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
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int number = Convert.ToInt32(txtGiaTri.Text);
                lbxDanhSachSoNguyen.Items.Add(number);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Nhập số không hợp lệ: "+ ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int index = lbxDanhSachSoNguyen.SelectedIndex;
            if (index >= 0) 
            { 
                lbxDanhSachSoNguyen.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Chưa chọn phần tử xóa");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                int index = lbxDanhSachSoNguyen.SelectedIndex;
                if (index >= 0)
                {
                    try
                    {
                        int num = Convert.ToInt32(txtGiaTri.Text);
                        lbxDanhSachSoNguyen.Items[index] = num;
                    }
                    catch
                    {
                        MessageBox.Show("Nhập số không hợp lệ");
                    }
                }
                else
                {
                    MessageBox.Show("Chưa chọn phần tử để sửa");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            int cnt = 0;
            for(int i=0;i< lbxDanhSachSoNguyen.Items.Count; i++)
            {
                int num = Convert.ToInt32(lbxDanhSachSoNguyen.Items[i]);
                cnt += num;
            }
            try
            {
                double res = (double)cnt / (lbxDanhSachSoNguyen.Items.Count);
                txtKetQua.Text = res.ToString();
            }
            catch
            {
                txtKetQua.Text = "Lỗi";
            }
        }

        private void lbxDanhSachSoNguyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index=lbxDanhSachSoNguyen.SelectedIndex;
            if( index >= 0)
            {
                txtGiaTri.Text = lbxDanhSachSoNguyen.Items[index].ToString();
            }
        }
    }
}
