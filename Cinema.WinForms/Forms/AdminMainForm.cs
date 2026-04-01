using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Controls;

namespace Cinemaa.Forms
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
            LoadAssetsIntoPanel();
            Navigate(new AdminDashboardControl());
        }

        private void LoadAssetsIntoPanel()
        {
            try
            {
                var assetsDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
                if (!System.IO.Directory.Exists(assetsDir)) return;

                var imageFiles = System.IO.Directory.GetFiles(assetsDir)
                    .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                _assetsFlow.Controls.Clear();
                foreach (var img in imageFiles)
                {
                    var pb = new PictureBox();
                    pb.SizeMode = PictureBoxSizeMode.Zoom;
                    pb.Size = new Size(100, 100);
                    try
                    {
                        pb.Image = Image.FromFile(img);
                    }
                    catch { continue; }
                    _assetsFlow.Controls.Add(pb);
                }
            }
            catch
            {
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Xác nhận đăng xuất khỏi hệ thống Admin?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            Hide();
            var login = new LoginForm();
            login.FormClosed += (_, ____) => Close();
            login.Show();
        }

        private void BtnDashboard_Click(object sender, EventArgs e) => Navigate(new AdminDashboardControl());
        private void BtnMovies_Click(object sender, EventArgs e) => Navigate(new ManageMoviesControl());
        private void BtnSchedules_Click(object sender, EventArgs e) => Navigate(new ManageSchedulesControl());
        private void BtnTickets_Click(object sender, EventArgs e) => Navigate(new ManageTicketsControl());
        private void BtnAccounts_Click(object sender, EventArgs e) => Navigate(new ManageAccountsControl());
        private void BtnStaff_Click(object sender, EventArgs e) => Navigate(new StaffControl());

        private void Navigate(UserControl next)
        {
            _contentHost.SuspendLayout();
            _contentHost.Controls.Clear();
            next.Dock = DockStyle.Fill;
            _contentHost.Controls.Add(next);
            _contentHost.ResumeLayout();
        }
    }
}

