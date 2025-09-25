using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using Microsoft.VisualBasic;


namespace Lab3_2111908_NguyenNhamVy
{
    
    public partial class Form1 : Form
    {
        private StudentManager qlsv = new StudentManager();

        // Khai báo các Controls
        private GroupBox grpThongTin;
        private GroupBox grpMonHoc;
        private DataGridView dgvSinhVien;

        private TextBox txtMSSV, txtHoVaTenLot, txtCMND, txtDiaChi, txtTen, txtSoDT;
        private DateTimePicker dtpNgaySinh;
        private RadioButton rdoNam, rdoNu;
        private ComboBox cmbLop;
        private CheckBox chkMangMayTinh, chkHeDieuHanh, chkCSDL, chkLapTrinhMang, chkDoAnCS, chkPhuongPhapNCKH, chkLapTrinhDiDong, chkAnToan;

        private Button btnTimKiem, btnThemMoi, btnCapNhat, btnThoat;

        public Form1()
        {
            InitializeComponent();
            InitializeForm();

            // Gán sự kiện cho các Controls chính
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.SelectionChanged += new EventHandler(dgvSinhVien_SelectionChanged);
            btnCapNhat.Click += new EventHandler(btnCapNhat_Click);
            btnTimKiem.Click += new EventHandler(btnTimKiem_Click);
        }

        
        private void InitializeForm()
        {
            this.Text = "Nhập thông tin sinh viên";
            this.Size = new Size(820, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // --- I. KHU VỰC NHẬP LIỆU CHÍNH ---
            grpThongTin = new GroupBox();
            grpThongTin.Location = new Point(10, 10);
            grpThongTin.Size = new Size(780, 260);
            this.Controls.Add(grpThongTin);

            int startY = 20;

            // Hàng 1: MSSV | Giới tính
            AddLabel(grpThongTin, "MSSV:", 10, startY);
            txtMSSV = AddTextBox(grpThongTin, 120, startY);
            txtMSSV.Width = 150;

            AddLabel(grpThongTin, "Giới tính:", 300, startY);
            rdoNam = AddRadioButton(grpThongTin, "Nam", 380, startY);
            rdoNu = AddRadioButton(grpThongTin, "Nữ", 450, startY);
            rdoNam.Checked = true;

            // Hàng 2: Họ và tên lót | Tên
            startY += 30;
            AddLabel(grpThongTin, "Họ và tên lót:", 10, startY);
            txtHoVaTenLot = AddTextBox(grpThongTin, 120, startY);
            txtHoVaTenLot.Width = 150;

            AddLabel(grpThongTin, "Tên:", 300, startY);
            txtTen = AddTextBox(grpThongTin, 380, startY);
            txtTen.Width = 150;

            // Hàng 3: Ngày sinh | Lớp
            startY += 30;
            AddLabel(grpThongTin, "Ngày sinh:", 10, startY + 3);
            dtpNgaySinh = AddDateTimePicker(grpThongTin, 120, startY);
            dtpNgaySinh.Value = DateTime.Now.AddYears(-20);
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;

            AddLabel(grpThongTin, "Lớp:", 300, startY);
            cmbLop = AddComboBox(grpThongTin, 380, startY);
            cmbLop.Width = 150;
            cmbLop.Items.AddRange(new string[] { "K45", "K46", "K47", "K" });
            if (cmbLop.Items.Count > 0) cmbLop.SelectedIndex = 0;

            // Hàng 4: Số CMND | Số ĐT
            startY += 30;
            AddLabel(grpThongTin, "Số CMND:", 10, startY);
            txtCMND = AddTextBox(grpThongTin, 120, startY);
            txtCMND.Width = 150;

            AddLabel(grpThongTin, "Số ĐT:", 300, startY);
            txtSoDT = AddTextBox(grpThongTin, 380, startY);
            txtSoDT.Width = 150;

            // Hàng 5: Địa chỉ liên lạc
            startY += 30;
            AddLabel(grpThongTin, "Địa chỉ liên lạc:", 10, startY);
            txtDiaChi = AddTextBox(grpThongTin, 120, startY);
            txtDiaChi.Width = 410;

            // --- II. KHU VỰC MÔN HỌC ĐĂNG KÝ ---
            startY += 40;
            grpMonHoc = new GroupBox();
            grpMonHoc.Text = "Môn học đăng ký";
            grpMonHoc.Location = new Point(10, startY);
            grpMonHoc.Size = new Size(750, 95);
            grpThongTin.Controls.Add(grpMonHoc);

            int chkX1 = 10, chkX2 = 250, chkY = 20;

            // Cột 1 (4 môn)
            chkMangMayTinh = AddCheckBox(grpMonHoc, "Mạng máy tính", chkX1, chkY);
            chkHeDieuHanh = AddCheckBox(grpMonHoc, "Hệ điều hành", chkX1, chkY + 20);
            chkCSDL = AddCheckBox(grpMonHoc, "Lập trình CSDL", chkX1, chkY + 40);
            chkLapTrinhMang = AddCheckBox(grpMonHoc, "Lập trình mạng", chkX1, chkY + 60);

            // Cột 2 (4 môn)
            chkDoAnCS = AddCheckBox(grpMonHoc, "Đồ án cơ sở", chkX2, chkY);
            chkPhuongPhapNCKH = AddCheckBox(grpMonHoc, "Phương pháp NCKH", chkX2, chkY + 20);
            chkLapTrinhDiDong = AddCheckBox(grpMonHoc, "Lập trình thiết bị di động", chkX2, chkY + 40);
            chkAnToan = AddCheckBox(grpMonHoc, "An toàn và bảo mật hệ thống", chkX2, chkY + 60);

            // --- III. KHU VỰC NÚT CHỨC NĂNG ---
            int btnX = 350;
            int btnY = grpThongTin.Location.Y + grpThongTin.Height + 10;
            int btnSpacing = 90;

            btnTimKiem = AddButton(this, "Tìm kiếm", btnX, btnY);
            btnThemMoi = AddButton(this, "Thêm mới", btnX + btnSpacing, btnY);
            btnCapNhat = AddButton(this, "Cập nhật", btnX + 2 * btnSpacing, btnY);
            btnThoat = AddButton(this, "Thoát", btnX + 3 * btnSpacing, btnY);

            btnThoat.Click += new EventHandler(btnThoat_Click);
            btnThemMoi.Click += new EventHandler(btnThemMoi_Click);


            // --- IV. KHU VỰC DANH SÁCH SINH VIÊN ---
            Label lblDanhSach = new Label();
            lblDanhSach.Text = "Danh sách sinh viên";
            lblDanhSach.Location = new Point(10, btnY + 40);
            lblDanhSach.AutoSize = true;
            this.Controls.Add(lblDanhSach);

            dgvSinhVien = new DataGridView();
            dgvSinhVien.Location = new Point(10, btnY + 60);
            dgvSinhVien.Size = new Size(780, 350);
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AddDataGridViewColumns(dgvSinhVien);
            this.Controls.Add(dgvSinhVien);

            
            HienThiDanhSachSV();
        }

       
        private Label AddLabel(Control parent, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            parent.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(Control parent, int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            parent.Controls.Add(txt);
            return txt;
        }

        private DateTimePicker AddDateTimePicker(Control parent, int x, int y)
        {
            DateTimePicker dtp = new DateTimePicker();
            dtp.Location = new Point(x, y);
            dtp.Width = 150;
            parent.Controls.Add(dtp);
            return dtp;
        }

        private RadioButton AddRadioButton(Control parent, string text, int x, int y)
        {
            RadioButton rdo = new RadioButton();
            rdo.Text = text;
            rdo.Location = new Point(x, y);
            rdo.AutoSize = true;
            parent.Controls.Add(rdo);
            return rdo;
        }

        private ComboBox AddComboBox(Control parent, int x, int y)
        {
            ComboBox cmb = new ComboBox();
            cmb.Location = new Point(x, y);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            parent.Controls.Add(cmb);
            return cmb;
        }

        private CheckBox AddCheckBox(Control parent, string text, int x, int y)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Location = new Point(x, y);
            chk.AutoSize = true;
            parent.Controls.Add(chk);
            return chk;
        }

        private Button AddButton(Control parent, string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Width = 80;
            parent.Controls.Add(btn);
            return btn;
        }

        private void AddDataGridViewColumns(DataGridView dgv)
        {
            
            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
            chkCol.HeaderText = "";
            chkCol.Name = "colSelect";
            chkCol.Width = 30;
            dgv.Columns.Add(chkCol);

           
            var columns = new (string Name, string Header, int Width, string DataProperty)[]
            {
                ("colMSSV", "MSSV", 80, "MSSV"),
                ("colHoVaTenLot", "Họ và tên lót", 100, "HoVaTenLot"),
                ("colTen", "Tên", 60, "Ten"),
                ("colNgaySinh", "Ngày sinh", 80, "NgaySinh"),
                ("colLop", "Lớp", 60, "Lop"),
                ("colCMND", "Số CMND", 80, "SoCMND"),
                ("colSoDT", "Số điện thoại", 90, "SoDT"),
                ("colDiaChi", "Địa chỉ liên lạc", 120, "DiaChiLienLac")
            };

            foreach (var col in columns)
            {
                dgv.Columns.Add(col.Name, col.Header);
                dgv.Columns[col.Name].DataPropertyName = col.DataProperty;
                dgv.Columns[col.Name].Width = col.Width;
            }
            dgv.Columns["colDiaChi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgv.Columns["colNgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        
        private void HienThiDanhSachSV()
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = qlsv.DanhSachSinhVien;
        }

        private CheckBox GetCheckBoxByName(string monHoc)
        {
            switch (monHoc.Trim())
            {
                case "Mạng máy tính": return chkMangMayTinh;
                case "Hệ điều hành": return chkHeDieuHanh;
                case "Lập trình CSDL": return chkCSDL;
                case "Lập trình mạng": return chkLapTrinhMang;
                case "Đồ án cơ sở": return chkDoAnCS;
                case "Phương pháp NCKH": return chkPhuongPhapNCKH;
                case "Lập trình thiết bị di động": return chkLapTrinhDiDong;
                case "An toàn và bảo mật hệ thống": return chkAnToan;
                default: return null;
            }
        }

        private List<string> GetSelectedMonHoc()
        {
            List<string> selectedMon = new List<string>();
            foreach (Control control in grpMonHoc.Controls)
            {
                if (control is CheckBox chk && chk.Checked)
                {
                    selectedMon.Add(chk.Text);
                }
            }
            return selectedMon;
        }

        private void UncheckAllMonHoc()
        {
            foreach (Control control in grpMonHoc.Controls)
            {
                if (control is CheckBox chk)
                {
                    chk.Checked = false;
                }
            }
        }

        private void ClearInputFields()
        {
            txtMSSV.Text = "";
            txtMSSV.ReadOnly = false;
            txtHoVaTenLot.Text = "";
            txtTen.Text = "";
            dtpNgaySinh.Value = DateTime.Now.AddYears(-20);
            rdoNam.Checked = true;
            cmbLop.SelectedIndex = -1;
            txtCMND.Text = "";
            txtSoDT.Text = "";
            txtDiaChi.Text = "";
            UncheckAllMonHoc();
            dgvSinhVien.ClearSelection();
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0 || dgvSinhVien.CurrentRow == null)
            {
                ClearInputFields();
                return;
            }

            if (dgvSinhVien.CurrentRow.DataBoundItem is Student selectedSV)
            {
                txtMSSV.Text = selectedSV.MSSV;
                txtMSSV.ReadOnly = false;
                txtHoVaTenLot.Text = selectedSV.HoVaTenLot;
                txtTen.Text = selectedSV.Ten;
                dtpNgaySinh.Value = selectedSV.NgaySinh;

                if (selectedSV.GioiTinh)
                    rdoNam.Checked = true;
                else
                    rdoNu.Checked = true;

                cmbLop.SelectedItem = selectedSV.Lop;
                txtCMND.Text = selectedSV.SoCMND;
                txtSoDT.Text = selectedSV.SoDT;
                txtDiaChi.Text = selectedSV.DiaChiLienLac;

                UncheckAllMonHoc();
                foreach (var mon in selectedSV.MonHocDangKy)
                {
                    CheckBox chk = GetCheckBoxByName(mon);
                    if (chk != null)
                    {
                        chk.Checked = true;
                    }
                }
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            Student newSV = new Student
            {
                MSSV = txtMSSV.Text.Trim(),
                HoVaTenLot = txtHoVaTenLot.Text.Trim(),
                Ten = txtTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNam.Checked,
                Lop = cmbLop.SelectedItem?.ToString(),
                SoCMND = txtCMND.Text.Trim(),
                SoDT = txtSoDT.Text.Trim(),
                DiaChiLienLac = txtDiaChi.Text.Trim(),
                MonHocDangKy = GetSelectedMonHoc()
            };

            string validationResult = newSV.KiemTraHopLe();
            if (validationResult != "OK")
            {
                MessageBox.Show(validationResult, "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (qlsv.Them(newSV))
            {
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiDanhSachSV();
                ClearInputFields();
            }
            else
            {
                MessageBox.Show($"MSSV {newSV.MSSV} đã tồn tại trong danh sách!", "Lỗi Trùng Lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // === ĐIỀU CHỈNH LỖI Ở ĐÂY ===
            // Thay vì kiểm tra txtMSSV.ReadOnly, kiểm tra DataGridView
            // Giả định DataGridView của bạn có tên là dgvSinhVien
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trong danh sách để cập nhật.", "Lỗi Thao Tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy MSSV GỐC của sinh viên đang được chọn (để truyền vào hàm cập nhật)
            // Nếu bạn đang cập nhật thông qua việc tìm kiếm MSSV từ TextBox, hãy đảm bảo
            // MSSV trong TextBox là MSSV của sinh viên đang được chọn.
            // Cách an toàn hơn là lấy MSSV trực tiếp từ hàng được chọn:
            string mssvGoc = dgvSinhVien.SelectedRows[0].Cells["MSSV"].Value.ToString();

            // Tạo đối tượng Student mới từ dữ liệu trên form
            Student updatedSV = new Student
            {
                // Sử dụng mssvGoc để đảm bảo cập nhật đúng sinh viên
                // Hoặc sử dụng txtMSSV.Text nếu bạn chắc chắn nó đã được load đúng
                MSSV = txtMSSV.Text.Trim(),
                HoVaTenLot = txtHoVaTenLot.Text.Trim(),
                Ten = txtTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value,
                GioiTinh = rdoNam.Checked,
                Lop = cmbLop.SelectedItem?.ToString(),
                SoCMND = txtCMND.Text.Trim(),
                SoDT = txtSoDT.Text.Trim(),
                DiaChiLienLac = txtDiaChi.Text.Trim(),
                MonHocDangKy = GetSelectedMonHoc()
            };
            // =============================

            string validationResult = updatedSV.KiemTraHopLe();
            if (validationResult != "OK")
            {
                MessageBox.Show(validationResult, "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lúc này, bạn có thể truyền MSSV gốc và đối tượng mới vào StudentManager để cập nhật
            // Giả sử hàm CapNhat trong StudentManager nhận đối tượng Student mới
            if (qlsv.CapNhat(updatedSV))
            {
                MessageBox.Show($"Cập nhật thông tin sinh viên MSSV {updatedSV.MSSV} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiDanhSachSV();
            }
            else
            {
                MessageBox.Show($"Lỗi: Không tìm thấy sinh viên có MSSV {updatedSV.MSSV} để cập nhật!", "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Sử dụng Microsoft.VisualBasic.Interaction.InputBox để nhập từ khóa
            try
            {
                string keyword = Interaction.InputBox(
                    "Nhập MSSV, Tên (hoặc Họ tên lót) hoặc Lớp cần tìm kiếm:",
                    "Tìm Kiếm Sinh Viên",
                    "",
                    -1, -1
                );

                if (!string.IsNullOrEmpty(keyword))
                {
                    List<Student> ketQua = qlsv.TimKiem(keyword);

                    if (ketQua.Count > 0)
                    {
                        dgvSinhVien.DataSource = null;
                        dgvSinhVien.DataSource = ketQua;
                        MessageBox.Show($"Tìm thấy {ketQua.Count} sinh viên thỏa mãn điều kiện.", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sinh viên nào.", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        HienThiDanhSachSV();
                    }
                }
                else
                {
                    HienThiDanhSachSV();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}\nLưu ý: Cần thêm Reference thư viện Microsoft.VisualBasic.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?", "Xác Nhận Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
    }
}