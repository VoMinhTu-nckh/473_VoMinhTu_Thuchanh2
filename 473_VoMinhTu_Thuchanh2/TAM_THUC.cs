using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh2
{
    internal class TAM_THUC
    {
        private double a;
        private double b;
        private double c;
        public double HeSoA
        {
            get { return a; }
            set { a = value; }
        }
        public double HeSoB
        {
            get { return b; }
            set { b = value; }
        }
        public double HeSoC
        {
            get { return c; }
            set { c = value; }
        }
        public TAM_THUC() { }
        public bool NhapHeSo(String hesoa, string hesob, string hesoc)
        {
            try
            {
                if (hesoa.Trim().Length == 0)
                {
                    MessageBox.Show("Chưa nhập hệ số a", "Thong bao loi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (hesob.Trim().Length == 0)
                {
                    MessageBox.Show("Chưa nhập hệ số b", "Thong bao loi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                if (hesoc.Trim().Length == 0)
                {
                    MessageBox.Show("Chưa nhập hệ số c", "Thong bao loi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
                a = Double.Parse(hesoa);
                b = Double.Parse(hesob);
                c = Double.Parse(hesoc);
                return true;
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
        }
        public NGHIEM GIAIPT()
        {
            NGHIEM cNGHIEM = new NGHIEM();
            double delta;
            delta = b * b - 4 * a * c;
            if(delta < 0)
            {
                cNGHIEM.LoaiN = 0;
            }else if(delta == 0)
            {
                cNGHIEM.LoaiN = 1;
                cNGHIEM.x1 = -b /( 2 * a);
            }
            else
            {
                cNGHIEM.LoaiN = 2;
                cNGHIEM.x1= (-b - Math.Sqrt(delta) )/ (2 * a);
                cNGHIEM.x2 = (-b + Math.Sqrt(delta) )/ (2 * a);

            }
            return cNGHIEM;
        }
    }
    internal class NGHIEM
    {
        private double[] x = new double[2];
        private int LoaiNghiem;
        public NGHIEM() { }
        public int LoaiN
        {
            get { return LoaiNghiem; }
            set { LoaiNghiem = value; }
        }
        public double x1
        {
            get { return x[0]; }
            set { x[0] = value; }
        }
        public double x2
        {
            get { return x[1]; }
            set { x[1] = value; }
        }
        public void Xuat(TextBox txtNghiem)
        {
            if (LoaiNghiem == 0)
            {
                txtNghiem.Text = "Phương trình trên vô nghiệm";
            }else if(LoaiNghiem == 1)
            {
                txtNghiem.Text = "Phương trình có nghiệm kép " + "x= " + x[0];
            }
            else
            {
                txtNghiem.Text = "Phương trình có 2 nghiệm phân biệt:"+ "x1 = " + x[0] + " và x2 = "+x[1];

            }
        }

    }
}
