using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls.Customer
{
    public sealed class BookingControl : UserControl
    {
        private readonly Movie _movie;

        private readonly Button _btnBack;
        private readonly Label _title;

        private readonly ComboBox _cbTheater;
        private readonly ComboBox _cbTime;
        private readonly DateTimePicker _dtDate;
        private readonly CheckedListBox _seats;
        private readonly Label _total;
        private readonly Button _btnConfirm;

        public event EventHandler BackRequested;
        public event EventHandler BookingCompleted;

        public BookingControl(Movie movie)
        {
            _movie = movie;
            BackColor = Color.FromArgb(18, 18, 18);

            var header = new Panel { Dock = DockStyle.Top, Height = 46 };
            _btnBack = new Button
            {
                Text = "← Back",
                Width = 90,
                Height = 32,
                Left = 0,
                Top = 7,
                BackColor = Color.FromArgb(38, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnBack.FlatAppearance.BorderSize = 0;
            header.Controls.Add(_btnBack);

            _title = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = "Booking - " + (movie?.Title ?? "(Unknown)"),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0),
                ForeColor = Color.White
            };

            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 240,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(0, 10, 0, 10)
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++) form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            _cbTheater = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(26, 26, 26),
                ForeColor = Color.White
            };
            _cbTheater.Items.AddRange(new object[] { "Room 1", "Room 2", "Room 3" });
            _cbTheater.SelectedIndex = 0;

            _cbTime = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(26, 26, 26),
                ForeColor = Color.White
            };
            _cbTime.Items.AddRange(new object[] { "10:00", "13:30", "16:30", "19:30", "21:45" });
            _cbTime.SelectedIndex = 0;

            _dtDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short
            };

            _seats = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                Height = 220,
                BackColor = Color.FromArgb(26, 26, 26),
                ForeColor = Color.White
            };

            foreach (var s in GenerateSeats())
                _seats.Items.Add(s, false);

            _total = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                ForeColor = Color.Gainsboro,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Text = "Total: 0"
            };

            _btnConfirm = new Button
            {
                Text = "Confirm booking",
                Height = 38,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(232, 58, 48),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnConfirm.FlatAppearance.BorderSize = 0;

            form.Controls.Add(MkLabel("Theater"), 0, 0);
            form.Controls.Add(_cbTheater, 1, 0);
            form.Controls.Add(MkLabel("Time"), 0, 1);
            form.Controls.Add(_cbTime, 1, 1);
            form.Controls.Add(MkLabel("Date"), 0, 2);
            form.Controls.Add(_dtDate, 1, 2);
            form.Controls.Add(MkLabel("Seat price"), 0, 3);
            form.Controls.Add(MkLabel("65000 / seat"), 1, 3);
            form.Controls.Add(MkLabel("Select seats"), 0, 4);
            form.Controls.Add(MkLabel("Use the list below"), 1, 4);

            Controls.Add(_btnConfirm);
            Controls.Add(_total);
            Controls.Add(_seats);
            Controls.Add(form);
            Controls.Add(_title);
            Controls.Add(header);

            _btnBack.Click += (_, __) => BackRequested?.Invoke(this, EventArgs.Empty);
            _seats.ItemCheck += (_, __) => BeginInvoke(new Action(UpdateTotal));
            _btnConfirm.Click += (_, __) => Confirm();

            Load += (_, __) => UpdateTotal();
        }

        private static Label MkLabel(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                ForeColor = Color.Gainsboro,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0)
            };
        }

        private static IEnumerable<string> GenerateSeats()
        {
            for (char row = 'A'; row <= 'E'; row++)
                for (int col = 1; col <= 8; col++)
                    yield return row + col.ToString();
        }

        private void UpdateTotal()
        {
            int count = _seats.CheckedItems.Count;
            int pricePer = 65000;
            _total.Text = "Total: " + (count * pricePer).ToString();
        }

        private void Confirm()
        {
            var selected = _seats.CheckedItems.Cast<object>().Select(x => x.ToString()).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
            if (selected.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var t = new Ticket
            {
                BookingID = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant(),
                MovieTitle = _movie?.Title ?? "",
                TheaterName = _cbTheater.SelectedItem?.ToString() ?? "",
                ShowTime = _cbTime.SelectedItem?.ToString() ?? "",
                Date = _dtDate.Value.ToString("yyyy-MM-dd"),
                Seats = string.Join(", ", selected),
                TotalPrice = _total.Text.Replace("Total:", "").Trim()
            };

            DatabaseHelper.AddTicket(t);
            MessageBox.Show("Đặt vé thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            BookingCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}

