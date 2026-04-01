using Cinema.SmoothScroll;
using Cinema.UserControls;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.AdminViews
{
    public partial class StaffUC : UserControl
    {
        double m_ScrollStepRatio = 0.0;
        double m_ScrollPositionRatio = 0.0;
        public string actionPage = "";

        public StaffUC()
        {
            InitializeComponent();
            Nguyen.AnimScrollImage();
            Cuong.AnimScrollImage();
            Duy.AnimScrollImage();
            Quan.AnimScrollImageBack();
            Kha.AnimScrollImageBack();
        }

        private void backScrollbtn_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            m_ScrollStepRatio = scrollViewer.ViewportWidth / (scrollViewer.ExtentWidth - scrollViewer.ViewportWidth);
            m_ScrollPositionRatio = scrollViewer.ContentHorizontalOffset / scrollViewer.ScrollableWidth;
            scrollViewer.SmoothScroll(m_ScrollStepRatio, m_ScrollPositionRatio, ScrollDirection.Left);

            Nguyen.AnimScrollImage();
            Cuong.AnimScrollImage();
            Duy.AnimScrollImage();
            Quan.AnimScrollImageBack();
            Kha.AnimScrollImageBack();
        }

        private void nextScrollbtn_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            m_ScrollStepRatio = scrollViewer.ViewportWidth / (scrollViewer.ExtentWidth - scrollViewer.ViewportWidth);
            m_ScrollPositionRatio = scrollViewer.ContentHorizontalOffset / scrollViewer.ScrollableWidth;
            scrollViewer.SmoothScroll(m_ScrollStepRatio, m_ScrollPositionRatio, ScrollDirection.Right);

            Nguyen.AnimScrollImageBack();
            Cuong.AnimScrollImageBack();
            Duy.AnimScrollImageBack();
            Quan.AnimScrollImage();
            Kha.AnimScrollImage();
        }

        private void backtoStart_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Task.Delay(10).ContinueWith(_ =>
            {
                Dispatcher.Invoke((Action)(() =>
                {
                    scrollViewer.Margin = new Thickness(0, 0, 0, 50);

                    Nguyen.Width = 220; Nguyen.Height = 340;
                    Cuong.Width = 220; Cuong.Height = 340;
                    Duy.Width = 220; Duy.Height = 340;
                    Quan.Width = 220; Quan.Height = 340;
                    Kha.Width = 220; Kha.Height = 340;

                    if (actionPage == "Nguyen") { Nguyen.DefaultAction(); ResetOthers(Nguyen); }
                    if (actionPage == "Cuong") { Cuong.DefaultAction(); ResetOthers(Cuong); }
                    if (actionPage == "Duy") { Duy.DefaultAction(); ResetOthers(Duy); }
                    if (actionPage == "Quan") { Quan.DefaultAction(); ResetOthers(Quan); }
                    if (actionPage == "Kha") { Kha.DefaultAction(); ResetOthers(Kha); }

                    actionPage = "";
                    backtoStart.Visibility = Visibility.Hidden;
                }));
            });
        }

        // Đã đổi tham số từ BirdsUC sang CinemaUC
        private void ResetOthers(CinemaUC activeMember)
        {
            if (activeMember != Nguyen) Nguyen.DefaultGrid();
            if (activeMember != Cuong) Cuong.DefaultGrid();
            if (activeMember != Duy) Duy.DefaultGrid();
            if (activeMember != Quan) Quan.DefaultGrid();
            if (activeMember != Kha) Kha.DefaultGrid();
        }

        private void FadeOthers(CinemaUC activeMember)
        {
            if (activeMember != Nguyen) Nguyen.AnimOpacityImage();
            if (activeMember != Cuong) Cuong.AnimOpacityImage();
            if (activeMember != Duy) Duy.AnimOpacityImage();
            if (activeMember != Quan) Quan.AnimOpacityImage();
            if (activeMember != Kha) Kha.AnimOpacityImage();
        }

        private void HideOthers(CinemaUC activeMember)
        {
            if (activeMember != Nguyen) Nguyen.Width = 0;
            if (activeMember != Cuong) Cuong.Width = 0;
            if (activeMember != Duy) Duy.Width = 0;
            if (activeMember != Quan) Quan.Width = 0;
            if (activeMember != Kha) Kha.Width = 0;
        }

        private void Nguyen_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            actionPage = "Nguyen";
            FadeOthers(Nguyen);
            Task.Delay(1000).ContinueWith(_ => {
                Dispatcher.Invoke((Action)(() => {
                    HideOthers(Nguyen);
                    Nguyen.Width = 800; Nguyen.Height = 390;
                    scrollViewer.Margin = new Thickness(0);
                    Nguyen.AnimChangeSizeBorder("Bùi Đức Nguyên        ");
                    backtoStart.Visibility = Visibility.Visible;
                }));
            });
        }

        private void Cuong_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            actionPage = "Cuong";
            FadeOthers(Cuong);
            Task.Delay(1000).ContinueWith(_ => {
                Dispatcher.Invoke((Action)(() => {
                    HideOthers(Cuong);
                    Cuong.Width = 800; Cuong.Height = 390;
                    scrollViewer.Margin = new Thickness(0);
                    Cuong.AnimChangeSizeBorder("Trịnh Trí Cường - Chuyên gia phát triển...");
                    backtoStart.Visibility = Visibility.Visible;
                }));
            });
        }

        private void Duy_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            actionPage = "Duy";
            FadeOthers(Duy);
            Task.Delay(1000).ContinueWith(_ => {
                Dispatcher.Invoke((Action)(() => {
                    HideOthers(Duy);
                    Duy.Width = 800; Duy.Height = 390;
                    scrollViewer.Margin = new Thickness(0);
                    Duy.AnimChangeSizeBorder("Phương Tiến Duy");
                    backtoStart.Visibility = Visibility.Visible;
                }));
            });
        }

        private void Quan_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            actionPage = "Quan";
            FadeOthers(Quan);
            Task.Delay(1000).ContinueWith(_ => {
                Dispatcher.Invoke((Action)(() => {
                    HideOthers(Quan);
                    Quan.Width = 800; Quan.Height = 390;
                    scrollViewer.Margin = new Thickness(0);
                    Quan.AnimChangeSizeBorder("Huỳnh Ngọc Minh Quan");
                    backtoStart.Visibility = Visibility.Visible;
                }));
            });
        }

        private void Kha_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            actionPage = "Khang";
            FadeOthers(Kha);
            Task.Delay(1000).ContinueWith(_ => {
                Dispatcher.Invoke((Action)(() => {
                    HideOthers(Kha);
                    Kha.Width = 800; Kha.Height = 390;
                    scrollViewer.Margin = new Thickness(0);
                    Kha.AnimChangeSizeBorder("Võ Nguyễn Nam Khang");
                    backtoStart.Visibility = Visibility.Visible;
                }));
            });
        }
    }
}