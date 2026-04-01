using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Cinema.Models; // Đảm bảo bạn đã có using Models

namespace Cinema.AdminViews
{
    public partial class ManageMoviesUC : UserControl
    {
        // Biến lưu phim đang được chọn (nếu có)
        private Movie _selectedMovie = null;

        public ManageMoviesUC()
        {
            InitializeComponent();
            LoadMovies();
        }

        // Tải dữ liệu vào ListView
        private void LoadMovies()
        {
            // Lấy dữ liệu mới nhất từ SQL Server
            UserData.AllMovies = DatabaseHelper.GetAllMovies();

            MoviesListView.ItemsSource = null;
            MoviesListView.ItemsSource = UserData.AllMovies;
        }

        // Khi click vào 1 dòng trong danh sách, hiển thị thông tin sang bên phải
        private void MoviesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MoviesListView.SelectedItem is Movie movie)
            {
                _selectedMovie = movie;
                txtTitle.Text = movie.Title;
                txtGenre.Text = movie.Genre;
                txtActor.Text = movie.Actor;
                txtPoster.Text = movie.Poster;

                if (movie.Status == "Đang chiếu") cmbStatus.SelectedIndex = 0;
                else cmbStatus.SelectedIndex = 1;
            }
        }

        // Xóa trắng form để chuẩn bị thêm phim mới
        private void BtnClearForm_Click(object sender, RoutedEventArgs e)
        {
            _selectedMovie = null;
            MoviesListView.SelectedItem = null;
            txtTitle.Text = "";
            txtGenre.Text = "";
            txtActor.Text = "";
            txtPoster.Text = "";
            cmbStatus.SelectedIndex = 0;
        }

        // Nút Lưu (Dùng cho cả Thêm Mới và Cập Nhật)
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phim!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedMovie == null)
            {
                // Thêm phim mới
                Movie newMovie = new Movie
                {
                    Title = txtTitle.Text,
                    Genre = txtGenre.Text,
                    Actor = txtActor.Text,
                    Poster = txtPoster.Text,
                    Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString()
                };
                UserData.AllMovies.Add(newMovie);
                MessageBox.Show("Thêm phim thành công!");
            }
            else
            {
                // Cập nhật phim hiện tại
                _selectedMovie.Title = txtTitle.Text;
                _selectedMovie.Genre = txtGenre.Text;
                _selectedMovie.Actor = txtActor.Text;
                _selectedMovie.Poster = txtPoster.Text;
                _selectedMovie.Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString();
                MessageBox.Show("Cập nhật phim thành công!");
            }

            LoadMovies(); // Refresh lại danh sách
            BtnClearForm_Click(null, null); // Xóa trắng form
        }

        // Nút Xóa Phim
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMovie == null)
            {
                MessageBox.Show("Vui lòng chọn một phim trong danh sách để xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa phim '{_selectedMovie.Title}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                UserData.AllMovies.Remove(_selectedMovie);
                MessageBox.Show("Xóa thành công!");
                LoadMovies();
                BtnClearForm_Click(null, null);
            }
        }
    }
}