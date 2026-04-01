using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls
{
    public partial class ManageAccountsControl : UserControl
    {
        public ManageAccountsControl()
        {
            InitializeComponent();
            Load += ManageAccountsControl_Load;
        }

        private void ManageAccountsControl_Load(object sender, EventArgs e) => LoadAccounts();
        private void Grid_SelectionChanged(object sender, EventArgs e) => OnSelectionChanged();
        private void BtnRefresh_Click(object sender, EventArgs e) => LoadAccounts();
        private void BtnSave_Click(object sender, EventArgs e) => SaveAccount();
        private void BtnDelete_Click(object sender, EventArgs e) => DeleteAccount();

        private void LoadAccounts()
        {
            List<AccountModel> list = new List<AccountModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();

                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Accounts WHERE Username='ahihi'", conn))
                    {
                        if ((int)checkCmd.ExecuteScalar() == 0)
                        {
                            using (SqlCommand insertCmd = new SqlCommand(
                                "INSERT INTO Accounts (Username, Password, FullName, Role, Status) VALUES ('ahihi', 'nhom3ahihi', 'Super Admin Cấp Cao', 'Admin', 'Active')",
                                conn))
                            {
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM Accounts", conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AccountModel
                            {
                                Username = reader["Username"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Password = reader["Password"].ToString(),
                                Role = reader["Role"].ToString(),
                                Status = reader["Status"]?.ToString() ?? "Active"
                            });
                        }
                    }
                }

                _grid.DataSource = null;
                _grid.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load tài khoản: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnSelectionChanged()
        {
            if (_grid.CurrentRow?.DataBoundItem is AccountModel acc)
            {
                _txtUsername.Text = acc.Username ?? "";
                _txtFullName.Text = acc.FullName ?? "";
                _txtPassword.Text = acc.Password ?? "";
                _cmbRole.SelectedItem = acc.Role ?? "Customer";
                _cmbStatus.SelectedItem = acc.Status ?? "Active";
            }
        }

        private bool CheckSuperAdmin()
        {
            if (_txtSuperAdminPass.Text != "nhom3ahihi")
            {
                MessageBox.Show(
                    "Chỉ có Super Admin (ahihi) mới có quyền Cấp Quyền/Đổi/Xóa!\nVui lòng nhập đúng Mật khẩu xác nhận.",
                    "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void SaveAccount()
        {
            if (string.IsNullOrWhiteSpace(_txtUsername.Text)) return;
            if (!CheckSuperAdmin()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Accounts SET FullName=@fname, Password=@pass, Role=@role, Status=@status WHERE Username=@user";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@fname", _txtFullName.Text ?? "");
                        cmd.Parameters.AddWithValue("@pass", _txtPassword.Text ?? "");
                        cmd.Parameters.AddWithValue("@role", (_cmbRole.SelectedItem ?? "Customer").ToString());
                        cmd.Parameters.AddWithValue("@status", (_cmbStatus.SelectedItem ?? "Active").ToString());
                        cmd.Parameters.AddWithValue("@user", _txtUsername.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật thông tin và phân quyền thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _txtSuperAdminPass.Clear();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteAccount()
        {
            if (string.IsNullOrWhiteSpace(_txtUsername.Text)) return;
            if (!CheckSuperAdmin()) return;

            string user = _txtUsername.Text.Trim();
            if (user == "ahihi" || user == "admin")
            {
                MessageBox.Show("Không thể xóa tài khoản Quản trị gốc của hệ thống!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa vĩnh viễn tài khoản [{user}]?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Accounts WHERE Username=@user", conn))
                    {
                        cmd.Parameters.AddWithValue("@user", user);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã xóa tài khoản thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _txtSuperAdminPass.Clear();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class AccountModel
        {
            public string Username { get; set; }
            public string FullName { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
            public string Status { get; set; }
        }
    }
}

