using CafeShop.ViewModels.Chung;
using Microsoft.AspNetCore.Mvc;

namespace CafeShop.Helpers;

public static class ThongBaoExtensions
{
    private static readonly (string Loai, string NoiDung)[] Mau =
    [
        ("success", "Đăng ký thành công! Vui lòng đăng nhập."),
        ("success", "Đăng nhập thành công. Xin chào, {0}!"),
        ("danger", "Email hoặc mật khẩu không đúng."),
        ("danger", "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên."),
        ("info", "Bạn đã đăng xuất."),
        ("warning", "Vui lòng đăng nhập để tiếp tục."),
        ("danger", "Bạn không có quyền truy cập trang này."),
        ("info", "Bạn đã đăng nhập."),
        ("success", "Đặt lại mật khẩu thành công. Vui lòng đăng nhập bằng mật khẩu mới."),
        ("danger", "Email hoặc số điện thoại không đúng."),
        ("success", "Đổi mật khẩu thành công."),
        ("success", "Cập nhật hồ sơ thành công."),
        ("success", "Đã thêm \"{0}\" vào giỏ hàng."),
        ("danger", "Sản phẩm không tồn tại hoặc đã ngừng bán."),
        ("warning", "Mỗi sản phẩm chỉ được đặt tối đa 99."),
        ("success", "Đã cập nhật giỏ hàng."),
        ("success", "Đã xóa sản phẩm khỏi giỏ hàng."),
        ("warning", "Giỏ hàng của bạn đang trống."),
        ("warning", "Một số sản phẩm đã ngừng bán và đã được xóa khỏi giỏ hàng."),
        ("danger", "Không tìm thấy sản phẩm."),
        ("danger", "Không thể kết nối máy chủ. Vui lòng thử lại."),
        ("success", "Đặt hàng thành công! Mã đơn hàng của bạn là {0}."),
        ("danger", "Không tìm thấy đơn hàng."),
        ("success", "Hủy đơn hàng thành công."),
        ("warning", "Chỉ có thể hủy đơn hàng đang ở trạng thái \"Chờ xác nhận\"."),
        ("success", "Thêm danh mục thành công."),
        ("success", "Cập nhật danh mục thành công."),
        ("success", "Xóa danh mục thành công."),
        ("danger", "Không thể xóa danh mục đang có sản phẩm."),
        ("danger", "Không tìm thấy danh mục."),
        ("success", "Thêm sản phẩm thành công."),
        ("success", "Cập nhật sản phẩm thành công."),
        ("success", "Xóa sản phẩm thành công."),
        ("danger", "Không thể xóa sản phẩm đã có trong đơn hàng. Hãy chuyển sang trạng thái \"Ngừng bán\"."),
        ("success", "Đã chuyển sản phẩm sang trạng thái \"{0}\"."),
        ("success", "Cập nhật trạng thái đơn hàng thành công."),
        ("warning", "Không thể chuyển đơn hàng sang trạng thái này."),
        ("success", "Đã khóa tài khoản {0}."),
        ("success", "Đã mở khóa tài khoản {0}."),
        ("danger", "Không thể khóa tài khoản quản trị."),
        ("danger", "Không tìm thấy người dùng.")
    ];

    public static void ThongBao(this Controller controller, int so, string? giaTri = null)
    {
        var thongBao = Lay(so, giaTri);
        controller.TempData["ThongBaoMa"] = thongBao.Ma;
        controller.TempData["ThongBaoLoai"] = thongBao.Loai;
        controller.TempData["ThongBaoNoiDung"] = thongBao.NoiDung;
    }

    public static KetQuaAjax ChoAjax(int so, int soLuongGio, string? giaTri = null)
    {
        var thongBao = Lay(so, giaTri);
        return new KetQuaAjax(thongBao.Loai == "success", thongBao.Loai, thongBao.NoiDung, soLuongGio, thongBao.Ma);
    }

    private static (string Ma, string Loai, string NoiDung) Lay(int so, string? giaTri)
    {
        var (loai, noiDung) = Mau[so - 1];
        return ($"TB-{so:D2}", loai, giaTri is null ? noiDung : string.Format(noiDung, giaTri));
    }
}
