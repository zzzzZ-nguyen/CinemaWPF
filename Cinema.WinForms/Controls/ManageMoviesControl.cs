using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls
{
    public partial class ManageMoviesControl : UserControl
    {
        private Movie _selectedMovie;

        public ManageMoviesControl()
        {
            InitializeComponent();
            Load += ManageMoviesControl_Load;
        }

        private void ManageMoviesControl_Load(object sender, EventArgs e) => LoadMovies();
        private void Grid_SelectionChanged(object sender, EventArgs e) => OnSelectionChanged();
        private void BtnClear_Click(object sender, EventArgs e) => ClearForm();
        private void BtnSave_Click(object sender, EventArgs e) => SaveMovie();
        private void BtnDelete_Click(object sender, EventArgs e) => DeleteMovie();
        private void BtnReload_Click(object sender, EventArgs e) => LoadMovies();

        private void LoadMovies()
        {
            try
            {
                UserData.AllMovies = DatabaseHelper.GetAllMovies();
                _grid.DataSource = null;
                _grid.DataSource = UserData.AllMovies;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phim: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnSelectionChanged()
        {
            if (_grid.CurrentRow?.DataBoundItem is Movie movie)
            {
                _selectedMovie = movie;
                _txtTitle.Text = movie.Title ?? "";
                _txtGenre.Text = movie.Genre ?? "";
                _txtActor.Text = movie.Actor ?? "";
                _txtPoster.Text = movie.Poster ?? "";
                _cmbStatus.SelectedItem = movie.Status == "Đang chiếu" ? "Đang chiếu" : "Sắp chiếu";
            }
        }

        private void ClearForm()
        {
            _selectedMovie = null;
            _grid.ClearSelection();
            _txtTitle.Text = "";
            _txtGenre.Text = "";
            _txtActor.Text = "";
            _txtPoster.Text = "";
            _cmbStatus.SelectedIndex = 0;
        }

        private void SaveMovie()
        {
            if (string.IsNullOrWhiteSpace(_txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phim!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (UserData.AllMovies == null) UserData.AllMovies = new System.Collections.Generic.List<Movie>();

            if (_selectedMovie == null)
            {
                var newMovie = new Movie
                {
                    Title = _txtTitle.Text.Trim(),
                    Genre = _txtGenre.Text.Trim(),
                    Actor = _txtActor.Text.Trim(),
                    Poster = _txtPoster.Text.Trim(),
                    Status = (_cmbStatus.SelectedItem ?? "Đang chiếu").ToString()
                };
                UserData.AllMovies.Add(newMovie);
                MessageBox.Show("Thêm phim thành công!");
            }
            else
            {
                _selectedMovie.Title = _txtTitle.Text.Trim();
                _selectedMovie.Genre = _txtGenre.Text.Trim();
                _selectedMovie.Actor = _txtActor.Text.Trim();
                _selectedMovie.Poster = _txtPoster.Text.Trim();
                _selectedMovie.Status = (_cmbStatus.SelectedItem ?? "Đang chiếu").ToString();
                MessageBox.Show("Cập nhật phim thành công!");
            }

            _grid.DataSource = null;
            _grid.DataSource = UserData.AllMovies.ToList();
            ClearForm();
        }

        private void DeleteMovie()
        {
            if (_selectedMovie == null)
            {
                MessageBox.Show("Vui lòng chọn một phim trong danh sách để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa phim '{_selectedMovie.Title}'?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            UserData.AllMovies.Remove(_selectedMovie);
            MessageBox.Show("Xóa thành công!");

            _grid.DataSource = null;
            _grid.DataSource = UserData.AllMovies.ToList();
            ClearForm();
        }
    }
}

