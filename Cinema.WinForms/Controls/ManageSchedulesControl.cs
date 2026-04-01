using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls
{
    public partial class ManageSchedulesControl : UserControl
    {
        public ManageSchedulesControl()
        {
            InitializeComponent();
            Load += ManageSchedulesControl_Load;
        }

        private void ManageSchedulesControl_Load(object sender, EventArgs e) => LoadMovies();
        private void BtnReload_Click(object sender, EventArgs e) => LoadMovies();

        private void LoadMovies()
        {
            try
            {
                var movies = DatabaseHelper.GetAllMovies();
                _cmbMovies.DataSource = movies;
                _cmbMovies.DisplayMember = "Title";
                _cmbMovies.ValueMember = "Title";

                _lblCount.Text = $"Movies: {movies?.Count ?? 0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải phim: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

