using System;
using System.Collections.Generic;
using System.IO;
using QuanLyTaiChinh.MoHinh;

namespace QuanLyTaiChinh.DuLieu
{
    public class XuLyFile
    {
        private string _duongDanFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DuLieuTaiChinh.txt");

        public void GhiDuLieu(List<GiaoDich> danhSach)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(_duongDanFile, false, System.Text.Encoding.UTF8))
                {
                    foreach (var gd in danhSach)
                    {
                        sw.WriteLine(gd.XuatChuoiLuuFile());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[Lỗi hệ thống] Không thể lưu file: {ex.Message}");
                Console.ResetColor();
            }
        }

        public List<GiaoDich> DocDuLieu()
        {
            List<GiaoDich> ds = new List<GiaoDich>();

            if (!File.Exists(_duongDanFile)) return ds;

            try
            {
                string[] cacDong = File.ReadAllLines(_duongDanFile);
                foreach (string dong in cacDong)
                {
                    string[] cot = dong.Split('|');
                    if (cot.Length >= 6)
                    {
                        string loai = cot[0];
                        string ma = cot[1];
                        decimal tien = decimal.Parse(cot[2]);
                        DateTime ngay = DateTime.Parse(cot[3]);
                        string ghiChu = cot[4];
                        string extra = cot[5];

                        if (loai == "THU")
                        {
                            ds.Add(new KhoanThu(ma, tien, ngay, ghiChu, extra));
                        }
                        else if (loai == "CHI")
                        {
                            ds.Add(new KhoanChi(ma, tien, ngay, ghiChu, extra));
                        }
                    }
                }
            }
            catch
            {
            }

            return ds;
        }
    }
}