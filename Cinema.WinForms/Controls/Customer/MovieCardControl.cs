using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Cinemaa.Models;
using Cinemaa.Utils;

namespace Cinemaa.Controls.Customer
{
    public sealed class MovieCardControl : UserControl
    {
        private readonly Movie _movie;

        private readonly PictureBox _poster;
        private readonly Label _title;
        private readonly Label _meta;

        public event EventHandler<Movie> MovieSelected;

        public MovieCardControl(Movie movie)
        {
            _movie = movie;

            BackColor = Color.FromArgb(26, 26, 26);
            Size = new Size(220, 340);
            Margin = new Padding(10);
            Cursor = Cursors.Hand;

            _poster = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 260,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };

            _title = new Label
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(10, 8, 10, 0),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0),
                ForeColor = Color.White,
                Text = (movie?.Title ?? "(Unknown)").Trim()
            };

            _meta = new Label
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 10, 8),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0),
                ForeColor = Color.Gainsboro,
                Text = BuildMeta(movie)
            };

            Controls.Add(_meta);
            Controls.Add(_title);
            Controls.Add(_poster);

            Load += (_, __) => TryLoadPoster();

            foreach (Control c in Controls)
            {
                c.Cursor = Cursors.Hand;
                c.Click += (_, __) => MovieSelected?.Invoke(this, _movie);
            }

            Click += (_, __) => MovieSelected?.Invoke(this, _movie);
        }

        private static string BuildMeta(Movie m)
        {
            if (m == null) return "";
            string genre = (m.Genre ?? "").Trim();
            string dur = m.Duration > 0 ? (m.Duration + " min") : "";
            string rating = m.Rating > 0 ? ("★ " + m.Rating.ToString("0.0")) : "";

            string line1 = string.Join("  ·  ", new[] { genre, dur }.WhereNonEmpty());
            string line2 = string.Join("  ", new[] { rating, (m.Status ?? "").Trim() }.WhereNonEmpty());
            return (line1 + (line2.Length > 0 ? "\n" + line2 : "")).Trim();
        }

        private void TryLoadPoster()
        {
            try
            {
                string p = AssetPath.Resolve(_movie?.Poster);
                if (string.IsNullOrWhiteSpace(p) || !File.Exists(p)) return;
                _poster.Image = Image.FromFile(p);
            }
            catch
            {
            }
        }
    }

    internal static class EnumerableExtensions
    {
        public static string[] WhereNonEmpty(this string[] items)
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

