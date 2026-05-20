using System;
using System.Linq;
using QuanLyTaiChinh.MoHinh;
using QuanLyTaiChinh.MauThietKe;

namespace QuanLyTaiChinh
{
    class Program
    {
        static decimal NhapTienHopLe(string thongBao)
        {
            decimal tien;
            while (true)
            {
                Console.Write(thongBao);
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out tien) && tien > 0)
                {
                    return tien;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("-> Lỗi: Số tiền phải là số và lớn hơn 0. Vui lòng nhập lại!");
                Console.ResetColor();
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            ViTien viCuaToi = new ViTien();
            viCuaToi.ThemNguoiQuanSat(new CanhBaoSoDu());

            INhaMayGiaoDich nhaMayTienMat = new NhaMayTienMat();
            INhaMayGiaoDich nhaMayNganHang = new NhaMayNganHang();

            bool dangChay = true;

            while (dangChay)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("==================================================");
                Console.WriteLine("      PHẦN MỀM QUẢN LÝ THEO DÕI TÀI CHÍNH         ");
                Console.WriteLine("==================================================");
                Console.ResetColor();

                Console.Write("Số dư ví hiện tại: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{viCuaToi.SoDu:N0} VNĐ");
                Console.ResetColor();
                Console.WriteLine("--------------------------------------------------");

                Console.WriteLine("1. Ghi nhận Thu nhập");
                Console.WriteLine("2. Ghi nhận Chi tiêu");
                Console.WriteLine("3. Xem lịch sử giao dịch");
                Console.WriteLine("4. Báo cáo Thống kê");
                Console.WriteLine("5. Xóa một giao dịch");
                Console.WriteLine("0. Thoát hệ thống");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Mời bạn chọn chức năng (0-5): ");

                string luaChon = Console.ReadLine();
                Console.Clear();

                switch (luaChon)
                {
                    case "1":
                        Console.WriteLine("--- THÊM KHOẢN THU ---");
                        decimal tienThu = NhapTienHopLe("Nhập số tiền thu: ");
                        Console.Write("Ghi chú: ");
                        string ghiChuThu = Console.ReadLine();
                        Console.Write("Nguồn (Lương/Thưởng/Khác...): ");
                        string nguonThu = Console.ReadLine();

                        // Thêm phần cho phép người dùng chọn Factory
                        Console.Write("Hình thức (1-Tiền mặt, 2-Chuyển khoản/Banking): ");
                        string hinhThucThu = Console.ReadLine();
                        INhaMayGiaoDich nhaMayThu = (hinhThucThu == "2") ? nhaMayNganHang : nhaMayTienMat;

                        GiaoDich thuNhap = nhaMayThu.TaoKhoanThu(tienThu, ghiChuThu, nguonThu);
                        viCuaToi.GhiNhanGiaoDich(thuNhap);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n-> Thêm khoản thu thành công! (Đã tự động đính kèm hậu tố hình thức)");
                        Console.ResetColor();
                        break;

                    case "2":
                        Console.WriteLine("--- THÊM KHOẢN CHI ---");
                        decimal tienChi = NhapTienHopLe("Nhập số tiền chi: ");
                        Console.Write("Ghi chú: ");
                        string ghiChuChi = Console.ReadLine();
                        Console.Write("Danh mục (Ăn uống/Xăng xe...): ");
                        string danhMucChi = Console.ReadLine();

                        // Thêm phần cho phép người dùng chọn Factory
                        Console.Write("Hình thức (1-Tiền mặt, 2-Chuyển khoản/Banking): ");
                        string hinhThucChi = Console.ReadLine();
                        INhaMayGiaoDich nhaMayChi = (hinhThucChi == "2") ? nhaMayNganHang : nhaMayTienMat;

                        GiaoDich chiTieu = nhaMayChi.TaoKhoanChi(tienChi, ghiChuChi, danhMucChi);
                        viCuaToi.GhiNhanGiaoDich(chiTieu);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n-> Thêm khoản chi thành công! (Đã tự động cập nhật số dư)");
                        Console.ResetColor();
                        break;

                    case "3":
                        Console.WriteLine("--- LỊCH SỬ GIAO DỊCH ---");
                        if (viCuaToi.LichSuGiaoDich.Count == 0)
                        {
                            Console.WriteLine("Chưa có dữ liệu.");
                        }
                        else
                        {
                            foreach (var gd in viCuaToi.LichSuGiaoDich)
                            {
                                if (gd is KhoanThu) Console.ForegroundColor = ConsoleColor.Green;
                                if (gd is KhoanChi) Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"[{gd.MaGiaoDich}] {gd.LayChiTiet()}");
                                Console.ResetColor();
                            }
                        }
                        break;

                    case "4":
                        Console.WriteLine("--- THỐNG KÊ TÀI CHÍNH ---");
                        decimal tongThu = viCuaToi.LichSuGiaoDich.OfType<KhoanThu>().Sum(t => t.SoTien);
                        decimal tongChi = viCuaToi.LichSuGiaoDich.OfType<KhoanChi>().Sum(c => c.SoTien);

                        Console.WriteLine($"[TỔNG QUAN TOÀN BỘ]");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"+ Tổng tiền đã thu: {tongThu:N0} VNĐ");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"- Tổng tiền đã chi: {tongChi:N0} VNĐ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"= Số dư hiện tại:   {viCuaToi.SoDu:N0} VNĐ");
                        Console.ResetColor();

                        Console.Write("\nBạn có muốn xem chi tiết theo 1 tháng cụ thể? (y/n): ");
                        if (Console.ReadLine().ToLower() == "y")
                        {
                            Console.Write("Nhập tháng cần xem (1-12): ");
                            if (int.TryParse(Console.ReadLine(), out int thang) && thang >= 1 && thang <= 12)
                            {
                                decimal thuThang = viCuaToi.LichSuGiaoDich.OfType<KhoanThu>().Where(x => x.NgayThang.Month == thang).Sum(x => x.SoTien);
                                decimal chiThang = viCuaToi.LichSuGiaoDich.OfType<KhoanChi>().Where(x => x.NgayThang.Month == thang).Sum(x => x.SoTien);
                                Console.WriteLine($"\n[THỐNG KÊ THÁNG {thang}]");
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"+ Thu trong tháng: {thuThang:N0} VNĐ");
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"- Chi trong tháng: {chiThang:N0} VNĐ");
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("-> Tháng nhập vào không hợp lệ!");
                                Console.ResetColor();
                            }
                        }
                        break;

                    case "5":
                        Console.WriteLine("--- XÓA GIAO DỊCH ---");
                        Console.Write("Nhập MÃ GIAO DỊCH cần xóa: ");
                        string maCanXoa = Console.ReadLine();

                        if (viCuaToi.XoaGiaoDich(maCanXoa))
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\n-> Xóa thành công! Đã cập nhật lại số dư và file lưu.");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n-> Lỗi: Không tìm thấy mã giao dịch này!");
                            Console.ResetColor();
                        }
                        break;

                    case "0":
                        dangChay = false;
                        Console.WriteLine("Đang thoát chương trình...");
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("-> Lỗi: Vui lòng nhập số từ 0 đến 5.");
                        Console.ResetColor();
                        break;
                }

                Console.WriteLine("\nNhấn phím Enter để tiếp tục...");
                Console.ReadLine();
            }
        }
    }
}