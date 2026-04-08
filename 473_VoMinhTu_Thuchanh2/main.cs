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
            this.Hide();
            OpenForm<Bai1>();
            this.Show();
        }

        private void Frm2_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm<Bai2>();
            this.Show();
        }

        private void Frm3_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm<Bai3>();
            this.Show();
        }

        private void Frm4_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm<Bai4>();
            this.Show();
        }

        private void Frm5_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm<Bai5>();
            this.Show();
        }

        private void Frm6_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm<Bai6>();
            this.Show();
        }

        private void Frm7_Click(object sender, EventArgs e)
        {
            this.Hide();
            OpenForm<Bai7>();
            this.Show();
        }
    }
}
