using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Reporting;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("Register"), NonParallelizable]
public sealed class RegisterTests : BaseTest
{
    private const string ExistingDemoPhone = "0991111103";
    private static readonly object AutotestSync = new();
    private static string? _registeredAutotestGmail;
    private static string? _registeredAutotestPhone;

    private (string Phone, string Gmail) EnsureRegisteredAutotestAccount()
    {
        lock (AutotestSync)
        {
            if (!string.IsNullOrWhiteSpace(_registeredAutotestGmail) && !string.IsNullOrWhiteSpace(_registeredAutotestPhone))
                return (_registeredAutotestPhone, _registeredAutotestGmail);

            var stamp = DateTime.UtcNow.ToString("MMddHHmmss");
            var rnd = Random.Shared.Next(10, 99);
            var phone = $"09{stamp[^6..]}{rnd}";
            var gmail = $"autotest.lab8.{stamp}{rnd}@gmail.com";
            var pw = $"AutoTest@{stamp}!";

            var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
                .MoTrang()
                .DienForm($"AUTOTEST Lab8 {stamp}", phone, gmail, pw, pw)
                .BamDangKy();

            Assert.That(page.Url, Does.Contain("/Account/Login"), "Dang ky tai khoan AUTOTEST phai chuyen ve /Account/Login.");
            var msg = page.LayThongBaoThanhCong();
            Assert.That(msg, Does.Contain("Đăng ký thành công. Bạn có thể đăng nhập."));

            _registeredAutotestPhone = phone;
            _registeredAutotestGmail = gmail;
            TestReportCollector.RecordCreatedAccount($"AUTOTEST Lab8 {stamp} | SĐT={phone} | Gmail={gmail}");
            return (phone, gmail);
        }
    }

    [Test]
    [Description("Dang ky tai khoan hop le voi tien to AUTOTEST, Gmail va SDT 10 so ngau nhien")]
    [TestMeta("REG_01", "Đăng ký", "UC03 - Đăng ký tài khoản hợp lệ", "Positive", "P0",
        "Chưa đăng nhập",
        "1. Mở /Account/Register\n2. Nhập họ tên AUTOTEST, SĐT 10 số & Gmail ngẫu nhiên, mật khẩu >= 8 ký tự\n3. Bấm Đăng ký",
        "AUTOTEST + SĐT/Gmail ngẫu nhiên",
        "Chuyển về /Account/Login kèm thông báo 'Đăng ký thành công. Bạn có thể đăng nhập.'",
        "Chức năng Đăng ký — Ca hợp lệ")]
    public void REG_01_DangKyHopLe_ChuyenVeLoginVaHienThongBaoThanhCong()
    {
        var (phone, gmail) = EnsureRegisteredAutotestAccount();
        SetActualResult($"Đã đăng ký tài khoản AUTOTEST ({phone}, {gmail}) và chuyển về /Account/Login.");
    }

    [Test]
    [Description("Bo trong tung truong bat buoc (Ho ten, SDT, Email, Mat khau) hien loi dung truong")]
    [TestMeta("REG_02", "Đăng ký", "UC03 - Validation bỏ trống trường bắt buộc", "Negative", "P1",
        "Mở /Account/Register",
        "Lần lượt bỏ trống HoVaTen, SoDienThoai, Email, Password (dùng SĐT đã tồn tại khi SĐT không trống) và bấm Đăng ký",
        "Các tổ hợp bỏ trống 1 trường bắt buộc",
        "Ở lại /Account/Register và hiển thị lỗi tại [data-valmsg-for] đúng trường bị bỏ trống",
        "Chức năng Đăng ký — Validation bắt buộc")]
    public void REG_02_BoTrongTungTruongBatBuoc_HienLoiDungTruong()
    {
        var cases = new[]
        {
            (Field: "HoVaTen", Name: "", Phone: ExistingDemoPhone, Email: "autotest.empty@gmail.com", Pw: "Abcd@1234"),
            (Field: "SoDienThoai", Name: "AUTOTEST Empty", Phone: "", Email: "autotest.empty@gmail.com", Pw: "Abcd@1234"),
            (Field: "Email", Name: "AUTOTEST Empty", Phone: ExistingDemoPhone, Email: "", Pw: "Abcd@1234"),
            (Field: "Password", Name: "AUTOTEST Empty", Phone: ExistingDemoPhone, Email: "autotest.empty@gmail.com", Pw: "")
        };

        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
        foreach (var c in cases)
        {
            page.MoTrang()
                .DienForm(c.Name, c.Phone, c.Email, c.Pw, c.Pw)
                .BamDangKy(goiPostServer: false);

            Assert.That(page.Url, Does.Contain("/Account/Register"));
            Assert.That(page.LayLoiTruong(c.Field), Is.Not.Empty, $"Phai hien loi cho truong '{c.Field}' khi bo trong.");
        }

        SetActualResult("Cả 4 trường bắt buộc (HoVaTen, SoDienThoai, Email, Password) đều báo lỗi đúng vị trí khi bỏ trống.");
    }

