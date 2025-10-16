using BUS;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity.Migrations;

namespace GUI
{
    public partial class Main : Form
    {
        private readonly StudentServer studentService = new StudentServer();
        private readonly FacultyServer facultyService = new FacultyServer();
        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle();
                var listFacultys = facultyService.GetAll();
                var listStudents = studentService.GetAll();
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudents);
                dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //Hàm binding list dữ liệu khoa vào combobox có tên hiện thị là tên khoa,giá trị là Mã khoa
        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            listFacultys.Insert(0, new Faculty());
            this.cboKhoa.DataSource = listFacultys;
            this.cboKhoa.DisplayMember = "FacultyName";
            this.cboKhoa.ValueMember = "FacultyID";
        }
        //Hàm binding gridView từ list sinh viên

        private void BindGrid(List<Student> listStudent)
        {
            dgvSinhVien.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvSinhVien.Rows.Add();
                dgvSinhVien.Rows[index].Cells[0].Value = item.studentID;
                dgvSinhVien.Rows[index].Cells[1].Value = item.fullname;
                if (item.Faculty != null)
                    dgvSinhVien.Rows[index].Cells[2].Value =
                    item.Faculty.facultyName;
                dgvSinhVien.Rows[index].Cells[3].Value = item.AverageScore + "";
                if (item.Major != null)
                    dgvSinhVien.Rows[index].Cells[4].Value = item.Major.name + "";
                LoadAvatar(item.studentID);
            }
        }
        public void setGridViewStyle()
        {
            dgvSinhVien.BorderStyle = BorderStyle.None;
            dgvSinhVien.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvSinhVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private string avatarFilePath = string.Empty;

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    pboAnh.Image = Image.FromFile(avatarFilePath);
                }
            }
        }
        private void LoadAvatar(string studentID)
        {
            // Xác định đường dẫn thư mục chứa ảnh
            const string imagesFolderName = "Images";
            string folderPath = Path.Combine(Application.StartupPath, imagesFolderName);
            // Lấy thông tin sinh viên từ dịch vụ
            var student = studentService.FindById(studentID);
            if (student == null || string.IsNullOrEmpty(student.avatar))
            {
                pboAnh.Image = null;
                return;
            }

            // Tạo đường dẫn đầy đủ đến file ảnh
            string avatarFilePath = Path.Combine(folderPath, student.avatar);

            // Kiểm tra file có tồn tại không và hiển thị ảnh
            if (File.Exists(avatarFilePath))
            {
                try
                {
                    using (var avatarImage = Image.FromFile(avatarFilePath))
                    {
                        pboAnh .Image = new Bitmap(avatarImage);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi tải ảnh: {ex.Message}\nStack Trace: {ex.StackTrace}");
                    pboAnh.Image = null;
                }
            }
            else
            {
                pboAnh.Image = null;
            }
        }
        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            const string imagesFolderName = "Images";
            try
            {
                // Kiểm tra đầu vào
                if (string.IsNullOrWhiteSpace(sourceFilePath) || string.IsNullOrWhiteSpace(studentID))
                {
                    throw new ArgumentException("sourceFilePath và studentID không được để trống.");
                }

                if (!File.Exists(sourceFilePath))
                {
                    throw new FileNotFoundException($"Không tìm thấy file nguồn: {sourceFilePath}");
                }

                // Tạo thư mục đích nếu chưa tồn tại
                string folderPath = Path.Combine(Application.StartupPath, imagesFolderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Tạo tên file mới dựa trên studentID
                string fileExtension = Path.GetExtension(sourceFilePath);
                string targetFileName = $"{studentID}{fileExtension}";
                string targetFilePath = Path.Combine(folderPath, targetFileName);

                // Sao chép file vào thư mục đích
                File.Copy(sourceFilePath, targetFilePath, overwrite: true);

                // Trả về tên file (dùng để lưu vào DB)
                return targetFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu ảnh đại diện: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void btnAddup_Click(object sender, EventArgs e)
        {
            try
            {
                // Tìm sinh viên theo ID hoặc tạo mới nếu chưa có
                var student = studentService.FindById(txtmssv.Text) ?? new Student();
                student.studentID = txtmssv.Text;
                student.fullname = txtHoten.Text;
                student.AverageScore = double.Parse(txtDiem.Text);
                student.facultyID = Convert.ToInt32(cboKhoa.SelectedValue.ToString());

                // Nếu có chọn ảnh đại diện thì lưu lại
                if (!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, txtmssv.Text);
                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        student.avatar = avatarFileName;
                    }
                }

                // Lưu hoặc cập nhật sinh viên
                studentService.InsertUpdate(student);

                // Làm mới bảng dữ liệu
                BindGrid(studentService.GetAll());

                // Xóa đường dẫn ảnh sau khi xử lý
                avatarFilePath = string.Empty;
                MessageBox.Show("Thêm/Cập nhật sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm/cập nhật dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void checkCNganh_CheckedChanged(object sender, EventArgs e)
        {
            
            var listStudents = new List<Student>();
            if (this.checkCNganh.Checked)
                listStudents = studentService.GetAllWhoHasNoMajor();
            else
                listStudents = studentService.GetAll();
            BindGrid(listStudents);
        }

        private void toolDKyChuyenNganh_Click(object sender, EventArgs e)
        {
            DangKy form2 = new DangKy();
            DialogResult result = form2.ShowDialog(); // Hiển thị và chờ người dùng đóng form
            
           
        }

        private void toolThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Bạn có chắc chắn muốn thoát không?",
            "Xác nhận thoát",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close(); // Đóng form hiện tại
            }

        }
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            // Lọc chỉ hiển thị các file ảnh
            openFile.Filter = "Image Files (*.jpg, *.jpeg, *.png, *.gif, *.bmp)|*.jpg; *.jpeg; *.png; *.gif; *.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // Hiển thị ảnh đã chọn lên PictureBox
                pboAnh.Image = Image.FromFile(openFile.FileName);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmssv.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    studentService.Delete(txtmssv.Text);
                    MessageBox.Show("Xóa sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BindGrid(studentService.GetAll());
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                txtmssv.Text = row.Cells[0].Value.ToString();
                txtHoten.Text = row.Cells[1].Value.ToString();
                txtDiem.Text = row.Cells[3].Value.ToString();

                // Tìm và chọn đúng khoa trong combobox
                string facultyName = row.Cells[2].Value.ToString();
                cboKhoa.SelectedIndex = cboKhoa.FindStringExact(facultyName);
            }
        }
        private void ResetForm()
        {
            txtmssv.Clear();
            txtHoten.Clear();
            txtDiem.Clear();
            // Chọn khoa mặc định là "Công Nghệ Thông Tin"
            int index = cboKhoa.FindStringExact("Công Nghệ Thông Tin");
            if (index >= 0)
                cboKhoa.SelectedIndex = index;
            else
                cboKhoa.SelectedIndex = 0; // fallback nếu không tìm thấy

        }

    }
    
}



