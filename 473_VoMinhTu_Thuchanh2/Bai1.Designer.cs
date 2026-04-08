namespace _473_VoMinhTu_Thuchanh2
{
    partial class Bai1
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
            this.txtDaySo = new System.Windows.Forms.TextBox();
            this.btnTinhTBC = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(224, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dãy số";
            // 
            // txtDaySo
            // 
            this.txtDaySo.Location = new System.Drawing.Point(270, 94);
            this.txtDaySo.Name = "txtDaySo";
            this.txtDaySo.Size = new System.Drawing.Size(136, 20);
            this.txtDaySo.TabIndex = 1;
            // 
            // btnTinhTBC
            // 
            this.btnTinhTBC.Location = new System.Drawing.Point(227, 143);
            this.btnTinhTBC.Name = "btnTinhTBC";
            this.btnTinhTBC.Size = new System.Drawing.Size(179, 28);
            this.btnTinhTBC.TabIndex = 2;
            this.btnTinhTBC.Text = "Tính trung bình cộng";
            this.btnTinhTBC.UseVisualStyleBackColor = true;
            this.btnTinhTBC.Click += new System.EventHandler(this.btnTinhTBC_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(224, 210);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Kết quả";
            // 
            // txtKetQua
            // 
            this.txtKetQua.Location = new System.Drawing.Point(270, 207);
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.Size = new System.Drawing.Size(136, 20);
            this.txtKetQua.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtKetQua);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnTinhTBC);
            this.Controls.Add(this.txtDaySo);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDaySo;
        private System.Windows.Forms.Button btnTinhTBC;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtKetQua;
    }
}

