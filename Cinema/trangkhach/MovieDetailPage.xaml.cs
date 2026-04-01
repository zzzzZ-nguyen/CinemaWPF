using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using Cinema.Models;

namespace Cinema.trangkhach
{
    public partial class MovieDetailPage : Page
    {
        private Movie _movie;
        public MovieDetailPage(Movie movie)
        {
            InitializeComponent();
            _movie = movie;
            this.DataContext = _movie;
        }

        private void Back_Click(object sender, MouseButtonEventArgs e)
        {
            var win = Window.GetWindow(this) as AssitWindow;
            if (win != null)
            {
                win.MainFrame.Content = null;
            }
        }

        private void StartBooking_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BookingPage(_movie));
        }

        private void StartBooking_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new BookingPage(_movie));
        }

        private void DeleteTicket_Click(object sender, RoutedEventArgs e)
        {
            // 1. Xác định nút bấm và ID của vé cần xóa
            var btn = sender as Button;
            if (btn == null) return;
            string bookingIdToDelete = btn.Tag.ToString();

            // 2. Hỏi xác nhận trước khi xóa (tránh bấm nhầm)
            MessageBoxResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa vé có mã {bookingIdToDelete} không?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // 3. Tìm vé trong danh sách UserData.MyTickets dựa trên BookingID
                var ticketToRemove = UserData.MyTickets.FirstOrDefault(t => t.BookingID == bookingIdToDelete);

                if (ticketToRemove != null)
                {
                    // 4. Xóa vé khỏi danh sách
                    UserData.MyTickets.Remove(ticketToRemove);

                    // 5. Làm mới lại DataContext để giao diện cập nhật
                    this.DataContext = null;
                    this.DataContext = new { Tickets = UserData.MyTickets };

                    MessageBox.Show("Đã xóa vé thành công!");
                }
            }
        }
    }
}
