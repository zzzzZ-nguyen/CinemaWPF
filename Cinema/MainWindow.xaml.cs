using Cinema.AdminViews;
using Cinema.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Cinema
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private int _currentIndex = 0;
        private List<MovieBanner> _banners;

        public MainWindow()
        {
            InitializeComponent();
            LoadBanners();
            StartSlideshow();

            // Nạp danh sách phim đang chiếu ngay khi mở cửa sổ
            LoadNowShowingMovies();
        }

        // ==========================================
        // 1. HÀM LẤY DANH SÁCH PHIM TỪ SQL VÀ HIỂN THỊ
        // ==========================================
        private void LoadNowShowingMovies()
        {
            try
            {
                if (Cinema.Models.UserData.AllMovies == null || Cinema.Models.UserData.AllMovies.Count == 0)
                {
                    Cinema.Models.UserData.AllMovies = Cinema.Models.DatabaseHelper.GetAllMovies();
                }

                if (Cinema.Models.UserData.AllMovies != null)
                {
                    var nowShowing = Cinema.Models.UserData.AllMovies
                        .Where(m => m.Status == "Đang chiếu")
                        .ToList();

                    AdminNowShowingList.ItemsSource = nowShowing;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phim: " + ex.Message);
            }
        }

        private void LoadBanners()
        {
            _banners = new List<MovieBanner>
            {
                new MovieBanner { Image = "/Img/goku.jpg", Title = "Dragon Ball: Super", Desc = "Goku và những người bạn đối mặt với các thực thể thần thánh." },
                new MovieBanner { Image = "/Img/onepiece.jpg", Title = "One Piece: Red", Desc = "Hành trình tại đảo âm nhạc và cuộc gặp gỡ định mệnh với Uta." },
                new MovieBanner { Image = "/Img/naruto.jpg", Title = "Naruto: The Last", Desc = "Nhiệm vụ giải cứu Hanabi và bảo vệ Trái Đất khỏi mặt trăng rơi." }
            };
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) this.DragMove();
        }

        private void StartSlideshow()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _timer.Tick += (s, e) => {
                if (_banners == null || _banners.Count == 0) return;
                _currentIndex = (_currentIndex + 1) % _banners.Count;
                TransitionNextMovie(_banners[_currentIndex]);
            };
            _timer.Start();
        }

        // ==========================================
        // 2. FIX LỖI HIỆU ỨNG CHUYỂN BANNER
        // ==========================================
        private void TransitionNextMovie(MovieBanner movie)
        {
            DoubleAnimation fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(500));
            fadeOut.Completed += (s, e) => {
                try
                {
                    BannerImage.ImageSource = new BitmapImage(new Uri(movie.Image, UriKind.RelativeOrAbsolute));
                    BannerTitle.Text = movie.Title;
                    BannerDesc.Text = movie.Desc;
                }
                catch { }
                DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(500));

                // Đã sửa lại: Áp dụng Animation trực tiếp lên Title và Desc
                BannerImage.BeginAnimation(Brush.OpacityProperty, fadeIn);
                BannerTitle.BeginAnimation(UIElement.OpacityProperty, fadeIn);
                BannerDesc.BeginAnimation(UIElement.OpacityProperty, fadeIn);
            };

            BannerImage.BeginAnimation(Brush.OpacityProperty, fadeOut);
            BannerTitle.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            BannerDesc.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        // ==========================================
        // 3. CÁC NÚT MENU CHUYỂN TRANG
        // ==========================================
        private void homebtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = null;
            MainContentControl.Visibility = Visibility.Collapsed;
            HomeContent.Visibility = Visibility.Visible;
            LoadNowShowingMovies(); // Làm mới danh sách phim
        }

        private void manageMoviesBtn_Click(object sender, RoutedEventArgs e)
        {
            HomeContent.Visibility = Visibility.Collapsed;
            MainContentControl.Visibility = Visibility.Visible;
            MainContentControl.Content = new ManageMoviesUC();
        }

        private void manageSchedulesBtn_Click(object sender, RoutedEventArgs e)
        {
            HomeContent.Visibility = Visibility.Collapsed;
            MainContentControl.Visibility = Visibility.Visible;
            MainContentControl.Content = new Cinema.AdminViews.ManageSchedulesUC();
        }

        private void manageTicketsBtn_Click(object sender, RoutedEventArgs e)
        {
            HomeContent.Visibility = Visibility.Collapsed;
            MainContentControl.Visibility = Visibility.Visible;
            // Đã fix: Trỏ đúng vào trang quản lý vé của Admin
            MainContentControl.Content = new Cinema.AdminViews.ManageTicketsUC();
        }

        private void accountbtn_Click(object sender, RoutedEventArgs e)
        {
            HomeContent.Visibility = Visibility.Collapsed;
            MainContentControl.Visibility = Visibility.Visible;
            MainContentControl.Content = new Cinema.AdminViews.ManageAccountsUC();
        }

        private void logoutBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Xác nhận đăng xuất khỏi hệ thống Admin?",
                "Đăng xuất", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                Window loginWin = new LoginWindow();
                loginWin.Show();

                List<Window> windowsToClose = new List<Window>();
                foreach (Window window in Application.Current.Windows)
                {
                    if (window != loginWin) windowsToClose.Add(window);
                }
                windowsToClose.ForEach(w => w.Close());
            }
        }

        // ==========================================
        // 4. TÍNH NĂNG TÌM KIẾM THEO THỜI GIAN THỰC
        // ==========================================
        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Ẩn/hiện chữ "Tìm kiếm tên phim..." (Placeholder)
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                SearchPlaceholder.Visibility = Visibility.Visible;
            else
                SearchPlaceholder.Visibility = Visibility.Collapsed;

            // Logic Lọc phim mượt mà (chỉ tìm trong phim Đang chiếu)
            string keyword = txtSearch.Text.ToLower().Trim();

            if (Cinema.Models.UserData.AllMovies != null)
            {
                var filteredMovies = Cinema.Models.UserData.AllMovies
                    .Where(m => m.Status == "Đang chiếu" &&
                               (m.Title.ToLower().Contains(keyword) ||
                               (m.Actor != null && m.Actor.ToLower().Contains(keyword))))
                    .ToList();

                // Đổ danh sách mới lọc được ra màn hình
                AdminNowShowingList.ItemsSource = filteredMovies;
            }
        }
        private void manageStaffBtn_Click(object sender, RoutedEventArgs e)
        {
            // 1. Ẩn nội dung trang chủ (Banner, Now Showing...)
            HomeContent.Visibility = Visibility.Collapsed;

            // 2. Hiện Frame nội dung chính
            MainContentControl.Visibility = Visibility.Visible;

            // 3. Điều hướng Frame đến trang StaffUC
            // Giả sử StaffUC nằm trong namespace Cinema.AdminViews
            MainContentControl.Content = new Cinema.AdminViews.StaffUC();

            // 4. (Tùy chọn) Đổi màu hoặc trạng thái active của nút nếu bạn có logic đó
        }
    }

    public class MovieBanner
    {
        public string Image { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
    }
}