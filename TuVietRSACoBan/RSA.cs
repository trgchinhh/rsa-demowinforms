using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TuVietRSACoBan {
	internal class RSA {
		public BigInteger P, Q, N, Phi, E, D;
		public BigInteger Enk, Nnk;
		private Random random = new Random();

		public void DatKhoaCongKhai(BigInteger enk, BigInteger nnk) {
			this.Enk = enk;
			this.Nnk = nnk;
		}

		public void TaoKhoaNgauNhien() {
			this.P = 0;
			this.Q = 0;
			while (!KtraSNT_MillerRabin(this.P)) {
				this.P = random.NextInt64(100000, 10000000000000000);
			}
			while (!KtraSNT_MillerRabin(this.Q)) {
				this.Q = random.NextInt64(100000, 10000000000000000);
				if(this.Q == this.P) {
					this.Q = 0;
					continue;
				}
			}
			this.TaoKhoa(this.P, this.Q);
		}

		public string KyTen(string banro) {
			List<string> danhsachchu = new List<string>();
			foreach(char c in banro) {
				danhsachchu.Add(LuyThua(c, this.D, this.N).ToString());
			}
			return string.Join(" ", danhsachchu);
		}

		public bool XacMinhChuKy(string banro, string chuky, BigInteger e, BigInteger n) {
			string[] danhsachtach = chuky.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if(danhsachtach.Length != banro.Length) {
				return false;
			}
			for(int i = 0; i < danhsachtach.Length; i++) {
				BigInteger s;
				if (!BigInteger.TryParse(danhsachtach[i], out s)) {
					return false;
				}
				if(LuyThua(s, this.E, this.N) != banro[i]) {
					return false;
				}
			}
			return true;
		}

		//public bool LaSoNguyenTo(BigInteger x) {
		//	if (x < 2) return false;
		//	for(BigInteger i = 2; i <= Math.Sqrt(x); i++) {
		//		if(x % i == 0) return false;
		//	}
		//	return true;
		//}

		// dùng hàm tạo snt cực lớn của Miller Rabin để sinh snt nhanh 
		public bool KtraSNT_MillerRabin(BigInteger n, int k = 20) {
			if (n < 2) {
				return false;
			}
			if (n == 2 || n == 3) {
				return true;
			}
			if (n % 2 == 0) {
				return false;
			}
			BigInteger d = n - 1;
			int s = 0;
			while (d % 2 == 0) {
				d /= 2;
				s++;
			}
			for (int i = 0; i < k; i++) {
				BigInteger a = random.Next(2, int.MaxValue) % (n - 3) + 2;
				BigInteger x = BigInteger.ModPow(a, d, n);
				if (x == 1 || x == n - 1) {
					continue;
				}
				bool hopSo = true;
				for (int r = 1; r < s; r++) {
					x = BigInteger.ModPow(x, 2, n);
					if (x == n - 1) {
						hopSo = false;
						break;
					}
				}
				if (hopSo) {
					return false;
				}
			}
			return true;
		}

		public BigInteger GCD(BigInteger a, BigInteger b) {
			while(b != 0) {
				BigInteger t = a % b;
				a = b;
				b = t;
			}
			return a;
		}

		//public BigInteger LuyThua(BigInteger coso, BigInteger mu, BigInteger mod) {
		//	BigInteger kq = 1;
		//	coso %= mod;
		//	for(BigInteger i = 0; i < mu; i++) {
		//		kq = (kq * coso) % mod;
		//	}
		//	return kq;
		//}

		public BigInteger LuyThua(BigInteger coSo, BigInteger mu, BigInteger mod) {
			return (BigInteger)BigInteger.ModPow(coSo, mu, mod);
		}

		public BigInteger TimD(BigInteger e, BigInteger phi) {
			BigInteger r0 = phi;
			BigInteger r1 = e;
			BigInteger t0 = 0;
			BigInteger t1 = 1;
			while (r1 != 0) {
				BigInteger q = r0 / r1;
				BigInteger tmp = t0 - q * t1;
				t0 = t1;
				t1 = tmp;
				tmp = r0 - q * r1;
				r0 = r1;
				r1 = tmp;
			}
			if (t0 < 0) {
				t0 += phi;
			}
			return t0;
		}

		public bool TaoKhoa(BigInteger p, BigInteger q) {
			if (!KtraSNT_MillerRabin(p) || !KtraSNT_MillerRabin(q) || p == q){
				return false;
			}
			this.P = p;
			this.Q = q;
			this.N = p * q;
			this.Phi = (p - 1) * (q - 1);
			this.E = 2;
			while(GCD(this.E, this.Phi) != 1) {
				this.E++;
			}
			//this.D = 1;
			//while((this.E * this.D) % this.Phi != 1) {
			//	this.D++;
			//}
			D = TimD(E, Phi);
			return true;
		}

		public string MaHoa(string banro) {
			List<string> danhsachchu = new List<string>();
			foreach(char c in banro) {
				danhsachchu.Add(LuyThua(c, E, N).ToString());
			}
			return string.Join(" ", danhsachchu);
		}

		public string MaHoaCuaNguoiKhac(string banro, BigInteger e, BigInteger n) {
			List<string> danhsachchu = new List<string>();
			foreach (char c in banro) {
				danhsachchu.Add(LuyThua(c, e, n).ToString());
			}
			return string.Join(" ", danhsachchu);
		}

		public string GiaiMa(string banma) {
			string ketqua = "";
			string[] danhsachtach = banma.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach(string s in danhsachtach) {
				ketqua += (char)LuyThua(BigInteger.Parse(s), D, N);
			}
			return ketqua;
		}
	}
}
