using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Cinemaa.Models;
using Cinemaa.Utils;

namespace Cinemaa.Controls.Customer
{
    public sealed class MovieDetailControl : UserControl
    {
        private readonly Movie _movie;

        private readonly Button _btnBack;
        private readonly Button _btnBook;
        private readonly Label _title;
        private readonly Label _meta;
        private readonly TextBox _desc;
        private readonly PictureBox _banner;

        public event EventHandler BackRequested;
        public event EventHandler<Movie> BookRequested;

        public MovieDetailControl(Movie movie)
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

            _btnBook = new Button
            {
                Text = "Book ticket",
                Width = 130,
                Height = 32,
                Left = 100,
                Top = 7,
                BackColor = Color.FromArgb(232, 58, 48),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnBook.FlatAppearance.BorderSize = 0;

            header.Controls.Add(_btnBook);
            header.Controls.Add(_btnBack);

            _banner = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 260,
                BackColor = Color.Black,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            _title = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = (movie?.Title ?? "(Unknown)").Trim(),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0),
                ForeColor = Color.White
            };

            _meta = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Text = BuildMeta(movie),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0),
                ForeColor = Color.Gainsboro
            };

            _desc = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(26, 26, 26),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0),
                ScrollBars = ScrollBars.Vertical,
                Text = (movie?.Description ?? "").Trim()
            };

            Controls.Add(_desc);
            Controls.Add(_meta);
            Controls.Add(_title);
            Controls.Add(_banner);
            Controls.Add(header);

            _btnBack.Click += (_, __) => BackRequested?.Invoke(this, EventArgs.Empty);
            _btnBook.Click += (_, __) => BookRequested?.Invoke(this, _movie);

            Load += (_, __) => TryLoadBanner();
        }

        private static string BuildMeta(Movie m)
        {
            if (m == null) return "";
            string genre = (m.Genre ?? "").Trim();
            string dur = m.Duration > 0 ? (m.Duration + " min") : "";
            string rating = m.Rating > 0 ? ("★ " + m.Rating.ToString("0.0")) : "";
            string status = (m.Status ?? "").Trim();
            string actor = (m.Actor ?? "").Trim();

            string line1 = string.Join("  ·  ", new[] { genre, dur, rating, status }.Filter());
            string line2 = string.IsNullOrWhiteSpace(actor) ? "" : ("Cast: " + actor);
            return (line1 + (line2.Length > 0 ? "\n" + line2 : "")).Trim();
        }

        private void TryLoadBanner()
        {
            try
            {
                string p = AssetPath.Resolve(_movie?.ImageUrl);
                if (string.IsNullOrWhiteSpace(p) || !File.Exists(p)) return;
                _banner.Image = Image.FromFile(p);
            }
            catch
            {
            }
        }
    }

    internal static class StringArrayExtensions
    {
        public static string[] Filter(this string[] items)
        {
            if (items == null) return Array.Empty<string>();
            var list = new System.Collections.Generic.List<string>();
            foreach (var s in items)
            {
                if (!string.IsNullOrWhiteSpace(s)) list.Add(s);
            }
            return list.ToArray();
        }
    }
}

