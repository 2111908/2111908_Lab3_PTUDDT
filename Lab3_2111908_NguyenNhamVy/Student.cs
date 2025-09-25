using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_2111908_NguyenNhamVy
{
    public class Student
    {
        public string MSSV { get; set; }
        public string HoVaTenLot { get; set; }
        public string Ten { get; set; }
        public DateTime NgaySinh { get; set; } = DateTime.Now;
        public bool GioiTinh { get; set; } // true: Nam, false: Nữ
        public string Lop { get; set; }
        public string SoCMND { get; set; }
        public string SoDT { get; set; }
        public string DiaChiLienLac { get; set; }
        public List<string> MonHocDangKy { get; set; } = new List<string>();

        public string HoTenDayDu => $"{HoVaTenLot} {Ten}";

        public string KiemTraHopLe()
        {
            if (string.IsNullOrEmpty(MSSV) || string.IsNullOrEmpty(Ten) || string.IsNullOrEmpty(Lop))
                return "Vui lòng nhập đầy đủ MSSV, Tên và Lớp.";
            if (MSSV.Length != 7 || !long.TryParse(MSSV, out _))
                return "MSSV phải là 7 chữ số.";
            if (!string.IsNullOrEmpty(SoCMND) && (SoCMND.Length != 9 || !long.TryParse(SoCMND, out _)))
                return "Số CMND phải là 9 chữ số.";
            if (!string.IsNullOrEmpty(SoDT) && (SoDT.Length != 10 || !long.TryParse(SoDT, out _)))
                return "Số Điện thoại phải là 10 chữ số.";

            return "OK";
        }
    }

}
