using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class frm_QLSV : Form
    {
        public frm_QLSV()
        {
            InitializeComponent();
        }

        private void frm_QLSV_Load(object sender, EventArgs e)
        {
            // Thêm các cột vào DataGridView
            dgvStudent.Columns.Add("colMSSV", "MSSV");
            dgvStudent.Columns.Add("colHoTen", "Họ Tên");
            dgvStudent.Columns.Add("colGioiTinh", "Giới Tính");
            dgvStudent.Columns.Add("colDTB", "ĐTB");
            dgvStudent.Columns.Add("colKhoa", "Khoa");

            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Chỉ thêm item cho combobox
            cmbFaculty.Items.AddRange(new string[] { "QTKD", "CNTT", "NNA" });
            cmbFaculty.SelectedIndex = 0;
            optFemale.Checked = true;

            // ❌ Không thêm dữ liệu mẫu
            // ❌ Không gọi AddSampleData()

            UpdateCounts();
        }

        // ❌ XÓA toàn bộ nội dung AddSampleData để không thêm dữ liệu
        private void AddSampleData()
        {
        }

        private int GetSelectedRowIndex(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                if (dgvStudent.Rows[i].Cells["colMSSV"].Value?.ToString() == studentID)
                    return i;
            }
            return -1;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID = txtStudentID.Text.Trim();
                string fullName = txtFullName.Text.Trim();
                float averageScore = float.Parse(txtAverageScore.Text);
                string gender = optMale.Checked ? "Nam" : "Nữ";
                string faculty = cmbFaculty.Text;

                if (string.IsNullOrEmpty(studentID) || string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(txtAverageScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int rowIndex = GetSelectedRowIndex(studentID);

                if (rowIndex == -1) // Thêm mới
                {
                    foreach (DataGridViewRow row in dgvStudent.Rows)
                    {
                        if (row.Cells["colMSSV"].Value?.ToString() == studentID)
                        {
                            MessageBox.Show("Mã SV đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    int index = dgvStudent.Rows.Add();
                    dgvStudent.Rows[index].Cells["colMSSV"].Value = studentID;
                    dgvStudent.Rows[index].Cells["colHoTen"].Value = fullName;
                    dgvStudent.Rows[index].Cells["colGioiTinh"].Value = gender;
                    dgvStudent.Rows[index].Cells["colDTB"].Value = averageScore;
                    dgvStudent.Rows[index].Cells["colKhoa"].Value = faculty;

                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                else // Cập nhật
                {
                    dgvStudent.Rows[rowIndex].Cells["colHoTen"].Value = fullName;
                    dgvStudent.Rows[rowIndex].Cells["colGioiTinh"].Value = gender;
                    dgvStudent.Rows[rowIndex].Cells["colDTB"].Value = averageScore;
                    dgvStudent.Rows[rowIndex].Cells["colKhoa"].Value = faculty;

                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }

                ResetForm();
                UpdateCounts();
            }
            catch (FormatException)
            {
                MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string studentID = txtStudentID.Text.Trim();
            int rowIndex = GetSelectedRowIndex(studentID);
            if (rowIndex == -1)
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvStudent.Rows.RemoveAt(rowIndex);
                MessageBox.Show("Xóa sinh viên thành công!");
                ResetForm();
                UpdateCounts();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchKey = txtFullName.Text.Trim();
                string searchID = txtStudentID.Text.Trim();
                string searchFaculty = cmbFaculty.Text.Trim();

                // Tạo danh sách tạm
                List<DataGridViewRow> matches = new List<DataGridViewRow>();

                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    if (row.IsNewRow) continue;

                    bool match = true;

                    if (!string.IsNullOrEmpty(searchID) &&
                        !row.Cells["colMSSV"].Value.ToString().Contains(searchID))
                        match = false;

                    if (!string.IsNullOrEmpty(searchKey) &&
                        !row.Cells["colHoTen"].Value.ToString().ToLower().Contains(searchKey.ToLower()))
                        match = false;

                    if (!string.IsNullOrEmpty(searchFaculty) &&
                        row.Cells["colKhoa"].Value.ToString() != searchFaculty)
                        match = false;

                    if (match)
                        matches.Add(row);
                }

                dgvStudent.Rows.Clear();

                // Hiển thị lại các dòng phù hợp
                foreach (var r in matches)
                {
                    int idx = dgvStudent.Rows.Add();
                    dgvStudent.Rows[idx].Cells["colMSSV"].Value = r.Cells["colMSSV"].Value;
                    dgvStudent.Rows[idx].Cells["colHoTen"].Value = r.Cells["colHoTen"].Value;
                    dgvStudent.Rows[idx].Cells["colGioiTinh"].Value = r.Cells["colGioiTinh"].Value;
                    dgvStudent.Rows[idx].Cells["colDTB"].Value = r.Cells["colDTB"].Value;
                    dgvStudent.Rows[idx].Cells["colKhoa"].Value = r.Cells["colKhoa"].Value;
                }

                UpdateCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvStudent.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells["colMSSV"].Value?.ToString();
                txtFullName.Text = row.Cells["colHoTen"].Value?.ToString();
                txtAverageScore.Text = row.Cells["colDTB"].Value?.ToString();
                cmbFaculty.Text = row.Cells["colKhoa"].Value?.ToString();

                if (row.Cells["colGioiTinh"].Value?.ToString() == "Nam")
                {
                    optMale.Checked = true;
                    optFemale.Checked = false;
                }
                else
                {
                    optFemale.Checked = true;
                    optMale.Checked = false;
                }
            }
        }

        private void UpdateCounts()
        {
            int maleCount = 0, femaleCount = 0;
            foreach (DataGridViewRow r in dgvStudent.Rows)
            {
                if (r.Cells["colGioiTinh"].Value?.ToString() == "Nam") maleCount++;
                else if (r.Cells["colGioiTinh"].Value?.ToString() == "Nữ") femaleCount++;
            }
            lblTotalMale.Text = $"Tổng SV Nam: {maleCount}";
            lblTotalFemale.Text = $"Nữ: {femaleCount}";
        }

        private void ResetForm()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            optFemale.Checked = true;
            cmbFaculty.SelectedIndex = 0;
        }
    }
}
