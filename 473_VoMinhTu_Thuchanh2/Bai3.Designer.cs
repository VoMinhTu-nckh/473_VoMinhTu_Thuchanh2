using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh2
{
    partial class Bai3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.dateBirth = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbxDiaDiemDi = new System.Windows.Forms.ListBox();
            this.lbxDiaDiemDen = new System.Windows.Forms.ListBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dateDi = new System.Windows.Forms.DateTimePicker();
            this.dateVe = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNgay = new System.Windows.Forms.TextBox();
            this.btnNhap = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtThongTinKhachHang = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(131, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(293, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Công Ty Du Lịch";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(98, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Khách Hàng :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(98, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ngày Sinh :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(98, 187);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Địa chỉ :";
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.Location = new System.Drawing.Point(177, 116);
            this.txtKhachHang.Multiline = true;
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(130, 24);
            this.txtKhachHang.TabIndex = 4;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(177, 176);
            this.txtDiaChi.Multiline = true;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(130, 24);
            this.txtDiaChi.TabIndex = 6;
            // 
            // dateBirth
            // 
            this.dateBirth.CalendarFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateBirth.CustomFormat = "dd/MM/yyyy";
            this.dateBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateBirth.Location = new System.Drawing.Point(177, 150);
            this.dateBirth.Name = "dateBirth";
            this.dateBirth.RightToLeftLayout = true;
            this.dateBirth.Size = new System.Drawing.Size(130, 20);
            this.dateBirth.TabIndex = 7;
            this.dateBirth.Value = new System.DateTime(2026, 4, 7, 0, 0, 0, 0);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(104, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Địa điểm đi :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(215, 217);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Địa điểm đến :";
            // 
            // lbxDiaDiemDi
            // 
            this.lbxDiaDiemDi.FormattingEnabled = true;
            this.lbxDiaDiemDi.Items.AddRange(new object[] {
            "TPHCM",
            "Hà Nội",
            "Vũng Tàu"});
            this.lbxDiaDiemDi.Location = new System.Drawing.Point(91, 233);
            this.lbxDiaDiemDi.Name = "lbxDiaDiemDi";
            this.lbxDiaDiemDi.Size = new System.Drawing.Size(100, 43);
            this.lbxDiaDiemDi.TabIndex = 10;
            // 
            // lbxDiaDiemDen
            // 
            this.lbxDiaDiemDen.FormattingEnabled = true;
            this.lbxDiaDiemDen.Items.AddRange(new object[] {
            "Hàn Quốc",
            "Thái Lan",
            "Úc"});
            this.lbxDiaDiemDen.Location = new System.Drawing.Point(207, 233);
            this.lbxDiaDiemDen.Name = "lbxDiaDiemDen";
            this.lbxDiaDiemDen.Size = new System.Drawing.Size(100, 43);
            this.lbxDiaDiemDen.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(110, 284);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Ngày đi :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(230, 284);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Ngày về :";
            // 
            // dateDi
            // 
            this.dateDi.CalendarFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateDi.CustomFormat = "dd/MM/yyyy";
            this.dateDi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDi.Location = new System.Drawing.Point(91, 300);
            this.dateDi.Name = "dateDi";
            this.dateDi.Size = new System.Drawing.Size(100, 20);
            this.dateDi.TabIndex = 14;
            this.dateDi.Value = new System.DateTime(2026, 4, 7, 0, 0, 0, 0);
            this.dateDi.ValueChanged += new System.EventHandler(this.dateDi_ValueChanged);
            // 
            // dateVe
            // 
            this.dateVe.CalendarFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateVe.CustomFormat = "dd/MM/yyyy";
            this.dateVe.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateVe.Location = new System.Drawing.Point(207, 300);
            this.dateVe.Name = "dateVe";
            this.dateVe.Size = new System.Drawing.Size(100, 20);
            this.dateVe.TabIndex = 15;
            this.dateVe.Value = new System.DateTime(2026, 4, 7, 0, 0, 0, 0);
            this.dateVe.ValueChanged += new System.EventHandler(this.dateVe_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(324, 242);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "Tổng số ngày :";
            // 
            // txtNgay
            // 
            this.txtNgay.Location = new System.Drawing.Point(408, 242);
            this.txtNgay.Name = "txtNgay";
            this.txtNgay.Size = new System.Drawing.Size(96, 20);
            this.txtNgay.TabIndex = 18;
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(327, 270);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(55, 65);
            this.btnNhap.TabIndex = 19;
            this.btnNhap.Text = "Nhập";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(388, 270);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(55, 65);
            this.btnReset.TabIndex = 20;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(449, 270);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(55, 65);
            this.btnExit.TabIndex = 21;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtThongTinKhachHang
            // 
            this.txtThongTinKhachHang.Location = new System.Drawing.Point(313, 116);
            this.txtThongTinKhachHang.Multiline = true;
            this.txtThongTinKhachHang.Name = "txtThongTinKhachHang";
            this.txtThongTinKhachHang.Size = new System.Drawing.Size(191, 114);
            this.txtThongTinKhachHang.TabIndex = 22;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Bai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtThongTinKhachHang);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnNhap);
            this.Controls.Add(this.txtNgay);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dateVe);
            this.Controls.Add(this.dateDi);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lbxDiaDiemDen);
            this.Controls.Add(this.lbxDiaDiemDi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateBirth);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.txtKhachHang);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Bai3";
            this.Text = "Bai3";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.DateTimePicker dateBirth;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListBox lbxDiaDiemDi;
        private System.Windows.Forms.ListBox lbxDiaDiemDen;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateDi;
        private System.Windows.Forms.DateTimePicker dateVe;
        private Label label9;
        private TextBox txtNgay;
        private Button btnNhap;
        private Button btnReset;
        private Button btnExit;
        private TextBox txtThongTinKhachHang;
        private ErrorProvider errorProvider1;
    }
}