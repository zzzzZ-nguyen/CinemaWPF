using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Cinema.Models;

namespace Cinema.AdminViews
{
    public partial class ManageSchedulesUC : UserControl
    {
        public ManageSchedulesUC()
        {
            InitializeComponent();
            this.Loaded += ManageSchedulesUC_Loaded;
        }

        private void ManageSchedulesUC_Loaded(object sender, RoutedEventArgs e)
        {
            // Lấy danh sách phim từ SQL Database để Admin chọn khi tạo lịch
            if (cmbMovies != null)
            {
                cmbMovies.ItemsSource = null;
                // Gọi thẳng DatabaseHelper để kéo phim xuống
                cmbMovies.ItemsSource = Cinema.Models.DatabaseHelper.GetAllMovies();
            }
        }

    }
}