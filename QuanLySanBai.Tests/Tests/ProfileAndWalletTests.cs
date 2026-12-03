using NUnit.Framework;
using QuanLySanBai.Tests.Core;
using QuanLySanBai.Tests.Data;
using QuanLySanBai.Tests.Pages;
using QuanLySanBai.Tests.Utilities;

namespace QuanLySanBai.Tests.Tests;

[TestFixture, Category("ProfileWallet")]
public sealed class ProfileAndWalletTests : BaseTest
{
    [Test]
    [Description("Mo /Account/Profile hien thi dung thong tin tai khoan khach hang dang dang nhap")]
    [TestMeta("PROFILE_01", "Hồ sơ & Ví", "UC06 - Xem hồ sơ cá nhân", "Positive", "P1",
        "Đã đăng nhập tài khoản Khách hàng (0991111103)",
        "1. Mở /Account/Profile\n2. Kiểm tra giá trị #HoVaTen, #SoDienThoai, #Email",
        "Tài khoản khách hàng demo 0991111103",
        "Hiển thị đúng SĐT 0991111103, Email customer@qlsb.example.test và Họ tên không rỗng",
        "Chức năng Hồ sơ cá nhân — Hiển thị dữ liệu")]
    public void PROFILE_01_MoHoSoCaNhan_HienThiDungThongTin()
    {
        var cred = RequireCredentialOrBlock(DemoRole.Customer);
        LoginWithCachedSession(DemoRole.Customer);

        var profilePage = new ProfilePage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        Assert.That(profilePage.LayHoVaTen(), Is.Not.Empty);
        Assert.That(profilePage.LaySoDienThoai(), Is.EqualTo(cred.Login));
        Assert.That(profilePage.LayEmail(), Is.EqualTo(cred.Email));
        SetActualResult($"Hồ sơ hiển thị đúng: '{profilePage.LayHoVaTen()}' | {cred.Login} | {cred.Email}.");
    }

    [Test]
    [Description("Bo trong Ho va ten tren /Account/Profile va bam Luu bi chan validation")]
    [TestMeta("PROFILE_02", "Hồ sơ & Ví", "UC06 - Validation bỏ trống Họ tên trên Hồ sơ", "Negative", "P2",
        "Đã đăng nhập tài khoản Khách hàng",
        "1. Mở /Account/Profile\n2. Xóa trắng #HoVaTen và bấm Lưu hồ sơ",
        "HoVaTen=''",
        "Bị chặn validation (không ghi đè hồ sơ thật), hiển thị lỗi yêu cầu nhập họ và tên",
        "Chức năng Hồ sơ cá nhân — Validation")]
    public void PROFILE_02_BoTrongHoTenTrenHoSo_BiChanValidation()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var profilePage = new ProfilePage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .NhapHoVaTen("")
            .BamLuuHoSo();

