using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
using Cinema.Models;

namespace Cinema.trangkhach
{
    public class Seat
    {
        public string SeatName { get; set; }
        public bool IsBooked { get; set; }
    }

    public partial class AssitWindow : Window
    {
        private List<Movie> _allMovies;
        public ObservableCollection<Movie> DisplayMovies { get; set; }

        public AssitWindow()
        {
            InitializeComponent();
            LoadData(); // Gọi hàm load từ Database
            this.DataContext = this;

            MainFrame.Visibility = Visibility.Collapsed;
            HomePageContent.Visibility = Visibility.Visible;

            MainFrame.Navigated += MainFrame_Navigated;
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainFrame.Content == null)
            {
                MainFrame.Visibility = Visibility.Collapsed;
                HomePageContent.Visibility = Visibility.Visible;
            }
            else
            {
                MainFrame.Visibility = Visibility.Visible;
                HomePageContent.Visibility = Visibility.Collapsed;
            }
        }

        // ===============================================
        // LẤY 18 BỘ PHIM TỪ SQL SERVER
        // ===============================================
        private void LoadData()
        {
            try
            {
                // Móc dữ liệu thật từ SQL Server thông qua DatabaseHelper
                Cinema.Models.UserData.AllMovies = Cinema.Models.DatabaseHelper.GetAllMovies();

                // Gán dữ liệu vào biến cục bộ
                _allMovies = Cinema.Models.UserData.AllMovies;

                // Cập nhật giao diện (Chỉ hiện phim 'Đang chiếu')
                if (_allMovies != null && _allMovies.Count > 0)
                {
                    UpdateList(_allMovies.Where(m => m.Status == "Đang chiếu").ToList());
                }
                else
                {
                    MessageBox.Show("Chưa có bộ phim nào trong Database, hãy kiểm tra lại SQL Server!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL SQL Server: " + ex.Message);
            }
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text == "Tìm phim, diễn viên...") { txtSearch.Text = ""; txtSearch.Foreground = Brushes.White; }
            SearchBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4A05D"));
        }

        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Tìm phim, diễn viên..."; txtSearch.Foreground = Brushes.Gray; }
            SearchBorder.BorderBrush = Brushes.Transparent;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch == null || _allMovies == null || txtSearch.Text == "Tìm phim, diễn viên...") return;
            string key = txtSearch.Text.ToLower();
            UpdateList(_allMovies.Where(m => m.Title.ToLower().Contains(key) || (m.Actor != null && m.Actor.ToLower().Contains(key))).ToList());
        }

        private void MovieCard_Click(object sender, MouseButtonEventArgs e)
        {
            var movie = (sender as Border)?.DataContext as Movie;
            if (movie != null)
            {
                HomePageContent.Visibility = Visibility.Collapsed;
                MainFrame.Visibility = Visibility.Visible;
                while (MainFrame.CanGoBack) { MainFrame.RemoveBackEntry(); }
                MainFrame.Navigate(new MovieDetailPage(movie));
            }
        }

        private void Menu_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock tb)
            {
                string menuText = tb.Text;

                HomePageContent.Visibility = Visibility.Collapsed;
                MainFrame.Visibility = Visibility.Visible;

                if (menuText.Contains("Trang chủ"))
                {
                    MainFrame.Visibility = Visibility.Collapsed;
                    HomePageContent.Visibility = Visibility.Visible;
                    MainFrame.Content = null;
                }
                else if (menuText.Contains("Lịch chiếu"))
                {
                    MainFrame.Navigate(new SchedulePage());
                }
                else if (menuText.Contains("Vé của tôi"))
                {
                    MainFrame.Navigate(new MyTicketsPage());
                }
            }
        }

        private void FilterCriteria_Click(object sender, MouseButtonEventArgs e)
        {
            var selectedBorder = sender as Border;
            if (selectedBorder == null || _allMovies == null) return;
            string genre = selectedBorder.Tag?.ToString();
            if (string.IsNullOrEmpty(genre)) return;

            var filteredList = _allMovies.Where(m =>
                m.Genre != null && m.Genre.IndexOf(genre, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();

            UpdateList(filteredList);

            if (GenreFilterPanel != null)
            {
                foreach (var child in GenreFilterPanel.Children)
                {
                    if (child is Border border)
                    {
                        border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1B"));
                        if (border.Child is TextBlock tb) tb.Foreground = Brushes.Gray;
                    }
                }
            }
            selectedBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4A05D"));
            if (selectedBorder.Child is TextBlock selectedText) selectedText.Foreground = Brushes.Black;
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            if (_allMovies == null) return;

            UpdateList(_allMovies.Where(m => m.Status == "Đang chiếu").ToList());

            if (GenreFilterPanel != null)
            {
                foreach (var child in GenreFilterPanel.Children)
                {
                    if (child is Border border)
                    {
                        border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1B"));
                        if (border.Child is TextBlock tb) tb.Foreground = Brushes.Gray;
                    }
                }
            }
        }

        private void UpdateList(List<Movie> list)
        {
            if (DisplayMovies == null) DisplayMovies = new ObservableCollection<Movie>();
            DisplayMovies.Clear();
            foreach (var m in list) DisplayMovies.Add(m);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void FilterType_Click(object sender, MouseButtonEventArgs e)
        {
            var tb = sender as TextBlock;
            if (tb == null) return;
            UpdateList(_allMovies.Where(m => m.Status == tb.Text).ToList());
            foreach (var child in TabPanel.Children) if (child is TextBlock t) t.Foreground = Brushes.Gray;
            tb.Foreground = Brushes.White;
        }

        private void Logout_Click(object sender, MouseButtonEventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Window loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}