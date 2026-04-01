using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Cinema.UserControls
{
    public partial class AccountUC : UserControl
    {
        public ObservableCollection<UserModel> UsersList { get; set; }

        public AccountUC()
        {
            InitializeComponent();

            // Khởi tạo dữ liệu mẫu có thêm DisplayName và Password
            UsersList = new ObservableCollection<UserModel>
            {
                new UserModel { DisplayName = "đnguyen", Username = "ahihi", Password = "nhom3ahihi", Role = "Admin", RegDate = DateTime.Now.AddDays(-10).ToString("dd/MM/yyyy") },
                new UserModel { DisplayName = "cuong", Username = "tricuong99", Password = "123", Role = "Staff", RegDate = DateTime.Now.AddDays(-2).ToString("dd/MM/yyyy") },
                new UserModel { DisplayName = "quan", Username = "guest_01", Password = "123", Role = "Guest", RegDate = DateTime.Now.ToString("dd/MM/yyyy") }
            };

            lvAccounts.ItemsSource = UsersList;
        }

        // Khi bấm vào 1 dòng trong bảng
        private void lvAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvAccounts.SelectedItem is UserModel selectedUser)
            {
                txtDisplayName.Text = selectedUser.DisplayName;
                txtUsername.Text = selectedUser.Username;
                txtPassword.Text = selectedUser.Password;
                txtRegDate.Text = selectedUser.RegDate; // Hiện ngày tạo

                foreach (ComboBoxItem item in cbRole.Items)
                {
                    if (item.Content.ToString() == selectedUser.Role)
                    {
                        cbRole.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        // Thêm tài khoản
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtDisplayName.Text) || cbRole.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập Tên hiển thị, Username và chọn Role!", "Cảnh báo");
                return;
            }

            UsersList.Add(new UserModel
            {
                DisplayName = txtDisplayName.Text,
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                Role = ((ComboBoxItem)cbRole.SelectedItem).Content.ToString(),
                RegDate = DateTime.Now.ToString("dd/MM/yyyy")
            });

            MessageBox.Show("Thêm thành công!");
            ClearForm();
        }

        // Cập nhật tài khoản (Lưu thay đổi)
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (lvAccounts.SelectedItem is UserModel selectedUser && cbRole.SelectedItem != null)
            {
                selectedUser.DisplayName = txtDisplayName.Text;
                selectedUser.Username = txtUsername.Text;
                selectedUser.Password = txtPassword.Text;
                selectedUser.Role = ((ComboBoxItem)cbRole.SelectedItem).Content.ToString();

                lvAccounts.Items.Refresh(); // Báo cho bảng cập nhật UI
                MessageBox.Show("Cập nhật thành công!");
            }
        }

        // Xóa tài khoản
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lvAccounts.SelectedItem is UserModel selectedUser)
            {
                if (selectedUser.Role == "Admin")
                {
                    MessageBox.Show("Không thể xóa Admin!");
                    return;
                }

                UsersList.Remove(selectedUser);
                ClearForm();
            }
        }

        private void ClearForm()
        {
            txtDisplayName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtRegDate.Text = "--/--/----";
            cbRole.SelectedIndex = -1;
            lvAccounts.SelectedItem = null;
        }
    }

    // Model thêm DisplayName và Password
    public class UserModel
    {
        public string DisplayName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string RegDate { get; set; }
    }
}
