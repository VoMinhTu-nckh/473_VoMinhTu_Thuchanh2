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
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
        }
        private void OpenForm<T>() where T : Form, new()
        {
            T frm = new T();
            frm.ShowDialog();
        }
        private void btnFrom1_Click(object sender, EventArgs e)
        {
            OpenForm<Bai1>();
        }

        private void Frm2_Click(object sender, EventArgs e)
        {
            OpenForm<Bai2>();
        }

        private void Frm3_Click(object sender, EventArgs e)
        {
            OpenForm<Bai3>();
        }

        private void Frm4_Click(object sender, EventArgs e)
        {
            OpenForm<Bai4>();
        }

        private void Frm5_Click(object sender, EventArgs e)
        {
            OpenForm<Bai5>();
        }

        private void Frm6_Click(object sender, EventArgs e)
        {
            OpenForm<Bai6>();
        }

        private void Frm7_Click(object sender, EventArgs e)
        {
            OpenForm<Bai7>();
        }
    }
}
