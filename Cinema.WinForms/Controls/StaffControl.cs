using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    public partial class StaffControl : UserControl
    {
        private readonly Dictionary<Button, StaffMember> _map = new Dictionary<Button, StaffMember>();

        public StaffControl()
        {
            InitializeComponent();

            AddMember(_flow, "Bùi Đức Nguyên", "Nguyen");
            AddMember(_flow, "Trịnh Trí Cường", "Cuong");
            AddMember(_flow, "Phương Tiến Duy", "Duy");
            AddMember(_flow, "Huỳnh Ngọc Minh Quan", "Quan");
            AddMember(_flow, "Võ Nguyễn Nam Khang", "Kha");
        }

        private void AddMember(FlowLayoutPanel flow, string fullName, string key)
        {
            var btn = new Button
            {
                Text = fullName,
                Width = 240,
                Height = 54,
                Margin = new Padding(0, 0, 10, 10),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            _map[btn] = new StaffMember { Key = key, FullName = fullName };
            btn.Click += (_, __) => SelectMember(btn);

            flow.Controls.Add(btn);
        }

        private void SelectMember(Button selected)
        {
            foreach (var kv in _map)
            {
                kv.Key.BackColor = kv.Key == selected ? Color.FromArgb(232, 58, 48) : Color.FromArgb(45, 45, 45);
            }

            var member = _map[selected];
            _detail.Text = $"Tên: {member.FullName}\r\nMã: {member.Key}\r\n\r\n(WinForms port: simplified from WPF animated staff page.)";
        }

        private class StaffMember
        {
            public string Key { get; set; }
            public string FullName { get; set; }
        }
    }
}

