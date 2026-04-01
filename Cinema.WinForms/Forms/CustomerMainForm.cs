using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;
using Cinemaa.Utils;
using Cinemaa.Controls.Customer;

namespace Cinemaa.Forms
{
    public partial class CustomerMainForm : Form
    {
        private List<Movie> _allMovies = new List<Movie>();
        private Movie _currentMovie;

        public CustomerMainForm()
        {
            InitializeComponent();
            LoadAssetsIntoHome();

            WireUi();
            Load += (_, __) => RefreshMovies();
        }

        private void LoadAssetsIntoHome()
        {
            try
            {
                var assetsDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
                if (!System.IO.Directory.Exists(assetsDir)) return;

                var imageFiles = System.IO.Directory.GetFiles(assetsDir)
                    .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                foreach (var img in imageFiles)
                {
                    var pb = new PictureBox();
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Size = new Size(120, 80);
                    try
                    {
                        pb.Image = Image.FromFile(img);
                    }
                    catch { continue; }
                    _moviesFlow.Controls.Add(pb);
                }
            }
            catch
            {
            }
        }

        private void WireUi()
        {
            _btnHome.Click += (_, __) => ShowHome();
            _btnSchedule.Click += (_, __) => Navigate(new ScheduleControl(), "Schedule");
            _btnMyTickets.Click += (_, __) => Navigate(new MyTicketsControl(), "My tickets");

            _txtSearch.GotFocus += (_, __) =>
            {
                if (_txtSearch.Text == "Search movies...") _txtSearch.Text = "";
            };
            _txtSearch.LostFocus += (_, __) =>
            {
                if (string.IsNullOrWhiteSpace(_txtSearch.Text)) _txtSearch.Text = "Search movies...";
            };
            _txtSearch.TextChanged += (_, __) =>
            {
                if (!IsHandleCreated) return;
                if (_txtSearch.Focused) RenderMovieCards(FilterMovies(_txtSearch.Text));
            };
        }

        private void ShowHome()
        {
            _pageHost.Visible = false;
            _homeContent.Visible = true;
        }

        private void RefreshMovies()
        {
            try
            {
                _allMovies = DatabaseHelper.GetAllMovies() ?? new List<Movie>();
                UserData.AllMovies = _allMovies;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách phim: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _allMovies = new List<Movie>();
            }

            RenderMovieCards(_allMovies);
        }

        private List<Movie> FilterMovies(string query)
        {
            string q = (query ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q) || q == "Search movies...") return _allMovies;

            return _allMovies
                .Where(m =>
                    (m?.Title ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (m?.Genre ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (m?.Actor ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        private void RenderMovieCards(List<Movie> movies)
        {
            _moviesFlow.SuspendLayout();
            try
            {
                _moviesFlow.Controls.Clear();
                foreach (var m in movies ?? new List<Movie>())
                {
                    var card = new MovieCardControl(m);
                    card.MovieSelected += (_, movie) => OpenMovieDetail(movie);
                    _moviesFlow.Controls.Add(card);
                }
            }
            finally
            {
                _moviesFlow.ResumeLayout(true);
            }
        }

        private void OpenMovieDetail(Movie movie)
        {
            _currentMovie = movie;
            var detail = new MovieDetailControl(movie);
            detail.BackRequested += (_, __) => ShowHome();
            detail.BookRequested += (_, m) => OpenBooking(m);
            Navigate(detail, "Movie detail");
        }

        private void OpenBooking(Movie movie)
        {
            var booking = new BookingControl(movie);
            booking.BackRequested += (_, __) => OpenMovieDetail(movie);
            booking.BookingCompleted += (_, __) => Navigate(new MyTicketsControl(), "My tickets");
            Navigate(booking, "Booking");
        }

        private void Navigate(UserControl next, string title)
        {
            if (next == null) return;

            _homeContent.Visible = false;
            _pageHost.Visible = true;

            _pageHost.SuspendLayout();
            try
            {
                foreach (Control c in _pageHost.Controls) c.Dispose();
                _pageHost.Controls.Clear();

                next.Dock = DockStyle.Fill;
                _pageHost.Controls.Add(next);
            }
            finally
            {
                _pageHost.ResumeLayout(true);
            }

            Text = "Cinemaa - Customer - " + (title ?? "");
        }
    }
}

