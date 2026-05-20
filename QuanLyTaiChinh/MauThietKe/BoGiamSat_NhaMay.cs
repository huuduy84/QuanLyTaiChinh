using System;
using System.Collections.Generic;
using QuanLyTaiChinh.MoHinh;
using QuanLyTaiChinh.DuLieu;

namespace QuanLyTaiChinh.MauThietKe
{
    public interface INguoiQuanSat
    {
        void CapNhat(decimal soDuHienTai);
    }

    public class ViTien
    {
        private decimal _soDu;
        private List<INguoiQuanSat> _danhSachQuanSat = new List<INguoiQuanSat>();
        private XuLyFile _xuLyFile = new XuLyFile();

        public List<GiaoDich> LichSuGiaoDich { get; private set; }

        public decimal SoDu => _soDu;

        public ViTien()
        {
            LichSuGiaoDich = _xuLyFile.DocDuLieu();
            TinhLaiSoDu();
        }

        private void TinhLaiSoDu()
        {
            _soDu = 0;
            foreach (var gd in LichSuGiaoDich)
            {
                if (gd is KhoanThu) _soDu += gd.SoTien;
                if (gd is KhoanChi) _soDu -= gd.SoTien;
            }
        }

        public void ThemNguoiQuanSat(INguoiQuanSat nqs) => _danhSachQuanSat.Add(nqs);

        public void GhiNhanGiaoDich(GiaoDich gd)
        {
            LichSuGiaoDich.Add(gd);
            TinhLaiSoDu();
            _xuLyFile.GhiDuLieu(LichSuGiaoDich);
            KiemTraCanhBao();
        }

        public bool XoaGiaoDich(string maGD)
        {
            GiaoDich gdCanXoa = LichSuGiaoDich.Find(g => g.MaGiaoDich == maGD);
            if (gdCanXoa != null)
            {
                LichSuGiaoDich.Remove(gdCanXoa);
                TinhLaiSoDu();
                _xuLyFile.GhiDuLieu(LichSuGiaoDich);
                KiemTraCanhBao();
                return true;
            }
            return false;
        }

        private void KiemTraCanhBao()
        {
            foreach (var obs in _danhSachQuanSat)
            {
                obs.CapNhat(_soDu);
            }
        }
    }

    public class CanhBaoSoDu : INguoiQuanSat
    {
        private decimal _mucBaoDong = 500000;

        public void CapNhat(decimal soDuHienTai)
        {
            if (soDuHienTai < _mucBaoDong)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[CẢNH BÁO] Số dư hiện tại ({soDuHienTai:N0} VNĐ) đã xuống dưới {_mucBaoDong:N0} VNĐ!");
                Console.ResetColor();
            }
        }
    }

    public interface INhaMayGiaoDich
    {
        GiaoDich TaoKhoanThu(decimal soTien, string ghiChu, string nguonThu);
        GiaoDich TaoKhoanChi(decimal soTien, string ghiChu, string danhMuc);
    }

    public class NhaMayTienMat : INhaMayGiaoDich
    {
        public GiaoDich TaoKhoanThu(decimal soTien, string ghiChu, string nguonThu) =>
            new KhoanThu(soTien, ghiChu + " (Tiền mặt)", nguonThu);

        public GiaoDich TaoKhoanChi(decimal soTien, string ghiChu, string danhMuc) =>
            new KhoanChi(soTien, ghiChu + " (Tiền mặt)", danhMuc);
    }

    public class NhaMayNganHang : INhaMayGiaoDich
    {
        public GiaoDich TaoKhoanThu(decimal soTien, string ghiChu, string nguonThu) =>
            new KhoanThu(soTien, ghiChu + " (Chuyển khoản)", nguonThu);

        public GiaoDich TaoKhoanChi(decimal soTien, string ghiChu, string danhMuc) =>
            new KhoanChi(soTien, ghiChu + " (Banking)", danhMuc);
    }
}