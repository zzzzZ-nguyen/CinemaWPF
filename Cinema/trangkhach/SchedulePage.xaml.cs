using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using Cinema.Models; // Quan trọng: Đã kết nối Models

namespace Cinema.trangkhach
{
    public partial class SchedulePage : Page
    {
        private Random _random = new Random();

        public SchedulePage()
        {
            InitializeComponent();
            InitTimeline();
            LoadSchedules();
        }

        private void InitTimeline()
        {
            DatePanel.Children.Clear();
            for (int i = 0; i < 7; i++)
            {
                DateTime day = DateTime.Now.AddDays(i);
                Button btn = new Button
                {
                    Width = 80,
                    Height = 95,
                    Margin = new Thickness(0, 0, 10, 0),
                    Background = new SolidColorBrush(i == 0 ? Color.FromRgb(212, 160, 93) : Color.FromRgb(21, 21, 22)),
                    BorderThickness = new Thickness(0),
                    Cursor = System.Windows.Input.Cursors.Hand
                };

                StackPanel sp = new StackPanel();
                sp.Children.Add(new TextBlock { Text = day.Day.ToString(), FontSize = 24, FontWeight = FontWeights.Bold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center });
                sp.Children.Add(new TextBlock { Text = (i == 0 ? "H.NAY" : day.ToString("ddd").ToUpper()), FontSize = 10, Foreground = Brushes.Gray, HorizontalAlignment = HorizontalAlignment.Center });

                btn.Content = sp;

                btn.Click += (s, e) => {
                    foreach (Button b in DatePanel.Children)
                        b.Background = new SolidColorBrush(Color.FromRgb(21, 21, 22));

                    ((Button)s).Background = new SolidColorBrush(Color.FromRgb(212, 160, 93));
                    LoadSchedules();
                };
                DatePanel.Children.Add(btn);
            }
        }

        private void LoadSchedules()
        {
            MainSchedulePanel.Children.Clear();

            var win = Window.GetWindow(this) as AssitWindow;
            if (win == null || win.DisplayMovies == null) return;

            string[] allTheaters = { "CineWorld Bitexco", "CineWorld Landmark 81", "CineWorld Vincom Đồng Khởi", "CineWorld Thảo Điền" };

            // Hiển thị lịch chiếu
            foreach (Movie movie in win.DisplayMovies)
            {
                Border movieCard = CreateMovieCard(movie);

                Grid layoutGrid = (Grid)movieCard.Child;
                StackPanel infoStack = (StackPanel)layoutGrid.Children[1];

                var randomTheaters = allTheaters.OrderBy(x => _random.Next()).Take(_random.Next(1, 4)).ToList();

                foreach (var theater in randomTheaters)
                {
                    List<string> randomTimes = GenerateRandomTimes();
                    AddTheaterRow(infoStack, theater, randomTimes.ToArray(), movie);
                }

                MainSchedulePanel.Children.Add(movieCard);
            }
        }

        private Border CreateMovieCard(Movie movie)
        {
            Border movieBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(17, 17, 18)),
                CornerRadius = new CornerRadius(15),
                Margin = new Thickness(0, 0, 0, 20),
                Padding = new Thickness(20)
            };

            Grid movieGrid = new Grid();
            movieGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            movieGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Poster
            Border posterBorder = new Border { CornerRadius = new CornerRadius(10), ClipToBounds = true, Height = 170, Cursor = System.Windows.Input.Cursors.Hand };

            // Đã fix lỗi Uri tại đây
            string imgPath = string.IsNullOrEmpty(movie.ImageUrl) ? "pack://application:,,,/Img/tai.jpg" : movie.ImageUrl;
            Image poster = new Image
            {
                Source = new BitmapImage(new Uri(imgPath, UriKind.RelativeOrAbsolute)),
                Stretch = Stretch.UniformToFill
            };

            posterBorder.Child = poster;
            posterBorder.MouseDown += (s, e) => NavigationService.Navigate(new MovieDetailPage(movie));

            Grid.SetColumn(posterBorder, 0);
            movieGrid.Children.Add(posterBorder);

            // Thông tin
            StackPanel infoStack = new StackPanel { Margin = new Thickness(20, 0, 0, 0) };
            infoStack.Children.Add(new TextBlock { Text = movie.Title, Foreground = Brushes.White, FontSize = 20, FontWeight = FontWeights.Bold });
            infoStack.Children.Add(new TextBlock { Text = movie.Genre + " | " + movie.InfoDisplay, Foreground = Brushes.Gray, FontSize = 12, Margin = new Thickness(0, 5, 0, 15) });

            Grid.SetColumn(infoStack, 1);
            movieGrid.Children.Add(infoStack);

            movieBorder.Child = movieGrid;
            return movieBorder;
        }

        private List<string> GenerateRandomTimes()
        {
            HashSet<string> times = new HashSet<string>();
            int numberOfSlots = _random.Next(2, 6);

            while (times.Count < numberOfSlots)
            {
                int hour = _random.Next(8, 23);
                int minute = _random.Next(0, 4) * 15;
                times.Add($"{hour:D2}:{minute:D2}");
            }

            var sortedTimes = times.ToList();
            sortedTimes.Sort();
            return sortedTimes;
        }

        private void AddTheaterRow(StackPanel parent, string theaterName, string[] times, Movie movie)
        {
            parent.Children.Add(new TextBlock
            {
                Text = theaterName,
                Foreground = new SolidColorBrush(Color.FromRgb(212, 160, 93)),
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 5, 0, 10)
            });

            WrapPanel wp = new WrapPanel();
            foreach (var t in times)
            {
                Button btn = new Button { Content = t, Style = (Style)this.Resources["TimeButtonStyle"] };
                btn.Click += (s, e) => NavigationService.Navigate(new BookingPage(movie));
                wp.Children.Add(btn);
            }
            parent.Children.Add(wp);
        }
    }
}