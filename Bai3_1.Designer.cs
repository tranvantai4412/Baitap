namespace Bai01
{
    partial class Bai3_1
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
            this.btnDoc = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.banThoat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.txtSoNguyen = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.l = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnDoc
            // 
            this.btnDoc.Location = new System.Drawing.Point(594, 75);
            this.btnDoc.Name = "btnDoc";
            this.btnDoc.Size = new System.Drawing.Size(108, 43);
            this.btnDoc.TabIndex = 33;
            this.btnDoc.Text = "Đọc";
            this.btnDoc.UseVisualStyleBackColor = true;
            this.btnDoc.Click += new System.EventHandler(this.btnDoc_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblKetQua.Location = new System.Drawing.Point(136, 333);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(591, 32);
            this.lblKetQua.TabIndex = 32;
            this.lblKetQua.Click += new System.EventHandler(this.txtKetQua_Click);
            // 
            // banThoat
            // 
            this.banThoat.Location = new System.Drawing.Point(594, 157);
            this.banThoat.Name = "banThoat";
            this.banThoat.Size = new System.Drawing.Size(108, 43);
            this.banThoat.TabIndex = 31;
            this.banThoat.Text = "Thoát";
            this.banThoat.UseVisualStyleBackColor = true;
            this.banThoat.Click += new System.EventHandler(this.banThoat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(594, 243);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(108, 43);
            this.btnXoa.TabIndex = 30;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // txtSoNguyen
            // 
            this.txtSoNguyen.Location = new System.Drawing.Point(268, 98);
            this.txtSoNguyen.Name = "txtSoNguyen";
            this.txtSoNguyen.Size = new System.Drawing.Size(223, 26);
            this.txtSoNguyen.TabIndex = 29;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(66, 333);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 20);
            this.label2.TabIndex = 28;
            this.label2.Text = "Kết quả";
            // 
            // l
            // 
            this.l.AutoSize = true;
            this.l.Location = new System.Drawing.Point(57, 101);
            this.l.Name = "l";
            this.l.Size = new System.Drawing.Size(205, 20);
            this.l.TabIndex = 27;
            this.l.Text = "Nhập số có tối đa 12 chữ số";
            // 
            // Bai3_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDoc);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.banThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.txtSoNguyen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.l);
            this.Name = "Bai3_1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bai3_1";
            this.Load += new System.EventHandler(this.Bai3_1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDoc;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Button banThoat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.TextBox txtSoNguyen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label l;
    }
}