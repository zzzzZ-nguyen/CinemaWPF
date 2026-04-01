using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls.Customer
{
    public sealed class ScheduleControl : UserControl
    {
        private readonly Label _title;
        private readonly ListView _list;

        public ScheduleControl()
        {
            BackColor = Color.FromArgb(18, 18, 18);

            _title = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = "Schedule (close-enough)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0),
                ForeColor = Color.White
            };

            _list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(26, 26, 26),
                ForeColor = Color.White
            };

            _list.Columns.Add("Movie", 360);
            _list.Columns.Add("Date", 120);
            _list.Columns.Add("Times", 260);
            _list.Columns.Add("Theater", 140);

            Controls.Add(_list);
            Controls.Add(_title);

            Load += (_, __) => Render();
        }

        private void Render()
        {
            _list.Items.Clear();

            var movies = (UserData.AllMovies ?? Enumerable.Empty<Movie>()).ToList();
            if (movies.Count == 0)
            {
                _list.Items.Add(new ListViewItem(new[]
                {
                    "(No movies loaded)", "", "", ""
                }));
                return;
            }

            // No schedule table is ported yet, so we generate a simple display.
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            string times = "10:00 · 13:30 · 16:30 · 19:30 · 21:45";
            string theater = "Room 1";

            foreach (var m in movies)
            {
                _list.Items.Add(new ListViewItem(new[]
                {
                    m?.Title ?? "",
                    date,
                    times,
                    theater
                }));
            }
        }
    }
}

