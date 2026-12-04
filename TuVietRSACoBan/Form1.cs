using System.Numerics;

namespace TuVietRSACoBan {
	public partial class Form1 : Form {
		RSA rsa = new RSA();
		bool dataokhoa = false;

		public Form1() {
			InitializeComponent();
			btn_xemkhoa.Enabled = false;
		}

		private bool Kiemtranhapdupvaq() {
			if (txt_p.Text == "" || txt_q.Text == "") {
				return false;
			}
			return true;
		}

		private void btn_taokhoa_Click(object sender, EventArgs e) {
			if (!Kiemtranhapdupvaq()) {
				MessageBox.Show(
					"Vui lòng nhập đủ P và Q để tạo khóa",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!BigInteger.TryParse(txt_p.Text, out BigInteger P) || !BigInteger.TryParse(txt_q.Text, out BigInteger Q)) {
				MessageBox.Show(
					"Vui lòng nhập P và Q là số nguyên tố",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!rsa.KtraSNT_MillerRabin(P) || !rsa.KtraSNT_MillerRabin(Q)) {
				MessageBox.Show(
					"Vui lòng nhập P và Q là số nguyên tố",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!rsa.TaoKhoa(P, Q)) {
				MessageBox.Show(
					"P và Q phải là 2 số nguyên tố khác nhau",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			txt_n.Text = rsa.N.ToString();
			txt_e.Text = rsa.E.ToString();
			txt_d.Text = rsa.D.ToString();
			this.dataokhoa = true;
			txt_chukycuaban.Text = "";
			MessageBox.Show(
				$"Đã tạo xong cặp khóa\n  - Công khai: ({rsa.E} , {rsa.N})\n  - Bí mật: ({rsa.D} , {rsa.N})",
				"Thông báo",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information
			);
			btn_xemkhoa.Enabled = true;
		}

		private void btn_mahoa_Click(object sender, EventArgs e) {
			if (txt_banro.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập bản rõ trước khi mã hóa",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!dataokhoa) {
				MessageBox.Show(
					"Chưa có khóa. Vui lòng tạo khóa trước khi mã hóa",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			txt_banma.Text = rsa.MaHoa(txt_banro.Text);
		}

		private void btn_giaima_Click(object sender, EventArgs e) {
			if (txt_banma.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập bản mã trước khi giải mã",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!dataokhoa) {
				MessageBox.Show(
					"Chưa có khóa. Vui lòng tạo khóa trước khi mã hóa",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			txt_banro.Text = rsa.GiaiMa(txt_banma.Text);
		}

		private void btn_thoat_Click(object sender, EventArgs e) {
			DialogResult luachon = MessageBox.Show(
				"Bạn có chắc muốn thoát chương trình",
				"Thông báo",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question
			);
			if (luachon == DialogResult.Yes) {
				this.Close();
			}
		}

		private void btn_lamtrongo_Click(object sender, EventArgs e) {
			txt_p.Text = "";
			txt_q.Text = "";
			txt_n.Text = "";
			txt_e.Text = "";
			txt_d.Text = "";
			txt_banro.Text = "";
			txt_banma.Text = "";
			txt_chukynguoigui.Text = "";
			txt_chukycuaban.Text = "";
		}

		private void btn_xemkhoa_Click(object sender, EventArgs e) {
			if (!dataokhoa) {
				MessageBox.Show(
					"Chưa có khóa. Vui lòng tạo khóa trước",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			//MessageBox.Show(
			//	$"CẶP KHÓA HIỆN TẠI\n" +
			//	$"\n  - Công khai: ({rsa.E} , {rsa.N})" +
			//	$"\n  - Bí mật: ({rsa.D} , {rsa.N})" +
			//	$"\n  - P: {rsa.P}" +
			//	$"\n  - Q: {rsa.Q}" +
			//	$"\n  - N: {rsa.N}" +
			//	$"\n  - E: {rsa.E}" +
			//	$"\n  - D: {rsa.D}",
			//	"Thông báo",
			//	MessageBoxButtons.OK,
			//	MessageBoxIcon.Information
			//);
			FormXemKhoa formxemkhoa = new FormXemKhoa(rsa);
			formxemkhoa.ShowDialog();
		}

		private void btn_taokhoangaunhien_Click(object sender, EventArgs e) {
			rsa.TaoKhoaNgauNhien();
			txt_p.Text = rsa.P.ToString();
			txt_q.Text = rsa.Q.ToString();
			txt_n.Text = rsa.N.ToString();
			txt_e.Text = rsa.E.ToString();
			txt_d.Text = rsa.D.ToString();
			this.dataokhoa = true;
			txt_chukycuaban.Text = "";
			btn_xemkhoa.Enabled = true;
			MessageBox.Show(
				$"Đã tạo xong cặp khóa\n  - Công khai: ({rsa.E} , {rsa.N})\n  - Bí mật: ({rsa.D} , {rsa.N})",
				"Thông báo",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information
			);
		}

		private void btn_mahoacuanguoikhac_Click(object sender, EventArgs e) {
			if (txt_enk.Text == "" || txt_nnk.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập đủ E và N (khóa người muốn mã hóa thông tin)",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!BigInteger.TryParse(txt_enk.Text, out BigInteger Enk)
				|| !BigInteger.TryParse(txt_nnk.Text, out BigInteger Nnk)) {
				MessageBox.Show(
					"E và N phải là số nguyên",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (Enk <= 1 || Nnk <= 1 || Enk >= Nnk) {
				MessageBox.Show(
					"E và N không hợp lệ (cần 1 < E < N)",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (txt_banrocuaminh.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập thông tin muốn mã hóa",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			txt_banmanguoikhac.Text = rsa.MaHoaCuaNguoiKhac(txt_banrocuaminh.Text, Enk, Nnk);
		}

		private void btn_lamtrongonguoikhac_Click(object sender, EventArgs e) {
			txt_enk.Text = "";
			txt_nnk.Text = "";
			txt_banmanguoikhac.Text = "";
			txt_banrocuaminh.Text = "";
		}

		private void btn_ky_Click(object sender, EventArgs e) {
			if (!dataokhoa) {
				MessageBox.Show(
					"Vui lòng tạo khóa trước khi ký",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (txt_banrocuaminh.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập nội dung cần ký",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			txt_chukycuaban.Text = rsa.KyTen(txt_banrocuaminh.Text);
		}

		private void btn_xacminhchuky_Click(object sender, EventArgs e) {
			if (txt_enk.Text == "" || txt_nnk.Text == "") {
				MessageBox.Show(
					"Vui lòng nhập đủ E và N (khóa người muốn mã hóa thông tin)",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (!BigInteger.TryParse(txt_enk.Text, out BigInteger Enk)
				|| !BigInteger.TryParse(txt_nnk.Text, out BigInteger Nnk)) {
				MessageBox.Show(
					"E và N phải là số nguyên",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (Enk <= 1 || Nnk <= 1 || Enk >= Nnk) {
				MessageBox.Show(
					"E và N không hợp lệ (cần 1 < E < N)",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (txt_banro.Text == "" || txt_chukynguoigui.Text == "") {
				MessageBox.Show(
					"Vui lòng giải mã ra bản rõ và nhập chữ ký người gửi",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
				return;
			}
			if (rsa.XacMinhChuKy(txt_banro.Text, txt_chukynguoigui.Text, Enk, Nnk)) {
				MessageBox.Show(
					"Chữ ký hợp lệ",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information
				);
			}
			else {
				MessageBox.Show(
					"Chữ ký không hợp lệ",
					"Thông báo",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}

		private void Form1_Load(object sender, EventArgs e) {
			// MessageBox.Show(
			// 	"Chào mừng bạn quay trở lại",
			// 	"Thông báo",
			// 	MessageBoxButtons.OK,
			// 	MessageBoxIcon.Information
			// );
		}
	}
}
