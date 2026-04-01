using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    partial class ManageTicketsControl
    {
        private IContainer components = null;

        private Label _header;
        private Panel _top;
        private Button _btnReload;
        private Label _lblCount;
        private DataGridView _grid;

        private DataGridViewTextBoxColumn _colBookingId;
        private DataGridViewTextBoxColumn _colMovie;
        private DataGridViewTextBoxColumn _colTheater;
        private DataGridViewTextBoxColumn _colShowTime;
        private DataGridViewTextBoxColumn _colDate;
        private DataGridViewTextBoxColumn _colSeats;
        private DataGridViewTextBoxColumn _colTotal;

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
            _header = new Label();
            _top = new Panel();
            _btnReload = new Button();
            _lblCount = new Label();
            _grid = new DataGridView();
            _colBookingId = new DataGridViewTextBoxColumn();
            _colMovie = new DataGridViewTextBoxColumn();
            _colTheater = new DataGridViewTextBoxColumn();
            _colShowTime = new DataGridViewTextBoxColumn();
            _colDate = new DataGridViewTextBoxColumn();
            _colSeats = new DataGridViewTextBoxColumn();
            _colTotal = new DataGridViewTextBoxColumn();

            ((ISupportInitialize)_grid).BeginInit();
            SuspendLayout();

            BackColor = Color.FromArgb(26, 26, 26);

            // header
            _header.Dock = DockStyle.Top;
            _header.Height = 34;
            _header.Text = "Manage Tickets";
            _header.ForeColor = Color.White;
            _header.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Controls.Add(_header);

            // top
            _top.Dock = DockStyle.Top;
            _top.Height = 44;
            _top.Padding = new Padding(0, 10, 0, 0);
            Controls.Add(_top);
            Controls.SetChildIndex(_top, 0);

            // btnReload
            _btnReload.Text = "Reload (SQL)";
            _btnReload.Dock = DockStyle.Left;
            _btnReload.Width = 120;
            _btnReload.Height = 32;
            _btnReload.BackColor = Color.FromArgb(45, 45, 45);
            _btnReload.ForeColor = Color.White;
            _btnReload.FlatStyle = FlatStyle.Flat;
            _btnReload.FlatAppearance.BorderSize = 0;
            _btnReload.Click += BtnReload_Click;
            _top.Controls.Add(_btnReload);

            // lblCount
            _lblCount.Dock = DockStyle.Fill;
            _lblCount.TextAlign = ContentAlignment.MiddleLeft;
            _lblCount.ForeColor = Color.Gainsboro;
            _lblCount.Padding = new Padding(10, 6, 0, 0);
            _top.Controls.Add(_lblCount);
            _top.Controls.SetChildIndex(_lblCount, 0);

            // grid
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.BackgroundColor = BackColor;
            _grid.BorderStyle = BorderStyle.None;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(32, 32, 32);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.DefaultCellStyle.BackColor = BackColor;
            _grid.DefaultCellStyle.ForeColor = Color.Gainsboro;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 45, 45);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;

            _colBookingId.HeaderText = "BookingID";
            _colBookingId.DataPropertyName = "BookingID";
            _colBookingId.Width = 120;

            _colMovie.HeaderText = "Movie";
            _colMovie.DataPropertyName = "MovieTitle";
            _colMovie.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            _colTheater.HeaderText = "Theater";
            _colTheater.DataPropertyName = "TheaterName";
            _colTheater.Width = 140;

            _colShowTime.HeaderText = "ShowTime";
            _colShowTime.DataPropertyName = "ShowTime";
            _colShowTime.Width = 120;

            _colDate.HeaderText = "Date";
            _colDate.DataPropertyName = "Date";
            _colDate.Width = 110;

            _colSeats.HeaderText = "Seats";
            _colSeats.DataPropertyName = "Seats";
            _colSeats.Width = 150;

            _colTotal.HeaderText = "Total";
            _colTotal.DataPropertyName = "TotalPrice";
            _colTotal.Width = 80;

            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                _colBookingId, _colMovie, _colTheater, _colShowTime, _colDate, _colSeats, _colTotal
            });
            Controls.Add(_grid);
            Controls.SetChildIndex(_grid, 0);

            ((ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
        }
    }
}