    [Test]
    [Description("SDT sai dinh dang (9 so, 11 so, khong bat dau bang 0, co chu) tu SQLite bi tu choi")]
    [TestMeta("REG_03", "Đăng ký", "UC03 - Validation định dạng SĐT", "Boundary", "P1",
        "Mở /Account/Register",
        "Nhập từng SĐT sai định dạng từ SQLite RegisterPhoneCases và bấm Đăng ký",
        "091234567, 09123456789, 1912345678, 09123abcde",
        "Ở lại /Account/Register, [data-valmsg-for='SoDienThoai'] = 'Số điện thoại gồm 10 chữ số, bắt đầu bằng 0.'",
        "Chức năng Đăng ký — Validation SĐT")]
    public void REG_03_SoDienThoaiSaiDinhDang_HienThongBaoLoiDung()
    {
        var cases = DatabaseTestDataReader.LoadRegisterPhoneCases();
        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        foreach (var c in cases)
        {
            page.MoTrang()
                .DienForm("AUTOTEST Phone", c.Phone, "autotest.phone@gmail.com", "Abcd@1234", "Abcd@1234")
                .BamDangKy(goiPostServer: false);

            Assert.That(page.Url, Does.Contain("/Account/Register"));
            Assert.That(page.LayLoiTruong("SoDienThoai"), Is.EqualTo("Số điện thoại gồm 10 chữ số, bắt đầu bằng 0."), c.GhiChu);
        }

        SetActualResult($"Tất cả {cases.Count} ca SĐT sai định dạng đều bị chặn với đúng thông báo tiếng Việt.");
    }

    [Test]
    [Description("Email khong phai Gmail hoac co khoang trang o giua bi chan (dung SDT da ton tai de tranh tao rac)")]
    [TestMeta("REG_04", "Đăng ký", "UC03 - Validation chỉ nhận Gmail", "Negative", "P1",
        "Mở /Account/Register",
        "Nhập từng email sai từ SQLite RegisterEmailCases kèm SĐT đã tồn tại 0991111103",
        "yahoo.com, outlook.com, thiếu @, 'test user@gmail.com'",
        "Ở lại /Account/Register, [data-valmsg-for='Email'] = 'Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)'",
        "Chức năng Đăng ký — Validation Gmail")]
    public void REG_04_EmailKhongPhaiGmail_BiChanDungThongBao()
    {
        var cases = DatabaseTestDataReader.LoadRegisterEmailCases();
        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        foreach (var c in cases)
        {
            page.MoTrang()
                .DienForm("AUTOTEST Email", ExistingDemoPhone, c.Email, "Abcd@1234", "Abcd@1234")
                .BamDangKy(goiPostServer: false);

            Assert.That(page.Url, Does.Contain("/Account/Register"));
            Assert.That(page.LayLoiTruong("Email"), Is.EqualTo("Vui lòng nhập địa chỉ Gmail hợp lệ (example@gmail.com)"), c.GhiChu);
        }

        SetActualResult($"Cả {cases.Count} email không hợp lệ (kể cả khoảng trắng ở giữa) đều bị chặn đúng thông báo.");
    }

