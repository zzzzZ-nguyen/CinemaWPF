using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Cinema.UserControls
{
    public partial class FriendsonlineUC : UserControl
    {
        public FriendsonlineUC()
        {
            InitializeComponent();
        }

        public ImageSource ProfilePicture
        {
            get { return (ImageSource)GetValue(ProfilePictureProperty); }
            set { SetValue(ProfilePictureProperty, value); }
        }
        public static readonly DependencyProperty ProfilePictureProperty =
            DependencyProperty.Register("ProfilePicture", typeof(ImageSource), typeof(FriendsonlineUC));

        public string UserName
        {
            get { return (string)GetValue(UserNameProperty); }
            set { SetValue(UserNameProperty, value); }
        }
        public static readonly DependencyProperty UserNameProperty =
            DependencyProperty.Register("UserName", typeof(string), typeof(FriendsonlineUC));

        public string Status
        {
            get { return (string)GetValue(StatusProperty); }
            set { SetValue(StatusProperty, value); }
        }
        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register("Status", typeof(string), typeof(FriendsonlineUC));

        public string CurrentMovie
        {
            get { return (string)GetValue(CurrentMovieProperty); }
            set { SetValue(CurrentMovieProperty, value); }
        }
        public static readonly DependencyProperty CurrentMovieProperty =
            DependencyProperty.Register("CurrentMovie", typeof(string), typeof(FriendsonlineUC));
    }
}