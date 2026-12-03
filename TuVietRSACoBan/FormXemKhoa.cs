using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TuVietRSACoBan {
	public partial class FormXemKhoa : Form {
		RSA rsa;
		public FormXemKhoa(RSA rsa) {
			InitializeComponent();
			this.rsa = rsa;
			this.HienKhoa();
		}

		private void HienKhoa() {
			txt_p.Text = rsa.P.ToString();
			txt_q.Text = rsa.Q.ToString();
			txt_n.Text = rsa.N.ToString();
			txt_e.Text = rsa.E.ToString();
			txt_d.Text = rsa.D.ToString();
			txt_khoacongkhai.Text = rsa.E.ToString() + " ; " + rsa.N.ToString();
			txt_khoabimat.Text = rsa.D.ToString() + " ; " + rsa.N.ToString();
		}

		private void btn_quaylai_Click(object sender, EventArgs e) {
			this.Close();
		}
	}
}