    [Test]
    [Description("Bien mat khau 7 ky tu va 129 ky tu: kiem tra maxlength=128 tren DOM va validation server")]
    [TestMeta("REG_05", "Đăng ký", "UC03 - Biên mật khẩu 7 và 129 ký tự", "Boundary", "P1",
        "Mở /Account/Register",
        "1. Nhập 7 ký tự -> kiểm tra lỗi\n2. Kiểm tra maxlength=128 trên #Password với 129 ký tự (không submit)\n3. Bỏ maxlength bằng JS + dùng SĐT đã tồn tại 0991111103 + gửi 129 ký tự kiểm tra validation server",
        "7 ký tự & 129 ký tự + SĐT 0991111103",
        "7 ký tự báo lỗi; DOM maxlength=128 cắt còn 128; server từ chối 129 ký tự với 'Mật khẩu phải từ 8 đến 128 ký tự.'",
        "Chức năng Đăng ký — Biên độ dài mật khẩu")]
    public void REG_05_BienMatKhau7Va129KyTu_BiTuChoiDungQuyTac()
    {
        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        // 1. 7 ky tu
        page.MoTrang()
            .DienForm("AUTOTEST Pw7", ExistingDemoPhone, "autotest.pw7@gmail.com", "Abc@123", "Abc@123")
            .BamDangKy(goiPostServer: false);
        Assert.That(page.LayLoiTruong("Password"), Is.EqualTo("Mật khẩu phải từ 8 đến 128 ký tự."));

        // 2. Kiem tra maxlength=128 tren DOM (khong submit)
        page.MoTrang();
        var maxLen = page.LayThuocTinhMaxLengthMatKhau();
        var pw129 = new string('A', 129);
        page.DienForm("AUTOTEST Pw129", ExistingDemoPhone, "autotest.pw129@gmail.com", pw129, pw129);
        if (maxLen == "128")
        {
            Assert.That(page.LayGiaTriMatKhauHienTai().Length, Is.EqualTo(128),
                "Khi #Password co maxlength=128, o nhap chi duoc nhan toi da 128 ky tu.");
        }

        // 3. Bo maxlength bang JS + dung SDT da ton tai de thu validation server
        page.MoTrang()
            .BoGioiHanMaxLengthMatKhau()
            .BoValidationClientDeTestServer()
            .DienForm("AUTOTEST Pw129Srv", ExistingDemoPhone, "autotest.pw129@gmail.com", pw129, pw129)
            .BamDangKy(goiPostServer: true);

        Assert.That(page.Url, Does.Contain("/Account/Register"));
        Assert.That(page.LayLoiTruong("Password"), Is.EqualTo("Mật khẩu phải từ 8 đến 128 ký tự."));
        SetActualResult($"7 ký tự bị chặn; DOM maxlength='{maxLen}' cắt 129→128; bỏ maxlength server chặn 129 ký tự đúng thông báo.");
    }

    [Test]
    [Description("Bien mat khau hop le 8 ky tu va 128 ky tu khong phat sinh loi Password (dung SDT da ton tai)")]
    [TestMeta("REG_06", "Đăng ký", "UC03 - Biên mật khẩu hợp lệ 8 & 128 ký tự", "Boundary", "P2",
        "Mở /Account/Register",
        "Gửi mật khẩu 8 ký tự và 128 ký tự kèm SĐT đã tồn tại 0991111103 để không tạo rác DB",
        "8 ký tự & 128 ký tự + SĐT 0991111103",
        "Trường Password không có lỗi validation",
        "Chức năng Đăng ký — Biên hợp lệ mật khẩu")]
    public void REG_06_BienMatKhau8Va128KyTu_KhongBaoLoiMatKhau()
    {
        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);
        foreach (var len in new[] { 8, 128 })
        {
            var pw = new string('B', len);
            page.MoTrang()
                .DienForm($"AUTOTEST Pw{len}", ExistingDemoPhone, $"autotest.pw{len}@gmail.com", pw, pw)
                .BamDangKy(goiPostServer: true);

            Assert.That(page.Url, Does.Contain("/Account/Register"));
            Assert.That(page.LayLoiTruong("Password"), Is.Empty, $"Mat khau {len} ky tu hop le khong duoc bao loi Password.");
        }

