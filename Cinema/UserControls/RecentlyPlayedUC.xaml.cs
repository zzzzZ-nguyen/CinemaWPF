using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cinema.UserControls
{
    public partial class RecentlyPlayedUC : UserControl
    {
        public RecentlyPlayedUC()
        {
            InitializeComponent();
        }

        public ImageSource CoverImage
        {
            get { return (ImageSource)GetValue(CoverImageProperty); }
            set { SetValue(CoverImageProperty, value); }
        }
        public static readonly DependencyProperty CoverImageProperty =
            DependencyProperty.Register("CoverImage", typeof(ImageSource), typeof(RecentlyPlayedUC));

        public string MovieName
        {
            get { return (string)GetValue(MovieNameProperty); }
            set { SetValue(MovieNameProperty, value); }
        }
        public static readonly DependencyProperty MovieNameProperty =
            DependencyProperty.Register("MovieName", typeof(string), typeof(RecentlyPlayedUC));

        public string SeatInfo
        {
            get { return (string)GetValue(SeatInfoProperty); }
            set { SetValue(SeatInfoProperty, value); }
        }
        public static readonly DependencyProperty SeatInfoProperty =
            DependencyProperty.Register("SeatInfo", typeof(string), typeof(RecentlyPlayedUC));

        public string BookingStatus
        {
            get { return (string)GetValue(BookingStatusProperty); }
            set { SetValue(BookingStatusProperty, value); }
        }
        public static readonly DependencyProperty BookingStatusProperty =
            DependencyProperty.Register("BookingStatus", typeof(string), typeof(RecentlyPlayedUC));
    }
}