        var fieldErr = profilePage.LayLoiTruong("HoVaTen");
        var summaryErr = profilePage.LayLoiTongHop();
        Assert.That(profilePage.Url, Does.Contain("/Account/Profile"));
        Assert.That($"{fieldErr} {summaryErr}".Trim(), Does.Contain("họ và tên").IgnoreCase);
        SetActualResult($"Bỏ trống Họ tên bị chặn: '{(string.IsNullOrWhiteSpace(fieldErr) ? summaryErr : fieldErr)}'.");
    }

    [Test]
    [Description("Nghi van PROFILE_03: tai khoan demo luu ho so khong doi gi (email @qlsb.example.test vs luat Gmail)")]
    [TestMeta("PROFILE_03", "Hồ sơ & Ví", "UC06 - Lưu hồ sơ không thay đổi với tài khoản demo", "Negative", "P1",
        "Đã đăng nhập tài khoản Khách hàng demo (email customer@qlsb.example.test)",
        "1. Mở /Account/Profile\n2. Không đổi trường nào, bấm 'Lưu hồ sơ'\n3. Kiểm tra thông báo thành công hay bị chặn bởi luật Gmail",
        "Dữ liệu hiện có của tài khoản demo 0991111103",
        "Theo nghiệp vụ, lưu hồ sơ hiện có không đổi gì phải thành công ('Đã cập nhật hồ sơ.')",
        "Chức năng Hồ sơ cá nhân — Tính nhất quán dữ liệu seed vs validation")]
    public void PROFILE_03_LuuHoSoKhongDoiGiVoiTaiKhoanDemo_ThanhCong()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var profilePage = new ProfilePage(Driver, Config.BaseUrl, Config.TimeoutSeconds)
            .MoTrang()
            .BamLuuHoSo();

        var emailErr = profilePage.LayLoiTruong("Email");
        var summaryErr = profilePage.LayLoiTongHop();
        var success = (string.IsNullOrWhiteSpace(emailErr) && string.IsNullOrWhiteSpace(summaryErr))
            ? profilePage.LayThongBaoThanhCong()
            : "";

        if (string.IsNullOrWhiteSpace(success) && (!string.IsNullOrWhiteSpace(emailErr) || !string.IsNullOrWhiteSpace(summaryErr)))
        {
            var errDetail = string.IsNullOrWhiteSpace(emailErr) ? summaryErr : emailErr;
            RecordBug(
                "BUG_PROFILE_03",
                "Tài khoản demo không thể lưu hồ sơ hiện có do email @qlsb.example.test không qua luật Gmail",
                "Medium", "P2",
                "1. Đăng nhập tài khoản demo 0991111103 (email customer@qlsb.example.test)\n2. Mở /Account/Profile\n3. Không sửa gì, bấm 'Lưu hồ sơ'",
                "Lưu thành công với thông báo 'Đã cập nhật hồ sơ.'",
                $"Bị chặn lỗi validation Email: '{errDetail}'");
            SetActualResult($"LỖI WEB: Lưu hồ sơ không đổi gì bị chặn: '{errDetail}'.");
        }

        Assert.That(success, Does.Contain("Đã cập nhật hồ sơ."),
            $"Luu ho so khong doi gi phai thanh cong, thuc te loi: '{emailErr} {summaryErr}'.");
        SetActualResult($"Lưu hồ sơ không đổi gì thành công: '{success}'.");
    }

    [Test]
    [Description("Nap vi duoi 1.000 d (0, 500, -1000) tu SQLite bi chan va khong tao giao dich")]
    [TestMeta("WALLET_01", "Hồ sơ & Ví", "UC07 - Chặn nạp ví dưới 1.000 đ", "Boundary", "P1",
        "Đã đăng nhập tài khoản Khách hàng",
        "1. Mở /Wallet, đếm số giao dịch nạp hiện có\n2. Lần lượt nhập 0, 500, -1000 và bấm Tạo mã QR nạp ví",
        "SQLite WalletInvalidCases (0, 500, -1000)",
        "Form bị chặn, vẫn ở /Wallet, số giao dịch nạp tiền không tăng",
        "Chức năng Ví — Biên số tiền nạp tối thiểu")]
    public void WALLET_01_NapViDuoi1000Dong_BiChanKhongTaoGiaoDich()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var walletPage = new WalletPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();
        var initialDeposits = walletPage.DemSoGiaoDichNap();
        var cases = DatabaseTestDataReader.LoadWalletInvalidCases();

        foreach (var c in cases)
        {
            var valid = walletPage.ThuNapSoTienKhongHopLe(c.Amount);
            Assert.That(valid, Is.False, $"So tien '{c.Amount}' ({c.GhiChu}) phai khong hop le.");
            Assert.That(walletPage.Url, Does.Contain("/Wallet"), $"So tien '{c.Amount}' khong duoc chuyen sang trang QR.");
        }

        walletPage.MoTrang();
        Assert.That(walletPage.DemSoGiaoDichNap(), Is.EqualTo(initialDeposits),
            "Khong duoc phat sinh giao dich nap tien moi khi so tien < 1.000 d.");
        SetActualResult($"Cả {cases.Count} mức tiền không hợp lệ đều bị chặn, số giao dịch giữ nguyên ({initialDeposits}).");
    }

    [Test]
    [Description("Khach hang mo /Wallet thay so du kha dung va khong co khung rut tien cua Chu san")]
    [TestMeta("WALLET_02", "Hồ sơ & Ví", "UC07 - Xem số dư ví & phân quyền rút tiền", "Positive", "P2",
        "Đã đăng nhập tài khoản Khách hàng (0991111103)",
        "1. Mở /Wallet\n2. Kiểm tra số dư khả dụng, không có khung rút tiền, có thông báo rút tiền chỉ dành cho Chủ sân",
        "Tài khoản khách hàng 0991111103",
        "Hiển thị số dư (đ), 0 details.editor-section rút tiền, có thông báo dành cho Chủ sân",
        "Chức năng Ví — Hiển thị & phân quyền rút tiền")]
    public void WALLET_02_KhachHangXemVi_HienSoDuVaKhongCoKhungRutTien()
    {
        LoginWithCachedSession(DemoRole.Customer);
        var walletPage = new WalletPage(Driver, Config.BaseUrl, Config.TimeoutSeconds).MoTrang();

        var balance = walletPage.LaySoDuKhaDung();
        Assert.That(balance, Does.Contain("đ"));
        Assert.That(walletPage.CoKhungRutTien(), Is.False, "Khach hang khong duoc thay khung rut tien.");
        Assert.That(walletPage.LayThongBaoRutTien(), Does.Contain("Chủ sân").IgnoreCase);
        SetActualResult($"Số dư khả dụng '{balance}', không có khung rút tiền, hiển thị đúng thông báo.");
    }
}