        SetActualResult("Cả 2 biên hợp lệ (8 và 128 ký tự) đều không phát sinh lỗi Password.");
    }

    [Test]
    [Description("Xac nhan mat khau sai hien 'Mat khau xac nhan khong khop.'")]
    [TestMeta("REG_07", "Đăng ký", "UC03 - Xác nhận mật khẩu không khớp", "Negative", "P1",
        "Mở /Account/Register",
        "Nhập Password khác ConfirmPassword kèm SĐT đã tồn tại 0991111103 và bấm Đăng ký",
        "Password='Abcd@1234', ConfirmPassword='Abcd@5678'",
        "[data-valmsg-for='ConfirmPassword'] = 'Mật khẩu xác nhận không khớp.'",
        "Chức năng Đăng ký — Xác nhận mật khẩu")]
    public void REG_07_XacNhanMatKhauKhongKhop_HienThongBaoLoi()
    {
        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .DienForm("AUTOTEST Confirm", ExistingDemoPhone, "autotest.confirm@gmail.com", "Abcd@1234", "Abcd@5678")
            .BamDangKy(goiPostServer: false);

        Assert.That(page.Url, Does.Contain("/Account/Register"));
        Assert.That(page.LayLoiTruong("ConfirmPassword"), Is.EqualTo("Mật khẩu xác nhận không khớp."));
        SetActualResult("Hiển thị đúng 'Mật khẩu xác nhận không khớp.'");
    }

    [Test]
    [Description("Trung SDT (0991111103) va trung Gmail AUTOTEST da dang ky (doc lap thu tu chay)")]
    [TestMeta("REG_08", "Đăng ký", "UC03 - Trùng SĐT và trùng Gmail đã đăng ký", "Negative", "P1",
        "Có SĐT 0991111103 và Gmail AUTOTEST đã đăng ký (tự tạo/dùng lại độc lập)",
        "1. Đăng ký trùng SĐT 0991111103\n2. Đăng ký trùng Gmail AUTOTEST vừa có",
        "SĐT=0991111103; Gmail=AUTOTEST đã đăng ký",
        "Báo 'Số điện thoại đã được sử dụng.' và 'Email đã được sử dụng.'",
        "Chức năng Đăng ký — Kiểm tra trùng lặp")]
    public void REG_08_TrungSdtVaTrungGmailAutotest_HienThongBaoTrung()
    {
        var (_, existingGmail) = EnsureRegisteredAutotestAccount();
        var page = new RegisterPage(Driver, Config.BaseUrl, Config.TimeoutSeconds);

        // 1. Trung SDT
        page.MoTrang()
            .DienForm("AUTOTEST DupPhone", ExistingDemoPhone, $"autotest.dup.{Random.Shared.Next(1000, 9999)}@gmail.com", "Abcd@1234", "Abcd@1234")
            .BamDangKy(goiPostServer: true);
        Assert.That(page.Url, Does.Contain("/Account/Register"));
        Assert.That(page.LayLoiTruong("SoDienThoai"), Is.EqualTo("Số điện thoại đã được sử dụng."));

        // 2. Trung Gmail AUTOTEST
        var randomPhone = $"098{Random.Shared.Next(1000000, 9999999)}";
        page.MoTrang()
            .DienForm("AUTOTEST DupEmail", randomPhone, existingGmail, "Abcd@1234", "Abcd@1234")
            .BamDangKy(goiPostServer: true);
        Assert.That(page.Url, Does.Contain("/Account/Register"));
        Assert.That(page.LayLoiTruong("Email"), Is.EqualTo("Email đã được sử dụng."));

        SetActualResult($"Đã kiểm chứng trùng SĐT ({ExistingDemoPhone}) và trùng Gmail AUTOTEST ({existingGmail}).");
    }
}
