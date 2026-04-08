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
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void btnTinhTBC_Click(object sender, EventArgs e)
        {
            try {
                string strDaySo = txtDaySo.Text;
                string[] arrDaySo = strDaySo.Split(',');
                double tong = 0;
                for (int i = 0; i < arrDaySo.Length; i++)
                {
                    tong += Convert.ToDouble(arrDaySo[i]);
                }
                double res = tong / (arrDaySo.Length);
                txtKetQua.Text = res.ToString();
                txtKetQua.ReadOnly = true;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Nhập số không hợp lệ hoặc ô nhập không được để trống: "+ ex.Message);
            }
        }
    }
}
