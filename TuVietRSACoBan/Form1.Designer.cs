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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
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
			label6 = new Label();
			label7 = new Label();
			btn_taokhoa = new Button();
			btn_mahoa = new Button();
			btn_giaima = new Button();
			btn_xemkhoa = new Button();
			btn_lamtrongo = new Button();
			groupBox1 = new GroupBox();
			btn_thoat = new Button();
			btn_xacminhchuky = new Button();
			btn_taokhoangaunhien = new Button();
			btn_ky = new Button();
			txt_nnk = new TextBox();
			txt_enk = new TextBox();
			label9 = new Label();
			label10 = new Label();
			panel1 = new Panel();
			groupBox2 = new GroupBox();
			label11 = new Label();
			txt_banmanguoikhac = new TextBox();
			label12 = new Label();
			txt_banrocuaminh = new TextBox();
			label13 = new Label();
			label14 = new Label();
			txt_banro = new TextBox();
			txt_banma = new TextBox();
			btn_lamtrongonguoikhac = new Button();
			btn_mahoacuanguoikhac = new Button();
			txt_chukycuaban = new TextBox();
			label15 = new Label();
			label16 = new Label();
			txt_chukynguoigui = new TextBox();
			label8 = new Label();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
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
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(286, 75);
			label6.Name = "label6";
			label6.Size = new Size(52, 20);
			label6.TabIndex = 12;
			label6.Text = "Bản rõ";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(286, 204);
			label7.Name = "label7";
			label7.Size = new Size(59, 20);
			label7.TabIndex = 13;
			label7.Text = "Bản mã";
			// 
			// btn_taokhoa
			// 
			btn_taokhoa.BackColor = Color.FromArgb(128, 255, 128);
			btn_taokhoa.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_taokhoa.FlatAppearance.BorderSize = 2;
			btn_taokhoa.FlatStyle = FlatStyle.Flat;
			btn_taokhoa.Image = Properties.Resources.icon_taokhoa;
			btn_taokhoa.ImageAlign = ContentAlignment.TopLeft;
			btn_taokhoa.Location = new Point(22, 26);
			btn_taokhoa.Name = "btn_taokhoa";
			btn_taokhoa.Padding = new Padding(6, 0, 2, 0);
			btn_taokhoa.Size = new Size(140, 38);
			btn_taokhoa.TabIndex = 14;
			btn_taokhoa.Text = "Tạo khóa";
			btn_taokhoa.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_taokhoa.UseVisualStyleBackColor = false;
			btn_taokhoa.Click += btn_taokhoa_Click;
			// 
			// btn_mahoa
			// 
			btn_mahoa.BackColor = Color.FromArgb(255, 255, 128);
			btn_mahoa.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_mahoa.FlatAppearance.BorderSize = 2;
			btn_mahoa.FlatStyle = FlatStyle.Flat;
			btn_mahoa.ForeColor = SystemColors.ControlText;
			btn_mahoa.Image = Properties.Resources.icon_mahoa;
			btn_mahoa.ImageAlign = ContentAlignment.MiddleLeft;
			btn_mahoa.Location = new Point(580, 101);
			btn_mahoa.Name = "btn_mahoa";
			btn_mahoa.Padding = new Padding(6, 0, 2, 0);
			btn_mahoa.Size = new Size(115, 66);
			btn_mahoa.TabIndex = 15;
			btn_mahoa.Text = "Mã hóa";
			btn_mahoa.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_mahoa.UseVisualStyleBackColor = false;
			btn_mahoa.Click += btn_mahoa_Click;
			// 
			// btn_giaima
			// 
			btn_giaima.BackColor = Color.FromArgb(255, 255, 128);
			btn_giaima.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_giaima.FlatAppearance.BorderSize = 2;
			btn_giaima.FlatStyle = FlatStyle.Flat;
			btn_giaima.Image = Properties.Resources.icon_giaima;
			btn_giaima.ImageAlign = ContentAlignment.MiddleLeft;
			btn_giaima.Location = new Point(580, 229);
			btn_giaima.Name = "btn_giaima";
			btn_giaima.Padding = new Padding(6, 0, 2, 0);
			btn_giaima.Size = new Size(115, 69);
			btn_giaima.TabIndex = 16;
			btn_giaima.Text = "Giải mã";
			btn_giaima.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_giaima.UseVisualStyleBackColor = false;
			btn_giaima.Click += btn_giaima_Click;
			// 
			// btn_xemkhoa
			// 
			btn_xemkhoa.BackColor = Color.FromArgb(255, 255, 128);
			btn_xemkhoa.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_xemkhoa.FlatAppearance.BorderSize = 2;
			btn_xemkhoa.FlatStyle = FlatStyle.Flat;
			btn_xemkhoa.Image = Properties.Resources.icon_xemkhoa;
			btn_xemkhoa.ImageAlign = ContentAlignment.TopLeft;
			btn_xemkhoa.Location = new Point(22, 114);
			btn_xemkhoa.Name = "btn_xemkhoa";
			btn_xemkhoa.Padding = new Padding(6, 0, 2, 0);
			btn_xemkhoa.Size = new Size(140, 38);
			btn_xemkhoa.TabIndex = 19;
			btn_xemkhoa.Text = "Xem khóa";
			btn_xemkhoa.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_xemkhoa.UseVisualStyleBackColor = false;
			btn_xemkhoa.Click += btn_xemkhoa_Click;
			// 
			// btn_lamtrongo
			// 
			btn_lamtrongo.BackColor = Color.FromArgb(224, 224, 224);
			btn_lamtrongo.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_lamtrongo.FlatAppearance.BorderSize = 2;
			btn_lamtrongo.FlatStyle = FlatStyle.Flat;
			btn_lamtrongo.Image = Properties.Resources.icon_lamtrongo;
			btn_lamtrongo.ImageAlign = ContentAlignment.TopLeft;
			btn_lamtrongo.Location = new Point(22, 158);
			btn_lamtrongo.Name = "btn_lamtrongo";
			btn_lamtrongo.Padding = new Padding(6, 0, 2, 0);
			btn_lamtrongo.Size = new Size(140, 38);
			btn_lamtrongo.TabIndex = 20;
			btn_lamtrongo.Text = "Làm trống ô";
			btn_lamtrongo.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_lamtrongo.UseVisualStyleBackColor = false;
			btn_lamtrongo.Click += btn_lamtrongo_Click;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btn_thoat);
			groupBox1.Controls.Add(btn_xacminhchuky);
			groupBox1.Controls.Add(btn_taokhoangaunhien);
			groupBox1.Controls.Add(btn_xemkhoa);
			groupBox1.Controls.Add(btn_lamtrongo);
			groupBox1.Controls.Add(btn_taokhoa);
			groupBox1.Location = new Point(710, 55);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(181, 294);
			groupBox1.TabIndex = 21;
			groupBox1.TabStop = false;
			groupBox1.Text = "Các nút chức năng";
			// 
			// btn_thoat
			// 
			btn_thoat.BackColor = Color.FromArgb(255, 128, 128);
			btn_thoat.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_thoat.FlatAppearance.BorderSize = 2;
			btn_thoat.FlatStyle = FlatStyle.Flat;
			btn_thoat.Image = Properties.Resources.icon_thoat;
			btn_thoat.ImageAlign = ContentAlignment.TopLeft;
			btn_thoat.Location = new Point(22, 246);
			btn_thoat.Name = "btn_thoat";
			btn_thoat.Padding = new Padding(6, 0, 2, 0);
			btn_thoat.Size = new Size(140, 38);
			btn_thoat.TabIndex = 45;
			btn_thoat.Text = "Thoát";
			btn_thoat.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_thoat.UseVisualStyleBackColor = false;
			btn_thoat.Click += btn_thoat_Click;
			// 
			// btn_xacminhchuky
			// 
			btn_xacminhchuky.BackColor = Color.FromArgb(128, 255, 128);
			btn_xacminhchuky.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_xacminhchuky.FlatAppearance.BorderSize = 2;
			btn_xacminhchuky.FlatStyle = FlatStyle.Flat;
			btn_xacminhchuky.Image = Properties.Resources.icon_xacminhchuky;
			btn_xacminhchuky.ImageAlign = ContentAlignment.TopLeft;
			btn_xacminhchuky.Location = new Point(22, 202);
			btn_xacminhchuky.Name = "btn_xacminhchuky";
			btn_xacminhchuky.Padding = new Padding(6, 0, 2, 0);
			btn_xacminhchuky.Size = new Size(140, 38);
			btn_xacminhchuky.TabIndex = 44;
			btn_xacminhchuky.Text = "Xác minh";
			btn_xacminhchuky.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_xacminhchuky.UseVisualStyleBackColor = false;
			btn_xacminhchuky.Click += btn_xacminhchuky_Click;
			// 
			// btn_taokhoangaunhien
			// 
			btn_taokhoangaunhien.BackColor = Color.FromArgb(128, 255, 255);
			btn_taokhoangaunhien.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_taokhoangaunhien.FlatAppearance.BorderSize = 2;
			btn_taokhoangaunhien.FlatStyle = FlatStyle.Flat;
			btn_taokhoangaunhien.Image = Properties.Resources.icon_taokhoangaunhien;
			btn_taokhoangaunhien.ImageAlign = ContentAlignment.TopLeft;
			btn_taokhoangaunhien.Location = new Point(22, 70);
			btn_taokhoangaunhien.Name = "btn_taokhoangaunhien";
			btn_taokhoangaunhien.Padding = new Padding(6, 0, 2, 0);
			btn_taokhoangaunhien.Size = new Size(140, 38);
			btn_taokhoangaunhien.TabIndex = 21;
			btn_taokhoangaunhien.Text = "Ngẫu nhiên";
			btn_taokhoangaunhien.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_taokhoangaunhien.UseVisualStyleBackColor = false;
			btn_taokhoangaunhien.Click += btn_taokhoangaunhien_Click;
			// 
			// btn_ky
			// 
			btn_ky.BackColor = Color.FromArgb(255, 128, 0);
			btn_ky.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_ky.FlatAppearance.BorderSize = 2;
			btn_ky.FlatStyle = FlatStyle.Flat;
			btn_ky.Image = Properties.Resources.icon_ky;
			btn_ky.ImageAlign = ContentAlignment.TopLeft;
			btn_ky.Location = new Point(732, 529);
			btn_ky.Name = "btn_ky";
			btn_ky.Padding = new Padding(6, 0, 2, 0);
			btn_ky.Size = new Size(140, 35);
			btn_ky.TabIndex = 22;
			btn_ky.Text = "Ký";
			btn_ky.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_ky.UseVisualStyleBackColor = false;
			btn_ky.Click += btn_ky_Click;
			// 
			// txt_nnk
			// 
			txt_nnk.Location = new Point(76, 483);
			txt_nnk.Name = "txt_nnk";
			txt_nnk.Size = new Size(180, 27);
			txt_nnk.TabIndex = 25;
			// 
			// txt_enk
			// 
			txt_enk.Location = new Point(76, 439);
			txt_enk.Name = "txt_enk";
			txt_enk.Size = new Size(180, 27);
			txt_enk.TabIndex = 24;
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Location = new Point(16, 40);
			label9.Name = "label9";
			label9.Size = new Size(32, 20);
			label9.TabIndex = 23;
			label9.Text = "Enk";
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Location = new Point(16, 84);
			label10.Name = "label10";
			label10.Size = new Size(35, 20);
			label10.TabIndex = 22;
			label10.Text = "Nnk";
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(31, 31, 31);
			panel1.Location = new Point(3, 375);
			panel1.Name = "panel1";
			panel1.Size = new Size(905, 5);
			panel1.TabIndex = 26;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(label9);
			groupBox2.Controls.Add(label10);
			groupBox2.Location = new Point(12, 406);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(274, 117);
			groupBox2.TabIndex = 27;
			groupBox2.TabStop = false;
			groupBox2.Text = "Khóa công khai người khác";
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Location = new Point(536, 423);
			label11.Name = "label11";
			label11.Size = new Size(59, 20);
			label11.TabIndex = 30;
			label11.Text = "Bản mã";
			// 
			// txt_banmanguoikhac
			// 
			txt_banmanguoikhac.Location = new Point(538, 444);
			txt_banmanguoikhac.Multiline = true;
			txt_banmanguoikhac.Name = "txt_banmanguoikhac";
			txt_banmanguoikhac.Size = new Size(174, 71);
			txt_banmanguoikhac.TabIndex = 29;
			// 
			// label12
			// 
			label12.AutoSize = true;
			label12.Location = new Point(314, 423);
			label12.Name = "label12";
			label12.Size = new Size(52, 20);
			label12.TabIndex = 32;
			label12.Text = "Bản rõ";
			// 
			// txt_banrocuaminh
			// 
			txt_banrocuaminh.Location = new Point(314, 446);
			txt_banrocuaminh.Multiline = true;
			txt_banrocuaminh.Name = "txt_banrocuaminh";
			txt_banrocuaminh.Size = new Size(174, 69);
			txt_banrocuaminh.TabIndex = 31;
			// 
			// label13
			// 
			label13.AutoSize = true;
			label13.Font = new Font("Segoe UI", 20F);
			label13.Location = new Point(410, 172);
			label13.Name = "label13";
			label13.Size = new Size(39, 46);
			label13.TabIndex = 33;
			label13.Text = "⬇";
			// 
			// label14
			// 
			label14.AutoSize = true;
			label14.Font = new Font("Segoe UI", 14F);
			label14.Location = new Point(494, 461);
			label14.Name = "label14";
			label14.Size = new Size(38, 32);
			label14.TabIndex = 34;
			label14.Text = "⮕";
			// 
			// txt_banro
			// 
			txt_banro.Location = new Point(286, 98);
			txt_banro.Multiline = true;
			txt_banro.Name = "txt_banro";
			txt_banro.Size = new Size(274, 69);
			txt_banro.TabIndex = 37;
			// 
			// txt_banma
			// 
			txt_banma.Location = new Point(286, 229);
			txt_banma.Multiline = true;
			txt_banma.Name = "txt_banma";
			txt_banma.Size = new Size(274, 69);
			txt_banma.TabIndex = 38;
			// 
			// btn_lamtrongonguoikhac
			// 
			btn_lamtrongonguoikhac.BackColor = Color.FromArgb(224, 224, 224);
			btn_lamtrongonguoikhac.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_lamtrongonguoikhac.FlatAppearance.BorderSize = 2;
			btn_lamtrongonguoikhac.FlatStyle = FlatStyle.Flat;
			btn_lamtrongonguoikhac.Image = Properties.Resources.icon_lamtrongonguoikhac;
			btn_lamtrongonguoikhac.ImageAlign = ContentAlignment.TopLeft;
			btn_lamtrongonguoikhac.Location = new Point(732, 415);
			btn_lamtrongonguoikhac.Name = "btn_lamtrongonguoikhac";
			btn_lamtrongonguoikhac.Padding = new Padding(6, 0, 2, 0);
			btn_lamtrongonguoikhac.Size = new Size(140, 37);
			btn_lamtrongonguoikhac.TabIndex = 39;
			btn_lamtrongonguoikhac.Text = "Làm trống ô";
			btn_lamtrongonguoikhac.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_lamtrongonguoikhac.UseVisualStyleBackColor = false;
			btn_lamtrongonguoikhac.Click += btn_lamtrongonguoikhac_Click;
			// 
			// btn_mahoacuanguoikhac
			// 
			btn_mahoacuanguoikhac.BackColor = Color.FromArgb(255, 255, 128);
			btn_mahoacuanguoikhac.FlatAppearance.BorderColor = Color.FromArgb(31, 31, 31);
			btn_mahoacuanguoikhac.FlatAppearance.BorderSize = 2;
			btn_mahoacuanguoikhac.FlatStyle = FlatStyle.Flat;
			btn_mahoacuanguoikhac.Image = Properties.Resources.icon_mahoacuanguoikhac;
			btn_mahoacuanguoikhac.ImageAlign = ContentAlignment.MiddleLeft;
			btn_mahoacuanguoikhac.Location = new Point(732, 466);
			btn_mahoacuanguoikhac.Name = "btn_mahoacuanguoikhac";
			btn_mahoacuanguoikhac.Padding = new Padding(6, 0, 2, 0);
			btn_mahoacuanguoikhac.Size = new Size(140, 49);
			btn_mahoacuanguoikhac.TabIndex = 28;
			btn_mahoacuanguoikhac.Text = "Mã hóa";
			btn_mahoacuanguoikhac.TextImageRelation = TextImageRelation.ImageBeforeText;
			btn_mahoacuanguoikhac.UseVisualStyleBackColor = false;
			btn_mahoacuanguoikhac.Click += btn_mahoacuanguoikhac_Click;
			// 
			// txt_chukycuaban
			// 
			txt_chukycuaban.Location = new Point(172, 529);
			txt_chukycuaban.Name = "txt_chukycuaban";
			txt_chukycuaban.ReadOnly = true;
			txt_chukycuaban.Size = new Size(540, 27);
			txt_chukycuaban.TabIndex = 41;
			// 
			// label15
			// 
			label15.AutoSize = true;
			label15.Location = new Point(31, 329);
			label15.Name = "label15";
			label15.Size = new Size(122, 20);
			label15.TabIndex = 40;
			label15.Text = "Chữ ký người gửi";
			// 
			// label16
			// 
			label16.AutoSize = true;
			label16.Location = new Point(28, 536);
			label16.Name = "label16";
			label16.Size = new Size(109, 20);
			label16.TabIndex = 42;
			label16.Text = "Chữ ký của bạn";
			// 
			// txt_chukynguoigui
			// 
			txt_chukynguoigui.Location = new Point(172, 322);
			txt_chukynguoigui.Name = "txt_chukynguoigui";
			txt_chukynguoigui.Size = new Size(506, 27);
			txt_chukynguoigui.TabIndex = 43;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label8.Location = new Point(364, 20);
			label8.Name = "label8";
			label8.Size = new Size(196, 38);
			label8.TabIndex = 17;
			label8.Text = "MÃ HÓA RSA";
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			CancelButton = btn_thoat;
			ClientSize = new Size(903, 576);
			Controls.Add(label8);
			Controls.Add(btn_ky);
			Controls.Add(txt_chukynguoigui);
			Controls.Add(label16);
			Controls.Add(txt_chukycuaban);
			Controls.Add(label15);
			Controls.Add(btn_lamtrongonguoikhac);
			Controls.Add(txt_banma);
			Controls.Add(txt_banro);
			Controls.Add(label14);
			Controls.Add(label13);
			Controls.Add(label12);
			Controls.Add(txt_banrocuaminh);
			Controls.Add(label11);
			Controls.Add(txt_banmanguoikhac);
			Controls.Add(btn_mahoacuanguoikhac);
			Controls.Add(txt_enk);
			Controls.Add(txt_nnk);
			Controls.Add(panel1);
			Controls.Add(btn_giaima);
			Controls.Add(btn_mahoa);
			Controls.Add(label7);
			Controls.Add(label6);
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
			Controls.Add(groupBox2);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "Form1";
			Text = "Mã hóa RSA [v0.01]";
			Load += Form1_Load;
			groupBox1.ResumeLayout(false);
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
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
		private Label label6;
		private Label label7;
		private Button btn_taokhoa;
		private Button btn_mahoa;
		private Button btn_giaima;
		private Button btn_xemkhoa;
		private Button btn_lamtrongo;
		private GroupBox groupBox1;
		private Button btn_taokhoangaunhien;
		private TextBox txt_nnk;
		private TextBox txt_enk;
		private Label label9;
		private Label label10;
		private Panel panel1;
		private GroupBox groupBox2;
		private Label label11;
		private TextBox txt_banmanguoikhac;
		private Label label12;
		private TextBox txt_banrocuaminh;
		private Label label13;
		private Label label14;
		private TextBox txt_banro;
		private TextBox txt_banma;
		private Button btn_lamtrongonguoikhac;
		private Button btn_mahoacuanguoikhac;
		private Button btn_ky;
		private TextBox txt_chukycuaban;
		private Label label15;
		private Label label16;
		private TextBox txt_chukynguoigui;
		private Button btn_xacminhchuky;
		private Button btn_thoat;
		private Label label8;
	}
}
