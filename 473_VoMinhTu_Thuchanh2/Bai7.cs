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
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            TAM_THUC tt =new TAM_THUC();
            NGHIEM N;
            tt.NhapHeSo(txthesoa.Text.Trim(), txthesob.Text.Trim(), txthesoc.Text.Trim());
            N = tt.GIAIPT();
            N.Xuat(txtNghiem);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có muốn thoát không?", "thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
