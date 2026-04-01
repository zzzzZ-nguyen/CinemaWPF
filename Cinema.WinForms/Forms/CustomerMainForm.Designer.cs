using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Forms
{
    partial class CustomerMainForm
    {
        private IContainer components = null;

        private Panel _topBar;
        private Label _brand;
        private TextBox _txtSearch;
        private Button _btnSchedule;
        private Button _btnMyTickets;
        private Button _btnHome;

        private Panel _homeContent;
        private FlowLayoutPanel _moviesFlow;

        private Panel _pageHost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            _topBar = new Panel();
            _brand = new Label();
            _txtSearch = new TextBox();
            _btnHome = new Button();
            _btnSchedule = new Button();
            _btnMyTickets = new Button();
            _homeContent = new Panel();
            _moviesFlow = new FlowLayoutPanel();
            _pageHost = new Panel();

            SuspendLayout();

            // CustomerMainForm
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(1280, 780);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cinemaa - Customer";
            MinimumSize = new Size(1100, 650);

            // _topBar
            _topBar.Dock = DockStyle.Top;
            _topBar.Height = 56;
            _topBar.Padding = new Padding(16, 10, 16, 10);
            _topBar.BackColor = Color.FromArgb(24, 24, 24);
            Controls.Add(_topBar);

            // _brand
            _brand.AutoSize = true;
            _brand.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _brand.ForeColor = Color.White;
            _brand.Text = "Cinemaa";
            _brand.Location = new Point(16, 14);
            _topBar.Controls.Add(_brand);

            // _btnHome
            _btnHome.Text = "Home";
            _btnHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _btnHome.ForeColor = Color.White;
            _btnHome.BackColor = Color.FromArgb(38, 38, 38);
            _btnHome.FlatStyle = FlatStyle.Flat;
            _btnHome.FlatAppearance.BorderSize = 0;
            _btnHome.Size = new Size(88, 32);
            _btnHome.Location = new Point(160, 12);
            _btnHome.Cursor = Cursors.Hand;
            _topBar.Controls.Add(_btnHome);

            // _btnSchedule
            _btnSchedule.Text = "Schedule";
            _btnSchedule.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _btnSchedule.ForeColor = Color.White;
            _btnSchedule.BackColor = Color.FromArgb(38, 38, 38);
            _btnSchedule.FlatStyle = FlatStyle.Flat;
            _btnSchedule.FlatAppearance.BorderSize = 0;
            _btnSchedule.Size = new Size(98, 32);
            _btnSchedule.Location = new Point(256, 12);
            _btnSchedule.Cursor = Cursors.Hand;
            _topBar.Controls.Add(_btnSchedule);

            // _btnMyTickets
            _btnMyTickets.Text = "My tickets";
            _btnMyTickets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _btnMyTickets.ForeColor = Color.White;
            _btnMyTickets.BackColor = Color.FromArgb(38, 38, 38);
            _btnMyTickets.FlatStyle = FlatStyle.Flat;
            _btnMyTickets.FlatAppearance.BorderSize = 0;
            _btnMyTickets.Size = new Size(108, 32);
            _btnMyTickets.Location = new Point(360, 12);
            _btnMyTickets.Cursor = Cursors.Hand;
            _topBar.Controls.Add(_btnMyTickets);

            // _txtSearch
            _txtSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtSearch.ForeColor = Color.Gainsboro;
            _txtSearch.BackColor = Color.FromArgb(30, 30, 30);
            _txtSearch.BorderStyle = BorderStyle.FixedSingle;
            _txtSearch.Size = new Size(320, 28);
            _txtSearch.Location = new Point(488, 14);
            _txtSearch.Text = "Search movies...";
            _topBar.Controls.Add(_txtSearch);

            // _homeContent
            _homeContent.Dock = DockStyle.Fill;
            _homeContent.Padding = new Padding(16);
            _homeContent.BackColor = Color.FromArgb(18, 18, 18);
            Controls.Add(_homeContent);
            Controls.SetChildIndex(_homeContent, 1);

            // _moviesFlow
            _moviesFlow.Dock = DockStyle.Fill;
            _moviesFlow.AutoScroll = true;
            _moviesFlow.WrapContents = true;
            _moviesFlow.FlowDirection = FlowDirection.LeftToRight;
            _moviesFlow.Padding = new Padding(0);
            _moviesFlow.BackColor = Color.FromArgb(18, 18, 18);
            _homeContent.Controls.Add(_moviesFlow);

            // _pageHost
            _pageHost.Dock = DockStyle.Fill;
            _pageHost.Padding = new Padding(16);
            _pageHost.BackColor = Color.FromArgb(18, 18, 18);
            _pageHost.Visible = false;
            Controls.Add(_pageHost);
            Controls.SetChildIndex(_pageHost, 1);

            ResumeLayout(false);
        }
    }
}

