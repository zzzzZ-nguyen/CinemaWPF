using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls.Customer
{
    public sealed class MyTicketsControl : UserControl
    {
        private readonly Label _title;
        private readonly Button _btnRefresh;
        private readonly ListView _list;
        private readonly Button _btnDelete;

        public MyTicketsControl()
        {
            BackColor = Color.FromArgb(18, 18, 18);

            _title = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = "My tickets",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0),
                ForeColor = Color.White
            };

            var topRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46
            };

            _btnRefresh = new Button
            {
                Text = "Refresh",
                Width = 110,
                Height = 32,
                Left = 0,
                Top = 7,
                BackColor = Color.FromArgb(38, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnRefresh.FlatAppearance.BorderSize = 0;

            _btnDelete = new Button
            {
                Text = "Delete selected",
                Width = 140,
                Height = 32,
                Left = 120,
                Top = 7,
                BackColor = Color.FromArgb(232, 58, 48),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnDelete.FlatAppearance.BorderSize = 0;

            topRow.Controls.Add(_btnDelete);
            topRow.Controls.Add(_btnRefresh);

            _list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(26, 26, 26),
                ForeColor = Color.White
            };

            _list.Columns.Add("BookingID", 140);
            _list.Columns.Add("Movie", 260);
            _list.Columns.Add("Theater", 120);
            _list.Columns.Add("Date", 120);
            _list.Columns.Add("Time", 100);
            _list.Columns.Add("Seats", 180);
            _list.Columns.Add("Total", 90);

            Controls.Add(_list);
            Controls.Add(topRow);
            Controls.Add(_title);

            _btnRefresh.Click += (_, __) => RefreshTickets();
            _btnDelete.Click += (_, __) => DeleteSelected();

            Load += (_, __) => RefreshTickets();
        }

        private void RefreshTickets()
        {
            List<Ticket> tickets;
            try
            {
                tickets = DatabaseHelper.GetAllTickets() ?? new List<Ticket>();
            }
            catch
            {
                tickets = new List<Ticket>();
            }

            UserData.MyTickets = tickets;

            _list.Items.Clear();
            foreach (var t in tickets)
            {
                var item = new ListViewItem(new[]
                {
                    t?.BookingID ?? "",
                    t?.MovieTitle ?? "",
                    t?.TheaterName ?? "",
                    t?.Date ?? "",
                    t?.ShowTime ?? "",
                    t?.Seats ?? "",
                    t?.TotalPrice ?? ""
                });
                item.Tag = t;
                _list.Items.Add(item);
            }
        }

        private void DeleteSelected()
        {
            if (_list.SelectedItems.Count == 0) return;

            var item = _list.SelectedItems[0];
            var t = item.Tag as Ticket;
            string id = t?.BookingID ?? item.SubItems[0].Text;
            if (string.IsNullOrWhiteSpace(id)) return;

            var ok = MessageBox.Show("Xóa vé " + id + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            if (!ok) return;

            DatabaseHelper.DeleteTicket(id);
            RefreshTickets();
        }
    }
}

