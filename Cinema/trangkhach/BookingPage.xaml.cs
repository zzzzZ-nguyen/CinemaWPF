using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;
using Cinema.Models;

namespace Cinema.trangkhach // Đã đổi đồng bộ với thư mục và AssitWindow
{
    public partial class BookingPage : Page
    {
        private Movie _selectedMovie;
        private List<string> selectedSeatNames = new List<string>();

        int step = 1;
        long totalPrice = 0;
        long ticketPrice = 0;
        int maxSeatsAllowed = 0;
        int currentlySelectedSeats = 0;

        int adultQty = 0, childQty = 0;
        int myComboQty = 0, familyComboQty = 0;

        public BookingPage(Movie movie)
        {
            InitializeComponent();
            _selectedMovie = movie;

            var seats = new List<Seat>();
            for (int i = 1; i <= 50; i++)
            {
                seats.Add(new Seat
                {
                    SeatName = "G" + (i < 10 ? "0" + i : i.ToString()),
                    IsBooked = false
                });
            }
            SeatGrid.ItemsSource = seats;
        }

        private void UpdateTicket_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button btn)) return;
            string tag = btn.Tag.ToString();

            if (tag == "AdultPlus") adultQty++;
            else if (tag == "AdultMinus" && adultQty > 0) adultQty--;
            else if (tag == "ChildPlus") childQty++;
            else if (tag == "ChildMinus" && childQty > 0) childQty--;

            txtAdultCount.Text = adultQty.ToString();
            txtChildCount.Text = childQty.ToString();

            maxSeatsAllowed = adultQty + childQty;
            ticketPrice = (adultQty * 80000) + (childQty * 45000);
            CalculateFinalTotal();
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is CheckBox cb)) return;
            var seat = cb.DataContext as Seat;

            if (cb.IsChecked == true)
            {
                if (currentlySelectedSeats >= maxSeatsAllowed)
                {
                    cb.IsChecked = false;
                    MessageBox.Show($"Bạn chỉ được chọn tối đa {maxSeatsAllowed} ghế tương ứng với số vé đã mua!");
                }
                else
                {
                    currentlySelectedSeats++;
                    if (seat != null) selectedSeatNames.Add(seat.SeatName);
                }
            }
            else
            {
                currentlySelectedSeats--;
                if (seat != null) selectedSeatNames.Remove(seat.SeatName);
            }

            if (txtSeatInfo != null)
                txtSeatInfo.Text = $"Đã chọn: {currentlySelectedSeats} / {maxSeatsAllowed} ghế";
        }

        private void UpdateCombo_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button btn)) return;
            string tag = btn.Tag.ToString();

            if (tag == "MyPlus") myComboQty++;
            else if (tag == "MyMinus" && myComboQty > 0) myComboQty--;
            else if (tag == "FamilyPlus") familyComboQty++;
            else if (tag == "FamilyMinus" && familyComboQty > 0) familyComboQty--;

            txtMyComboQty.Text = myComboQty.ToString();
            txtFamilyComboQty.Text = familyComboQty.ToString();
            CalculateFinalTotal();
        }

        private void CalculateFinalTotal()
        {
            long comboTotal = (myComboQty * 85000) + (familyComboQty * 155000);
            totalPrice = ticketPrice + comboTotal;
            txtTotal.Text = totalPrice.ToString("N0") + " đ";
        }

        private void NextStep_Click(object sender, RoutedEventArgs e)
        {
            if (step == 1)
            {
                if (maxSeatsAllowed > 0)
                {
                    step = 2;
                    ChangeVisibility(Step2, "BƯỚC 2: CHỌN GHẾ", 40);
                    txtSeatInfo.Text = $"Vui lòng chọn {maxSeatsAllowed} ghế";
                }
                else MessageBox.Show("Vui lòng chọn ít nhất một loại vé!");
            }
            else if (step == 2)
            {
                if (currentlySelectedSeats == maxSeatsAllowed)
                {
                    step = 3;
                    ChangeVisibility(Step3, "BƯỚC 3: BẮP NƯỚC", 70);
                }
                else MessageBox.Show($"Bạn chưa chọn đủ {maxSeatsAllowed} ghế!");
            }
            else if (step == 3)
            {
                step = 5;
                ChangeVisibility(Step5, "HOÀN TẤT", 100);
                if (Footer != null) Footer.Visibility = Visibility.Collapsed;
            }
        }

        private void btnThanhToan_Click(object sender, RoutedEventArgs e)
        {
            string finalSeats = string.Join(", ", selectedSeatNames);

            Ticket newTicket = new Ticket
            {
                MovieTitle = _selectedMovie.Title,
                TheaterName = "CineWorld Bitexco - Quận 1",
                ShowTime = "19:30",
                Date = DateTime.Now.ToString("dd/MM/yyyy"),
                Seats = finalSeats,
                TotalPrice = txtTotal.Text,
                BookingID = "CW" + new Random().Next(100000, 999999).ToString()
            };

            Cinema.Models.DatabaseHelper.AddTicket(newTicket);
            MessageBox.Show("Thanh toán thành công! Vé đã được thêm vào mục 'Vé của tôi'.");

            // Nếu bạn có trang MyTicketsPage thì mở dòng dưới ra
            // if (this.NavigationService != null)
            // {
            //     this.NavigationService.Navigate(new MyTicketsPage());
            // }
        }

        private void ChangeVisibility(StackPanel activeStep, string title, double progress)
        {
            if (Step1 != null) Step1.Visibility = Visibility.Collapsed;
            if (Step2 != null) Step2.Visibility = Visibility.Collapsed;
            if (Step3 != null) Step3.Visibility = Visibility.Collapsed;
            if (Step5 != null) Step5.Visibility = Visibility.Collapsed;

            activeStep.Visibility = Visibility.Visible;
            txtStepName.Text = title;
            pgBooking.Value = progress;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (step == 2)
            {
                step = 1;
                ChangeVisibility(Step1, "BƯỚC 1: CHỌN LOẠI VÉ", 20);
            }
            else if (step == 3)
            {
                step = 2;
                ChangeVisibility(Step2, "BƯỚC 2: CHỌN GHẾ", 40);
            }
            else if (step == 5)
            {
                step = 3;
                if (Footer != null) Footer.Visibility = Visibility.Visible;
                ChangeVisibility(Step3, "BƯỚC 3: BẮP NƯỚC", 70);
            }
            else
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
                else
                {
                    ReturnToHome();
                }
            }
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            Ticket newTicket = new Ticket
            {
                MovieTitle = _selectedMovie.Title,
                TheaterName = "CineWorld Bitexco - Quận 1",
                ShowTime = "19:30",
                Date = DateTime.Now.ToString("dd/MM/yyyy"),
                Seats = string.Join(", ", selectedSeatNames),
                TotalPrice = txtTotal.Text,
                BookingID = "CW" + new Random().Next(100000, 999999).ToString()
            };

            Cinema.Models.DatabaseHelper.AddTicket(newTicket);
            MessageBox.Show("Vé của bạn đã được lưu vào mục 'Vé của tôi'!", "Thành công");

            ReturnToHome();
        }

        private void ReturnToHome()
        {
            // Đã đổi MainWindow thành AssitWindow để trỏ đúng vào giao diện Khách
            var win = Window.GetWindow(this) as AssitWindow;
            if (win != null)
            {
                win.MainFrame.Content = null;
                win.MainFrame.Visibility = Visibility.Collapsed;
                win.HomePageContent.Visibility = Visibility.Visible;
            }
        }
    }
}
