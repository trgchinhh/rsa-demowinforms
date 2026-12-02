namespace TuVietRSACoBan
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			label5 = new Label();
			txt_p = new TextBox();
			txt_q = new TextBox();
			txt_n = new TextBox();
			txt_e = new TextBox();
			txt_d = new TextBox();
			txt_banro = new TextBox();
			txt_banma = new TextBox();
			label6 = new Label();
			label7 = new Label();
			btn_taokhoa = new Button();
			btn_mahoa = new Button();
			btn_giaima = new Button();
			label8 = new Label();
			btn_thoat = new Button();
			btn_xemkhoa = new Button();
			btn_lamtrongo = new Button();
			groupBox1 = new GroupBox();
			btn_taokhoangaunhien = new Button();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(31, 105);
			label1.Name = "label1";
			label1.Size = new Size(17, 20);
			label1.TabIndex = 0;
			label1.Text = "P";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(28, 147);
			label2.Name = "label2";
			label2.Size = new Size(20, 20);
			label2.TabIndex = 1;
			label2.Text = "Q";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(28, 192);
			label3.Name = "label3";
			label3.Size = new Size(20, 20);
			label3.TabIndex = 2;
			label3.Text = "N";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(28, 236);
			label4.Name = "label4";
			label4.Size = new Size(17, 20);
			label4.TabIndex = 3;
			label4.Text = "E";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(28, 278);
			label5.Name = "label5";
			label5.Size = new Size(20, 20);
			label5.TabIndex = 4;
			label5.Text = "D";
			// 
			// txt_p
			// 
			txt_p.Location = new Point(76, 98);
			txt_p.Name = "txt_p";
			txt_p.Size = new Size(180, 27);
			txt_p.TabIndex = 5;
			// 
			// txt_q
			// 
			txt_q.Location = new Point(76, 140);
			txt_q.Name = "txt_q";
			txt_q.Size = new Size(180, 27);
			txt_q.TabIndex = 6;
			// 
			// txt_n
			// 
			txt_n.Location = new Point(76, 185);
			txt_n.Name = "txt_n";
			txt_n.ReadOnly = true;
			txt_n.Size = new Size(180, 27);
			txt_n.TabIndex = 7;
			// 
			// txt_e
			// 
			txt_e.Location = new Point(76, 229);
			txt_e.Name = "txt_e";
			txt_e.ReadOnly = true;
			txt_e.Size = new Size(180, 27);
			txt_e.TabIndex = 8;
			// 
			// txt_d
			// 
			txt_d.Location = new Point(76, 271);
			txt_d.Name = "txt_d";
			txt_d.ReadOnly = true;
			txt_d.Size = new Size(180, 27);
			txt_d.TabIndex = 9;
			// 
			// txt_banro
			// 
			txt_banro.Location = new Point(286, 105);
			txt_banro.Multiline = true;
			txt_banro.Name = "txt_banro";
			txt_banro.Size = new Size(274, 66);
			txt_banro.TabIndex = 10;
			// 
			// txt_banma
			// 
			txt_banma.Location = new Point(286, 229);
			txt_banma.Multiline = true;
			txt_banma.Name = "txt_banma";
			txt_banma.Size = new Size(274, 69);
			txt_banma.TabIndex = 11;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(286, 82);
			label6.Name = "label6";
			label6.Size = new Size(52, 20);
			label6.TabIndex = 12;
			label6.Text = "Bản rõ";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(286, 206);
			label7.Name = "label7";
			label7.Size = new Size(59, 20);
			label7.TabIndex = 13;
			label7.Text = "Bản mã";
			// 
			// btn_taokhoa
			// 
			btn_taokhoa.Location = new Point(22, 27);
			btn_taokhoa.Name = "btn_taokhoa";
			btn_taokhoa.Size = new Size(105, 30);
			btn_taokhoa.TabIndex = 14;
			btn_taokhoa.Text = "Tạo khóa";
			btn_taokhoa.UseVisualStyleBackColor = true;
			btn_taokhoa.Click += btn_taokhoa_Click;
			// 
			// btn_mahoa
			// 
			btn_mahoa.Location = new Point(589, 105);
			btn_mahoa.Name = "btn_mahoa";
			btn_mahoa.Size = new Size(89, 66);
			btn_mahoa.TabIndex = 15;
			btn_mahoa.Text = "Mã hóa";
			btn_mahoa.UseVisualStyleBackColor = true;
			btn_mahoa.Click += btn_mahoa_Click;
			// 
			// btn_giaima
			// 
			btn_giaima.Location = new Point(589, 229);
			btn_giaima.Name = "btn_giaima";
			btn_giaima.Size = new Size(89, 69);
			btn_giaima.TabIndex = 16;
			btn_giaima.Text = "Giải mã";
			btn_giaima.UseVisualStyleBackColor = true;
			btn_giaima.Click += btn_giaima_Click;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 16F);
			label8.Location = new Point(369, 18);
			label8.Name = "label8";
			label8.Size = new Size(174, 37);
			label8.TabIndex = 17;
			label8.Text = "MÃ HÓA RSA";
			// 
			// btn_thoat
			// 
			btn_thoat.Location = new Point(22, 203);
			btn_thoat.Name = "btn_thoat";
			btn_thoat.Size = new Size(105, 30);
			btn_thoat.TabIndex = 18;
			btn_thoat.Text = "Thoát";
			btn_thoat.UseVisualStyleBackColor = true;
			btn_thoat.Click += btn_thoat_Click;
			// 
			// btn_xemkhoa
			// 
			btn_xemkhoa.Location = new Point(22, 115);
			btn_xemkhoa.Name = "btn_xemkhoa";
			btn_xemkhoa.Size = new Size(105, 30);
			btn_xemkhoa.TabIndex = 19;
			btn_xemkhoa.Text = "Xem khóa";
			btn_xemkhoa.UseVisualStyleBackColor = true;
			btn_xemkhoa.Click += btn_xemkhoa_Click;
			// 
			// btn_lamtrongo
			// 
			btn_lamtrongo.Location = new Point(22, 159);
			btn_lamtrongo.Name = "btn_lamtrongo";
			btn_lamtrongo.Size = new Size(105, 30);
			btn_lamtrongo.TabIndex = 20;
			btn_lamtrongo.Text = "Làm trống ô";
			btn_lamtrongo.UseVisualStyleBackColor = true;
			btn_lamtrongo.Click += btn_lamtrongo_Click;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btn_taokhoangaunhien);
			groupBox1.Controls.Add(btn_xemkhoa);
			groupBox1.Controls.Add(btn_lamtrongo);
			groupBox1.Controls.Add(btn_thoat);
			groupBox1.Controls.Add(btn_taokhoa);
			groupBox1.Location = new Point(710, 55);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(148, 243);
			groupBox1.TabIndex = 21;
			groupBox1.TabStop = false;
			groupBox1.Text = "Các nút chức năng";
			// 
			// btn_taokhoangaunhien
			// 
			btn_taokhoangaunhien.Location = new Point(22, 71);
			btn_taokhoangaunhien.Name = "btn_taokhoangaunhien";
			btn_taokhoangaunhien.Size = new Size(105, 30);
			btn_taokhoangaunhien.TabIndex = 21;
			btn_taokhoangaunhien.Text = "Ngẫu nhiên";
			btn_taokhoangaunhien.UseVisualStyleBackColor = true;
			btn_taokhoangaunhien.Click += btn_taokhoangaunhien_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(872, 315);
			Controls.Add(label8);
			Controls.Add(btn_giaima);
			Controls.Add(btn_mahoa);
			Controls.Add(label7);
			Controls.Add(label6);
			Controls.Add(txt_banma);
			Controls.Add(txt_banro);
			Controls.Add(txt_d);
			Controls.Add(txt_e);
			Controls.Add(txt_n);
			Controls.Add(txt_q);
			Controls.Add(txt_p);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(groupBox1);
			Name = "Form1";
			Text = "Form1";
			groupBox1.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label label5;
		private TextBox txt_p;
		private TextBox txt_q;
		private TextBox txt_n;
		private TextBox txt_e;
		private TextBox txt_d;
		private TextBox txt_banro;
		private TextBox txt_banma;
		private Label label6;
		private Label label7;
		private Button btn_taokhoa;
		private Button btn_mahoa;
		private Button btn_giaima;
		private Label label8;
		private Button btn_thoat;
		private Button btn_xemkhoa;
		private Button btn_lamtrongo;
		private GroupBox groupBox1;
		private Button btn_taokhoangaunhien;
	}
}
