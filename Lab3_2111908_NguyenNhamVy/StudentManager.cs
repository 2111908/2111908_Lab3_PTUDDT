using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

using System.Globalization; // Cần thiết cho DateTime.TryParseExact
namespace Lab3_2111908_NguyenNhamVy
{
    public class StudentManager
    {
        private List<Student> _students = new List<Student>();
        private const string FILE_TXT = "students.txt";

        public List<Student> DanhSachSinhVien => _students;

        public StudentManager()
        {
            LoadData();
        }

        public void LoadData()
        {
            if (File.Exists(FILE_TXT))
            {
                DocFileTXT(FILE_TXT);
                return;
            }

            // DỮ LIỆU MẪU nếu chưa có file
            if (_students.Count == 0)
            {
                _students.Add(new Student
                {
                    MSSV = "2111908",
                    HoVaTenLot = "Nguyễn Nhâm",
                    Ten = "Vy",
                    NgaySinh = new DateTime(2003, 5, 15),
                    GioiTinh = false,
                    Lop = "K21",
                    SoCMND = "123456789",
                    SoDT = "0987654321",
                    DiaChiLienLac = "Thủ Đức, TP.HCM",
                    MonHocDangKy = { "Mạng máy tính", "Lập trình CSDL" }
                });
                _students.Add(new Student
                {
                    MSSV = "2010101",
                    HoVaTenLot = "Trần Văn",
                    Ten = "A",
                    NgaySinh = new DateTime(2002, 10, 1),
                    GioiTinh = true,
                    Lop = "K20",
                    SoCMND = "987654321",
                    SoDT = "0123456789",
                    DiaChiLienLac = "Quận 1, TP.HCM"
                });
            }
        }

        public void GhiFileTXT(string fileName = FILE_TXT)
        {
            var lines = _students.Select(s =>
                $"{s.MSSV}|{s.HoVaTenLot}|{s.Ten}|{s.NgaySinh:dd/MM/yyyy}|{(s.GioiTinh ? "Nam" : "Nữ")}|{s.Lop}|{s.SoCMND}|{s.SoDT}|{s.DiaChiLienLac}|{string.Join(";", s.MonHocDangKy)}"
            ).ToList();
            File.WriteAllLines(fileName, lines);
        }

        public void DocFileTXT(string fileName = FILE_TXT)
        {
            if (!File.Exists(fileName)) return;

            _students.Clear();
            var lines = File.ReadAllLines(fileName);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length < 9) continue;

                if (DateTime.TryParseExact(parts[3], "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngaySinh))
                {
                    var sv = new Student
                    {
                        MSSV = parts[0],
                        HoVaTenLot = parts[1],
                        Ten = parts[2],
                        NgaySinh = ngaySinh,
                        GioiTinh = parts[4].Equals("Nam", StringComparison.OrdinalIgnoreCase),
                        Lop = parts[5],
                        SoCMND = parts[6],
                        SoDT = parts[7],
                        DiaChiLienLac = parts[8]
                    };
                    if (parts.Length > 9)
                    {
                        sv.MonHocDangKy = parts[9].Split(';').Where(m => !string.IsNullOrEmpty(m)).ToList();
                    }
                    _students.Add(sv);
                }
            }
        }

        public bool Them(Student sv)
        {
            if (_students.Any(s => s.MSSV == sv.MSSV)) return false;
            _students.Add(sv);
            GhiFileTXT();
            return true;
        }

        public bool CapNhat(Student sv)
        {
            var existingStudent = _students.FirstOrDefault(s => s.MSSV == sv.MSSV);

            if (existingStudent == null)
                return false;

            existingStudent.HoVaTenLot = sv.HoVaTenLot;
            existingStudent.Ten = sv.Ten;
            existingStudent.NgaySinh = sv.NgaySinh;
            existingStudent.GioiTinh = sv.GioiTinh;
            existingStudent.Lop = sv.Lop;
            existingStudent.SoCMND = sv.SoCMND;
            existingStudent.SoDT = sv.SoDT;
            existingStudent.DiaChiLienLac = sv.DiaChiLienLac;
            existingStudent.MonHocDangKy = sv.MonHocDangKy;

            GhiFileTXT();
            return true;
        }

        public List<Student> TimKiem(string keyword)
        {
            keyword = keyword.ToLower().Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                return _students;
            }

            return _students
                .Where(s => s.MSSV.ToLower().Contains(keyword) ||
                            s.HoTenDayDu.ToLower().Contains(keyword) ||
                            (s.Lop != null && s.Lop.ToLower().Contains(keyword)))
                .ToList();
        }
    }
}
