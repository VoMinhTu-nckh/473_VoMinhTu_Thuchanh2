namespace _473_VoMinhTu_Thuchanh2
{
    partial class Bai5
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbTen = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dateDay = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTime = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbxMon = new System.Windows.Forms.ListBox();
            this.lbxChon = new System.Windows.Forms.ListBox();
            this.btnNhapAllMon = new System.Windows.Forms.Button();
            this.btnNhapMon = new System.Windows.Forms.Button();
            this.btnXoaAllMon = new System.Windows.Forms.Button();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.btnKetQua = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(262, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Danh Sách Thể Thao";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(211, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Chọn họ tên :";
            // 
            // cmbTen
            // 
            this.cmbTen.FormattingEnabled = true;
            this.cmbTen.Items.AddRange(new object[] {
            "Võ Minh Tự",
            "a",
            "b",
            "c",
            "d"});
            this.cmbTen.Location = new System.Drawing.Point(315, 82);
            this.cmbTen.Name = "cmbTen";
            this.cmbTen.Size = new System.Drawing.Size(172, 21);
            this.cmbTen.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(211, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Time :";
            // 
            // dateDay
            // 
            this.dateDay.CustomFormat = "dd/MM/yyyy";
            this.dateDay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDay.Location = new System.Drawing.Point(267, 121);
            this.dateDay.Name = "dateDay";
            this.dateDay.Size = new System.Drawing.Size(78, 20);
            this.dateDay.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(361, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Time :";
            // 
            // dateTime
            // 
            this.dateTime.CustomFormat = "hh:mm:ss tt";
            this.dateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTime.Location = new System.Drawing.Point(403, 121);
            this.dateTime.Name = "dateTime";
            this.dateTime.Size = new System.Drawing.Size(84, 20);
            this.dateTime.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(211, 158);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Danh sách các môn";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(385, 158);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Danh sách đã chọn";
            // 
            // lbxMon
            // 
            this.lbxMon.FormattingEnabled = true;
            this.lbxMon.Items.AddRange(new object[] {
            "Bóng đá",
            "Bóng bàn",
            "Nhảy dù",
            "Bập bênh"});
            this.lbxMon.Location = new System.Drawing.Point(214, 174);
            this.lbxMon.Name = "lbxMon";
            this.lbxMon.Size = new System.Drawing.Size(100, 134);
            this.lbxMon.TabIndex = 9;
            // 
            // lbxChon
            // 
            this.lbxChon.FormattingEnabled = true;
            this.lbxChon.Location = new System.Drawing.Point(387, 174);
            this.lbxChon.Name = "lbxChon";
            this.lbxChon.Size = new System.Drawing.Size(100, 134);
            this.lbxChon.TabIndex = 10;
            // 
            // btnNhapAllMon
            // 
            this.btnNhapAllMon.Location = new System.Drawing.Point(320, 186);
            this.btnNhapAllMon.Name = "btnNhapAllMon";
            this.btnNhapAllMon.Size = new System.Drawing.Size(61, 23);
            this.btnNhapAllMon.TabIndex = 11;
            this.btnNhapAllMon.Text = ">>";
            this.btnNhapAllMon.UseVisualStyleBackColor = true;
            this.btnNhapAllMon.Click += new System.EventHandler(this.btnNhapAllMon_Click);
            // 
            // btnNhapMon
            // 
            this.btnNhapMon.Location = new System.Drawing.Point(320, 215);
            this.btnNhapMon.Name = "btnNhapMon";
            this.btnNhapMon.Size = new System.Drawing.Size(61, 23);
            this.btnNhapMon.TabIndex = 12;
            this.btnNhapMon.Text = ">";
            this.btnNhapMon.UseVisualStyleBackColor = true;
            this.btnNhapMon.Click += new System.EventHandler(this.btnNhapMon_Click);
            // 
            // btnXoaAllMon
            // 
            this.btnXoaAllMon.Location = new System.Drawing.Point(320, 244);
            this.btnXoaAllMon.Name = "btnXoaAllMon";
            this.btnXoaAllMon.Size = new System.Drawing.Size(61, 23);
            this.btnXoaAllMon.TabIndex = 13;
            this.btnXoaAllMon.Text = "<<";
            this.btnXoaAllMon.UseVisualStyleBackColor = true;
            this.btnXoaAllMon.Click += new System.EventHandler(this.btnXoaAllMon_Click);
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.Location = new System.Drawing.Point(320, 273);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(61, 23);
            this.btnXoaMon.TabIndex = 14;
            this.btnXoaMon.Text = "<";
            this.btnXoaMon.UseVisualStyleBackColor = true;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(211, 327);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Kết quả";
            // 
            // txtKetQua
            // 
            this.txtKetQua.Location = new System.Drawing.Point(214, 343);
            this.txtKetQua.Multiline = true;
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.Size = new System.Drawing.Size(183, 110);
            this.txtKetQua.TabIndex = 16;
            // 
            // btnKetQua
            // 
            this.btnKetQua.Location = new System.Drawing.Point(415, 343);
            this.btnKetQua.Name = "btnKetQua";
            this.btnKetQua.Size = new System.Drawing.Size(61, 29);
            this.btnKetQua.TabIndex = 17;
            this.btnKetQua.Text = "Nhập";
            this.btnKetQua.UseVisualStyleBackColor = true;
            this.btnKetQua.Click += new System.EventHandler(this.btnKetQua_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(415, 387);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(61, 25);
            this.btnReset.TabIndex = 18;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(415, 427);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(61, 26);
            this.btnExit.TabIndex = 19;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Bai5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 549);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnKetQua);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnXoaMon);
            this.Controls.Add(this.btnXoaAllMon);
            this.Controls.Add(this.btnNhapMon);
            this.Controls.Add(this.btnNhapAllMon);
            this.Controls.Add(this.lbxChon);
            this.Controls.Add(this.lbxMon);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateTime);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateDay);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbTen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Bai5";
            this.Text = "Bai5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateDay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListBox lbxMon;
        private System.Windows.Forms.ListBox lbxChon;
        private System.Windows.Forms.Button btnNhapAllMon;
        private System.Windows.Forms.Button btnNhapMon;
        private System.Windows.Forms.Button btnXoaAllMon;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Button btnKetQua;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExit;
    }
}