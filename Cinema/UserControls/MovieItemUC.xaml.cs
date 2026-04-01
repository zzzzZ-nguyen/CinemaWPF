using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cinema.UserControls
{
    public partial class MovieItemUC : UserControl
    {
        public MovieItemUC()
        {
            InitializeComponent();
            this.DataContext = this; // Rất quan trọng để XAML nhận được dữ liệu
        }

        // Tạo thuộc tính MovieTitle để XAML bên ngoài có thể gọi: MovieTitle="Naruto"
        public string MovieTitle
        {
            get { return (string)GetValue(MovieTitleProperty); }
            set { SetValue(MovieTitleProperty, value); }
        }
        public static readonly DependencyProperty MovieTitleProperty =
            DependencyProperty.Register("MovieTitle", typeof(string), typeof(MovieItemUC));

        // Tạo thuộc tính MoviePoster để XAML bên ngoài có thể gọi: MoviePoster="Img/naruto.jpg"
        public ImageSource MoviePoster
        {
            get { return (ImageSource)GetValue(MoviePosterProperty); }
            set { SetValue(MoviePosterProperty, value); }
        }
        public static readonly DependencyProperty MoviePosterProperty =
            DependencyProperty.Register("MoviePoster", typeof(ImageSource), typeof(MovieItemUC));
    }
}