using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh2
{
    public partial class Bai5 : Form
    {
        public Bai5()
        {
            InitializeComponent();
        }
        private void Bai5_Load(object sender, EventArgs e)
        {
            dateDay.Value = DateTime.Now;
            dateTime.Value = DateTime.Now;
        }

        private void btnNhapMon_Click(object sender, EventArgs e)
        {
            int index = lbxMon.SelectedIndex;
            if(index >= 0)
            {
                lbxChon.Items.Add(lbxMon.Items[index]);
                lbxMon.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Chưa chọn phần tử");
            }
        }

        private void btnNhapAllMon_Click(object sender, EventArgs e)
        {
            foreach(var item in lbxMon.Items)
            {
                lbxChon.Items.Add(item);
            }
            lbxMon.Items.Clear();
        }

        private void btnXoaAllMon_Click(object sender, EventArgs e)
        {
            foreach( var item in lbxChon.Items)
            {
                lbxMon.Items.Add(item);
            }
            lbxChon.Items.Clear();
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            int index = lbxChon.SelectedIndex;
            if (index >= 0)
            {
                lbxMon.Items.Add(lbxChon.Items[index]);
                lbxChon.Items.RemoveAt(index);
            }
            else
            {
                MessageBox.Show("Chưa chọn phần tử");
            }
        }

        private void btnKetQua_Click(object sender, EventArgs e)
        {
            if(cmbTen.SelectedIndex == -1)
            {
                MessageBox.Show("Chọn tên trước!");
                return;
            }
            if(lbxChon.Items.Count == 0)
            {
                MessageBox.Show("Chưa chọn môn!");
                return;
            }
            string mon = "";

            foreach (var item in lbxChon.Items)
            {
                mon += item.ToString() + ", ";
            }
            txtKetQua.Text =
                cmbTen.Text + Environment.NewLine +
                dateDay.Value.ToString() + " " + dateTime.Value.ToString() +
                "**Môn đã chọn: " + Environment.NewLine +
                mon;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbTen.SelectedIndex = -1;
            foreach (var item in lbxChon.Items)
            {
                lbxMon.Items.Add(item);
            }
            lbxChon.Items.Clear();
            txtKetQua.Clear();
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
