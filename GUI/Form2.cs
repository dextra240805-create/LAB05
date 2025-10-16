using BUS;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity.Migrations;

namespace GUI
{
    public partial class DangKy : Form
    {       
        private readonly StudentServer studentService = new StudentServer();
        private readonly FacultyServer facultyService = new FacultyServer();
        private readonly MajorService majorService = new MajorService();
        public DangKy()
        {
            InitializeComponent();
        }
        public Major SelectedMajor { get; private set; }

        private void DangKy_Load(object sender, EventArgs e)
        {
            try
            {
                var listFacultys = facultyService.GetAll();
                FillFalcultyCombobox(listFacultys);
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        
        //Hàm binding list dữ liệu khoa vào combobox có tên hiển thị là tên khoa, giá trị là Mã khoa
        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            this.cboKhoa.DataSource = listFacultys;
            this.cboKhoa.DisplayMember = "FacultyName";
            this.cboKhoa.ValueMember = "FacultyID";
        }

        private void cboKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            Faculty selectedFaculty = cboKhoa.SelectedItem as Faculty;
            if (selectedFaculty != null)
            {
                // Lấy danh sách chuyên ngành theo khoa
                var listMajor = majorService.GetAllbyFaculty(selectedFaculty.facultyID);
                FillMajorComboBox(listMajor);

                // Lấy danh sách sinh viên chưa có chuyên ngành thuộc khoa đó
                var listStudents = studentService.GetAllWhoHasNoMajor(selectedFaculty.facultyID);
                BindGrid(listStudents);
            }
        }
      
        private void BindGrid(List<Student> listStudent)
        {
            dgvDanhSachDK.Rows.Clear();

            if (listStudent == null || listStudent.Count == 0)
            {
                MessageBox.Show("Không có sinh viên nào chưa đăng ký chuyên ngành.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var item in listStudent)
            {
                int index = dgvDanhSachDK.Rows.Add();
                dgvDanhSachDK.Rows[index].Cells[0].Value = false; // checkbox mặc định chưa chọn
                dgvDanhSachDK.Rows[index].Cells[1].Value = item.studentID;
                dgvDanhSachDK.Rows[index].Cells[2].Value = item.fullname;
                dgvDanhSachDK.Rows[index].Cells[3].Value = item.Faculty?.facultyName;
                dgvDanhSachDK.Rows[index].Cells[4].Value = item.Major?.name;
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cboChuyenNganh.SelectedItem is Major selectedMajor)
            {
                foreach (DataGridViewRow row in dgvDanhSachDK.Rows)
                {
                    bool isChecked = Convert.ToBoolean(row.Cells["Column1"].Value);
                    if (isChecked)
                    {
                        string studentID = row.Cells["Column2"].Value.ToString();
                        Student student = studentService.FindById(studentID);
                        if (student != null)
                        {
                            student.majorID = selectedMajor.majorID;
                            studentService.InsertUpdate(student);
                        }
                    }
                }

                MessageBox.Show("Đăng ký chuyên ngành thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Làm mới danh sách sinh viên chưa có chuyên ngành
                Faculty selectedFaculty = cboKhoa.SelectedItem as Faculty;
                if (selectedFaculty != null)
                {
                    var listStudents = studentService.GetAllWhoHasNoMajor(selectedFaculty.facultyID);
                    BindGrid(listStudents);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void FillMajorComboBox(List<Major> listMajors)
        {
            this.cboChuyenNganh.DataSource = listMajors;
            this.cboChuyenNganh.DisplayMember = "name";
            this.cboChuyenNganh.ValueMember = "majorID";
        }
    }
}
