using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Cinema.Models;

namespace Cinema.trangkhach
{
    public partial class MyTicketsPage : Page
    {
        public MyTicketsPage()
        {
            InitializeComponent();
            this.Loaded += MyTicketsPage_Loaded;
        }

        private void MyTicketsPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Lấy vé từ SQL
            var ticketsFromDB = DatabaseHelper.GetAllTickets();

            this.DataContext = null;
            this.DataContext = new { Tickets = ticketsFromDB };

            if (ticketsFromDB.Count == 0)
                EmptyMessage.Visibility = Visibility.Visible;
            else
                EmptyMessage.Visibility = Visibility.Collapsed;
        }

        private void DeleteTicket_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null || btn.Tag == null) return;

            string id = btn.Tag.ToString();

            var result = MessageBox.Show($"Bạn có chắc chắn muốn hủy vé {id} không?",
                                       "Xác nhận hủy vé", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Gọi hàm xóa trong SQL
                DatabaseHelper.DeleteTicket(id);
                MessageBox.Show("Đã hủy vé thành công!");

                // Load lại giao diện sau khi xóa
                MyTicketsPage_Loaded(null, null);
            }
        }
    }
}