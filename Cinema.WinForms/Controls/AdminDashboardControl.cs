using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls
{
    public partial class AdminDashboardControl : UserControl
    {
        private Timer _timer;
        private int _currentIndex;
        private readonly List<MovieBanner> _banners;

        public AdminDashboardControl()
        {
            InitializeComponent();

            _banners = new List<MovieBanner>
            {
                new MovieBanner { Image = Path.Combine("Assets","Img","goku.jpg"), Title = "Dragon Ball: Super", Desc = "Goku và những người bạn đối mặt với các thực thể thần thánh." },
                new MovieBanner { Image = Path.Combine("Assets","Img","onepiece.jpg"), Title = "One Piece: Red", Desc = "Hành trình tại đảo âm nhạc và cuộc gặp gỡ định mệnh với Uta." },
                new MovieBanner { Image = Path.Combine("Assets","Img","naruto.jpg"), Title = "Naruto: The Last", Desc = "Nhiệm vụ giải cứu Hanabi và bảo vệ Trái Đất khỏi mặt trăng rơi." }
            };

            _timer = new Timer { Interval = 5000 };
            _timer.Tick += Timer_Tick;
        }

        private void AdminDashboardControl_Load(object sender, EventArgs e)
        {
            LoadNowShowingMovies();
            if (_banners.Count > 0) ShowBanner(_banners[0]);
            _timer.Start();
        }

        private void AdminDashboardControl_Disposed(object sender, EventArgs e)
        {
            _timer?.Stop();
            _timer?.Dispose();
            _timer = null;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_banners.Count == 0) return;
            _currentIndex = (_currentIndex + 1) % _banners.Count;
            ShowBanner(_banners[_currentIndex]);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void LoadNowShowingMovies()
        {
            try
            {
                if (UserData.AllMovies == null || UserData.AllMovies.Count == 0)
                {
                    UserData.AllMovies = DatabaseHelper.GetAllMovies();
                }
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phim: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            if (UserData.AllMovies == null)
            {
                _grid.DataSource = null;
                return;
            }

            string keyword = (_txtSearch.Text ?? "").ToLower().Trim();
            var filtered = UserData.AllMovies
                .Where(m => m != null && m.Status == "Đang chiếu")
                .Where(m =>
                    string.IsNullOrEmpty(keyword) ||
                    (!string.IsNullOrEmpty(m.Title) && m.Title.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(m.Actor) && m.Actor.ToLower().Contains(keyword)))
                .ToList();

            _grid.DataSource = filtered;
        }

        private void ShowBanner(MovieBanner banner)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, banner.Image);
                if (File.Exists(path))
                {
                    var old = _bannerPicture.Image;
                    _bannerPicture.Image = Image.FromFile(path);
                    old?.Dispose();
                }
                else
                {
                    _bannerPicture.Image?.Dispose();
                    _bannerPicture.Image = null;
                }
            }
            catch
            {
                _bannerPicture.Image?.Dispose();
                _bannerPicture.Image = null;
            }

            _bannerTitle.Text = banner.Title;
            _bannerDesc.Text = banner.Desc;
        }

        private class MovieBanner
        {
            public string Image { get; set; }
            public string Title { get; set; }
            public string Desc { get; set; }
        }
    }
}

