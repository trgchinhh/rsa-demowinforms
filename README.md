# Demo Mã Hóa RSA bằng WinForms

Chương trình nhỏ dùng Winform dựng UI mô phỏng cách tính và dùng những thành phần của mã hóa RSA.

## Sự ra đời của mã hóa RSA
- Thông thường những mật mã cơ bản chúng ta biết như Ceaser, Playfair, Vigenère, DES, AES đều thuộc loại mã hóa đối xứng (dùng 1 key cho mã hóa và giải mã). Nhưng như thế sẽ rất dễ lộ khóa. Câu hỏi đặt ra là làm thế nào để chia sẽ khóa công khai nhưng không thể để hacker có thể dịch ngược lại được bản rõ. Đó là sự ra đời của mã hóa bất đối xứng RSA.

## Vậy mã hóa RSA là gì ?
- Là mã hóa thuộc nhóm mã hóa bất đối xứng, dựa trên 1 cặp khóa gồm `public key` (khóa công khai) và `private/secret key` (khóa bí mật). Khóa công khai dùng để mã hóa nội dung ra bản mã và khóa bí mật dùng để giải mã nội dung thành bản rõ.
- VD: Chinh muốn gửi nội dung cho Bảo. Chinh lấy khóa công khai của Bảo mã hóa dữ liệu, sau đó gửi bản mã cho Bảo. Bảo giữ khóa bí mật giải mã ngược lại thành bản rõ. Nếu có ai cố gắng lấy bản mã thì khó có thể dịch ngược lại được (chỉ có khóa bí mật mới có thể giải mã)
- Nhưng điểm yếu của nó là khóa bí mật, ai cũng có thể gửi nội dung nên không chắc có phải là đúng người gửi hay không 
- VD: Chinh gửi nội dung cho Bảo, nhưng An (người thứ 3) giả làm Chinh nhắn cho Bảo, thì làm sao Bảo có thể biết được là Chinh hay người khác gửi
- Đó là lúc đưa chữ ký số vào.

## Vậy chữ ký là gì ?
- Là ký vào nội dung theo chiều ngược lại với mã hóa của cặp khóa. Ký bằng khóa bí mật và xác minh bằng khóa công khai 
- Quay lại VD nảy: An là người thứ 3 (giả Chinh) gửi cho Bảo. Lúc này không chỉ gửi bản mã, mà còn phải gửi chữ ký theo nội dung đó. Đối chứng trong chữ ký khóa bí mật của An không khớp với khóa công khai của Chinh, nên chữ ký không hợp lệ.
- Nhờ vậy ai cũng kiểm tra được, nhưng chỉ chủ khóa mới tạo ra được chữ ký mà không ai làm giả được

## Công thức RSA 
### Sinh khóa gồm các thành phần 
- 2 số nguyên tố lớn P và Q
- Tính N = P x Q
- Tính Phi(n) = (P-1)(Q-1)
- Chọn E sao cho 1 < E < Phi(n) và UCLN(E, Phi(n)) = 1 (Thường E = 65537)
- Tính D sao cho D x E Mod(Phi(n)) = 1
- Khóa công khai: (E, N)
- Khóa bí mật: (D, N)

### Mã hóa và giải mã
- Mã hóa: C = M^E mod N
- Giải mã: M = C^D mod N

## Lưu ý 
- Chương trình này chỉ là mô phỏng cách hoạt động của RSA, không dùng cho thực tế vì N P Q ở đây rất nhỏ so với RSA thực tế dùng khóa rất dài 
- Chương trình này bị phá bằng đoạn Python nhỏ dưới đây 
```python
from sympy import factorint

c = """<Để bản mã>"""
c = list(map(int, c.split()))
n = <Điền n>
e = <Điền n> 
d = None   

if d is None:
    f = factorint(n)
    phi = 1
    for p, k in f.items():
        phi *= (p - 1) * p ** (k - 1)
    d = pow(e, -1, phi)

print("".join(chr(pow(x, d, n)) for x in c))
```

![demo ảnh](img/demo-rsa-4.png)

## Tác giả
**Nguyễn Trường Chinh (NTC++)**<br>
**GitHub:** [https://github.com/trgchinhh](https://github.com/trgchinhh)

---

> 📌 Dự án nhỏ được phát triển với mục đích học tập và nghiên cứu. Mọi góp ý và đóng góp đều được hoan nghênh. Nếu thấy hữu ích thì cho mình xin 1 sao cho repo này !!!