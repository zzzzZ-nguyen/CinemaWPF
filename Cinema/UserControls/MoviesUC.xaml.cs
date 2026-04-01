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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cinema.UserControls
{
    public partial class MoviesUC : UserControl
    {
        // Danh sách lưu trữ Phim
        public ObservableCollection<MovieModel> MoviesList { get; set; }

        public MoviesUC()
        {
            InitializeComponent();

            // Khởi tạo dữ liệu mẫu (Fake data)
            MoviesList = new ObservableCollection<MovieModel>
            {
                new MovieModel { Title = "Dragon Ball: Super", Genre = "Anime, Action", Duration = 120 },
                new MovieModel { Title = "One Piece: Red", Genre = "Anime, Adventure", Duration = 115 },
                new MovieModel { Title = "Naruto: The Last", Genre = "Anime, Romance", Duration = 112 },
                new MovieModel { Title = "Bleach: Blood War", Genre = "Anime, Action", Duration = 130 }
            };

            // Gắn danh sách vào ListView
            lvMovies.ItemsSource = MoviesList;
        }

        // Sự kiện khi chọn một phim trong danh sách (đẩy data sang form bên phải)
        private void lvMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvMovies.SelectedItem is MovieModel selectedMovie)
            {
                txtTitle.Text = selectedMovie.Title;
                txtGenre.Text = selectedMovie.Genre;
                txtDuration.Text = selectedMovie.Duration.ToString();
            }
        }

        // Chức năng: Thêm phim
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtGenre.Text) || string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin phim!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra xem thời lượng có phải là số không
            if (!int.TryParse(txtDuration.Text, out int duration))
            {
                MessageBox.Show("Thời lượng phim phải là một con số (phút)!", "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Thêm vào danh sách
            MoviesList.Add(new MovieModel
            {
                Title = txtTitle.Text,
                Genre = txtGenre.Text,
                Duration = duration
            });

            MessageBox.Show("Thêm phim thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            ClearForm();
        }

        // Chức năng: Cập nhật (Sửa) phim
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (lvMovies.SelectedItem is MovieModel selectedMovie)
            {
                if (!int.TryParse(txtDuration.Text, out int duration))
                {
                    MessageBox.Show("Thời lượng phim phải là một con số (phút)!", "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Cập nhật giá trị
                selectedMovie.Title = txtTitle.Text;
                selectedMovie.Genre = txtGenre.Text;
                selectedMovie.Duration = duration;

                // Làm mới lại giao diện của ListView
                lvMovies.Items.Refresh();

                MessageBox.Show("Cập nhật phim thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phim trong danh sách để cập nhật!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Chức năng: Xóa phim
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lvMovies.SelectedItem is MovieModel selectedMovie)
            {
                MessageBoxResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa phim '{selectedMovie.Title}' không?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    MoviesList.Remove(selectedMovie);
                    ClearForm();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phim trong danh sách để xóa!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Hàm hỗ trợ: Xóa trắng form nhập liệu
        private void ClearForm()
        {
            txtTitle.Clear();
            txtGenre.Clear();
            txtDuration.Clear();
            lvMovies.SelectedItem = null;
        }
    }

    // Model chứa thông tin của Phim
    public class MovieModel
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
    }
}
