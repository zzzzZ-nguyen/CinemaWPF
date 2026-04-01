using System;
using System.Windows;
using System.Windows.Input;
using System.Data.SqlClient;
using System.Data;
using Cinema.Models; // Thêm using này để gọi DatabaseHelper dễ dàng

namespace Cinema
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // 1. KÉO THẢ CỬA SỔ
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        // 2. LẶP LẠI VIDEO NỀN
        private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            mediaElement.Position = TimeSpan.Zero;
            mediaElement.Play();
        }

        // 3. NÚT ĐÓNG (X)
        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // 4. CHUYỂN ĐỔI LOGIN <-> REGISTER
        private void ToggleToRegister_Click(object sender, MouseButtonEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }

        private void ToggleToLogin_Click(object sender, MouseButtonEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        // ==========================================
        // 5. NÚT ĐĂNG NHẬP (SỬ DỤNG CineWorldDB)
        // ==========================================
        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsernameLogin.Text.Trim();
            string password = txtPasswordLogin.Password.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Dùng chung chuỗi kết nối từ DatabaseHelper để đồng bộ
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();
                    string query = "SELECT Role, Status FROM Accounts WHERE Username = @User AND Password = @Pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", username);
                        cmd.Parameters.AddWithValue("@Pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["Role"].ToString();
                                string status = reader["Status"]?.ToString() ?? "Active";

                                if (status == "Locked")
                                {
                                    MessageBox.Show("Tài khoản đã bị khóa!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Stop);
                                    return;
                                }

                                // PHÂN QUYỀN
                                if (role == "Admin" || role == "Staff")
                                {
                                    MainWindow adminWin = new MainWindow();
                                    adminWin.Show();
                                    this.Close();
                                }
                                else // Mặc định là Customer
                                {
                                    Cinema.trangkhach.AssitWindow guestWin = new Cinema.trangkhach.AssitWindow();
                                    guestWin.Show();
                                    this.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ==========================================
        // 6. NÚT ĐĂNG KÝ (LƯU VÀO CineWorldDB)
        // ==========================================
        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsernameReg.Text.Trim();
            string email = txtEmailReg.Text.Trim();
            string password = txtPasswordReg.Password;
            string confirm = txtConfirmPasswordReg.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Không được để trống thông tin!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận chưa khớp!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng tên
                    string checkSql = "SELECT COUNT(*) FROM Accounts WHERE Username = @User";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@User", username);
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Chèn dữ liệu mới
                    string insertSql = "INSERT INTO Accounts (Username, Password, FullName, Role, Status) " +
                                     "VALUES (@User, @Pass, @Name, 'Customer', 'Active')";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@User", username);
                        insertCmd.Parameters.AddWithValue("@Pass", password);
                        insertCmd.Parameters.AddWithValue("@Name", email); // Lưu email vào cột FullName

                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đăng ký thành công! Hãy đăng nhập ngay.", "Thành công");
                ToggleToLogin_Click(null, null); // Quay lại trang Login
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}