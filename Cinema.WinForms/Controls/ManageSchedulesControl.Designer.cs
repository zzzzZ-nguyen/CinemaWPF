using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    partial class ManageSchedulesControl
    {
        private IContainer components = null;

        private Label _header;
        private Panel _panel;
        private Label _lbl;
        private ComboBox _cmbMovies;
        private Label _lblCount;
        private Button _btnReload;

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
            _panel = new Panel();
            _lbl = new Label();
            _cmbMovies = new ComboBox();
            _lblCount = new Label();
            _btnReload = new Button();

            SuspendLayout();

            BackColor = Color.FromArgb(26, 26, 26);

            // header
            _header.Dock = DockStyle.Top;
            _header.Height = 34;
            _header.Text = "Manage Schedules";
            _header.ForeColor = Color.White;
            _header.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Controls.Add(_header);

            // panel
            _panel.Dock = DockStyle.Top;
            _panel.Height = 120;
            _panel.Padding = new Padding(0, 10, 0, 0);
            Controls.Add(_panel);
            Controls.SetChildIndex(_panel, 0);

            // lbl
            _lbl.Dock = DockStyle.Top;
            _lbl.Height = 18;
            _lbl.Text = "Select movie (loaded from SQL)";
            _lbl.ForeColor = Color.Gainsboro;
            _lbl.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _panel.Controls.Add(_lbl);

            // cmbMovies
            _cmbMovies.Dock = DockStyle.Top;
            _cmbMovies.Height = 34;
            _cmbMovies.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMovies.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _cmbMovies.BackColor = Color.FromArgb(32, 32, 32);
            _cmbMovies.ForeColor = Color.White;
            _panel.Controls.Add(_cmbMovies);
            _panel.Controls.SetChildIndex(_cmbMovies, 0);

            // lblCount
            _lblCount.Dock = DockStyle.Top;
            _lblCount.Height = 22;
            _lblCount.ForeColor = Color.Gainsboro;
            _lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _panel.Controls.Add(_lblCount);
            _panel.Controls.SetChildIndex(_lblCount, 0);

            // btnReload
            _btnReload.Dock = DockStyle.Top;
            _btnReload.Height = 32;
            _btnReload.Text = "Reload";
            _btnReload.BackColor = Color.FromArgb(45, 45, 45);
            _btnReload.ForeColor = Color.White;
            _btnReload.FlatStyle = FlatStyle.Flat;
            _btnReload.FlatAppearance.BorderSize = 0;
            _btnReload.Click += BtnReload_Click;
            _panel.Controls.Add(_btnReload);
            _panel.Controls.SetChildIndex(_btnReload, 0);

            ResumeLayout(false);
        }
    }
}

