using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using Cinema.Models; // Dùng chung chuỗi kết nối của DatabaseHelper

namespace Cinema.AdminViews
{
    // Model tạm để hiển thị danh sách
    public class AccountModel
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }

    public partial class ManageAccountsUC : UserControl
    {
        public ManageAccountsUC()
        {
            InitializeComponent();
            LoadAccounts();
        }

        // 1. Kéo toàn bộ tài khoản từ SQL Server (kể cả tài khoản khách mới đăng ký)
        private void LoadAccounts()
        {
            List<AccountModel> list = new List<AccountModel>();
            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();

                    // TỰ ĐỘNG TẠO TÀI KHOẢN SUPER ADMIN NẾU CHƯA CÓ
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Accounts WHERE Username='ahihi'", conn);
                    if ((int)checkCmd.ExecuteScalar() == 0)
                    {
                        SqlCommand insertCmd = new SqlCommand("INSERT INTO Accounts (Username, Password, FullName, Role, Status) VALUES ('ahihi', 'nhom3ahihi', 'Super Admin Cấp Cao', 'Admin', 'Active')", conn);
                        insertCmd.ExecuteNonQuery();
                    }

                    // Kéo danh sách
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Accounts", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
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
                AccountsListView.ItemsSource = list;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load tài khoản: " + ex.Message); }
        }

        // 2. Nút Làm Mới
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAccounts();
        }

        // 3. Khi click chọn 1 tài khoản bên trái thì nạp thông tin qua bên phải
        private void AccountsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AccountsListView.SelectedItem is AccountModel acc)
            {
                txtUsername.Text = acc.Username;
                txtFullName.Text = acc.FullName;
                txtPassword.Text = acc.Password;
                cmbRole.Text = acc.Role;
                cmbStatus.Text = acc.Status;
            }
        }

        // 4. LƯU/CẤP QUYỀN (CHỈ DÀNH CHO SUPER ADMIN)
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text)) return;

            // XÁC THỰC BẢO MẬT: Bắt buộc nhập pass của ahihi
            if (txtSuperAdminPass.Password != "nhom3ahihi")
            {
                MessageBox.Show("Chỉ có Super Admin (ahihi) mới có quyền Cấp Quyền/Đổi Thông Tin!\nVui lòng nhập đúng Mật khẩu xác nhận.", "Từ chối truy cập", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Accounts SET FullName=@fname, Password=@pass, Role=@role, Status=@status WHERE Username=@user";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fname", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.Text);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Cập nhật thông tin và phân quyền thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                txtSuperAdminPass.Clear(); // Xóa pass sau khi đổi xong
                LoadAccounts();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // 5. XÓA TÀI KHOẢN (CHỈ DÀNH CHO SUPER ADMIN)
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text)) return;

            // XÁC THỰC BẢO MẬT: Bắt buộc nhập pass của ahihi
            if (txtSuperAdminPass.Password != "nhom3ahihi")
            {
                MessageBox.Show("Chỉ có Super Admin (ahihi) mới có quyền Xóa Tài Khoản!\nVui lòng nhập đúng Mật khẩu xác nhận.", "Từ chối truy cập", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Chống tự hủy diệt tài khoản Super Admin
            if (txtUsername.Text == "ahihi" || txtUsername.Text == "admin")
            {
                MessageBox.Show("Không thể xóa tài khoản Quản trị gốc của hệ thống!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa vĩnh viễn tài khoản [{txtUsername.Text}]?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Accounts WHERE Username=@user", conn);
                        cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Đã xóa tài khoản thành công!", "Thành công");
                    txtSuperAdminPass.Clear();
                    LoadAccounts();
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
    }
}