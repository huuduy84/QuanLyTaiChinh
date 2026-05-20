using System;

namespace QuanLyTaiChinh.MoHinh
{
    public abstract class GiaoDich
    {
        public string MaGiaoDich { get; protected set; }
        public decimal SoTien { get; protected set; }
        public DateTime NgayThang { get; protected set; }
        public string GhiChu { get; protected set; }

        public GiaoDich(decimal soTien, string ghiChu)
        {
            MaGiaoDich = "GD" + new Random().Next(1000, 9999).ToString();
            SoTien = soTien;
            NgayThang = DateTime.Now;
            GhiChu = ghiChu;
        }

        public GiaoDich(string ma, decimal soTien, DateTime ngay, string ghiChu)
        {
            MaGiaoDich = ma;
            SoTien = soTien;
            NgayThang = ngay;
            GhiChu = ghiChu;
        }

        public abstract string LayChiTiet();

        public abstract string XuatChuoiLuuFile();
    }

    public class KhoanThu : GiaoDich
    {
        public string NguonThu { get; set; }

        public KhoanThu(decimal soTien, string ghiChu, string nguonThu) : base(soTien, ghiChu)
        {
            NguonThu = nguonThu;
        }

        public KhoanThu(string ma, decimal soTien, DateTime ngay, string ghiChu, string nguonThu)
            : base(ma, soTien, ngay, ghiChu)
        {
            NguonThu = nguonThu;
        }

        public override string LayChiTiet()
        {
            return $"[+] {NgayThang:dd/MM/yyyy} | THU NHẬP | +{SoTien:N0} VNĐ | Nguồn: {NguonThu} | Ghi chú: {GhiChu}";
        }

        public override string XuatChuoiLuuFile()
        {
            return $"THU|{MaGiaoDich}|{SoTien}|{NgayThang:yyyy-MM-dd HH:mm:ss}|{GhiChu}|{NguonThu}";
        }
    }

    public class KhoanChi : GiaoDich
    {
        public string DanhMuc { get; set; }

        public KhoanChi(decimal soTien, string ghiChu, string danhMuc) : base(soTien, ghiChu)
        {
            DanhMuc = danhMuc;
        }

        public KhoanChi(string ma, decimal soTien, DateTime ngay, string ghiChu, string danhMuc)
            : base(ma, soTien, ngay, ghiChu)
        {
            DanhMuc = danhMuc;
        }

        public override string LayChiTiet()
        {
            return $"[-] {NgayThang:dd/MM/yyyy} | CHI TIÊU | -{SoTien:N0} VNĐ | Danh mục: {DanhMuc} | Ghi chú: {GhiChu}";
        }

        public override string XuatChuoiLuuFile()
        {
            return $"CHI|{MaGiaoDich}|{SoTien}|{NgayThang:yyyy-MM-dd HH:mm:ss}|{GhiChu}|{DanhMuc}";
        }
    }
}