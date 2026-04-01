using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    partial class ManageMoviesControl
    {
        private IContainer components = null;

        private Label _header;
        private SplitContainer _split;
        private DataGridView _grid;
        private DataGridViewTextBoxColumn _colTitle;
        private DataGridViewTextBoxColumn _colGenre;
        private DataGridViewTextBoxColumn _colStatus;

        private Panel _right;
        private FlowLayoutPanel _actions;
        private Button _btnClear;
        private Button _btnSave;
        private Button _btnDelete;
        private Button _btnReload;

        private Panel _formPanel;
        private Panel _rowTitle;
        private Label _lblTitle;
        private TextBox _txtTitle;
        private Panel _rowGenre;
        private Label _lblGenre;
        private TextBox _txtGenre;
        private Panel _rowActor;
        private Label _lblActor;
        private TextBox _txtActor;
        private Panel _rowPoster;
        private Label _lblPoster;
        private TextBox _txtPoster;
        private Panel _rowStatus;
        private Label _lblStatus;
        private ComboBox _cmbStatus;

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
            _split = new SplitContainer();
            _grid = new DataGridView();
            _colTitle = new DataGridViewTextBoxColumn();
            _colGenre = new DataGridViewTextBoxColumn();
            _colStatus = new DataGridViewTextBoxColumn();
            _right = new Panel();
            _actions = new FlowLayoutPanel();
            _btnClear = new Button();
            _btnSave = new Button();
            _btnDelete = new Button();
            _btnReload = new Button();
            _formPanel = new Panel();
            _rowTitle = new Panel();
            _lblTitle = new Label();
            _txtTitle = new TextBox();
            _rowGenre = new Panel();
            _lblGenre = new Label();
            _txtGenre = new TextBox();
            _rowActor = new Panel();
            _lblActor = new Label();
            _txtActor = new TextBox();
            _rowPoster = new Panel();
            _lblPoster = new Label();
            _txtPoster = new TextBox();
            _rowStatus = new Panel();
            _lblStatus = new Label();
            _cmbStatus = new ComboBox();

            ((ISupportInitialize)_split).BeginInit();
            _split.Panel1.SuspendLayout();
            _split.Panel2.SuspendLayout();
            _split.SuspendLayout();
            ((ISupportInitialize)_grid).BeginInit();
            SuspendLayout();

            BackColor = Color.FromArgb(26, 26, 26);

            // header
            _header.Dock = DockStyle.Top;
            _header.Height = 34;
            _header.Text = "Manage Movies";
            _header.ForeColor = Color.White;
            _header.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Controls.Add(_header);

            // split
            _split.Dock = DockStyle.Fill;
            _split.SplitterDistance = 560;
            _split.BackColor = BackColor;
            Controls.Add(_split);
            Controls.SetChildIndex(_split, 0);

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
            _grid.SelectionChanged += Grid_SelectionChanged;

            _colTitle.HeaderText = "Title";
            _colTitle.DataPropertyName = "Title";
            _colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            _colGenre.HeaderText = "Genre";
            _colGenre.DataPropertyName = "Genre";
            _colGenre.Width = 150;

            _colStatus.HeaderText = "Status";
            _colStatus.DataPropertyName = "Status";
            _colStatus.Width = 110;

            _grid.Columns.AddRange(new DataGridViewColumn[] { _colTitle, _colGenre, _colStatus });
            _split.Panel1.Padding = new Padding(0, 10, 10, 0);
            _split.Panel1.Controls.Add(_grid);

            // right panel
            _right.Dock = DockStyle.Fill;
            _right.BackColor = BackColor;
            _split.Panel2.Padding = new Padding(10, 10, 0, 0);
            _split.Panel2.Controls.Add(_right);

            // actions
            _actions.Dock = DockStyle.Top;
            _actions.Height = 44;
            _actions.FlowDirection = FlowDirection.LeftToRight;
            _actions.Padding = new Padding(10, 12, 0, 0);
            _right.Controls.Add(_actions);

            SetupActionButton(_btnClear, "Clear", BtnClear_Click);
            SetupActionButton(_btnSave, "Save", BtnSave_Click);
            SetupActionButton(_btnDelete, "Delete", BtnDelete_Click);
            SetupActionButton(_btnReload, "Reload (SQL)", BtnReload_Click);

            _actions.Controls.Add(_btnClear);
            _actions.Controls.Add(_btnSave);
            _actions.Controls.Add(_btnDelete);
            _actions.Controls.Add(_btnReload);

            // form panel
            _formPanel.Dock = DockStyle.Top;
            _formPanel.Padding = new Padding(10, 10, 0, 0);
            _formPanel.AutoSize = true;
            _right.Controls.Add(_formPanel);
            _right.Controls.SetChildIndex(_formPanel, 0);

            SetupRow(_rowTitle, _lblTitle, "Title", _txtTitle);
            SetupRow(_rowGenre, _lblGenre, "Genre", _txtGenre);
            SetupRow(_rowActor, _lblActor, "Actor", _txtActor);
            SetupRow(_rowPoster, _lblPoster, "Poster path", _txtPoster);
            SetupRowCombo(_rowStatus, _lblStatus, "Status", _cmbStatus);
            _cmbStatus.Items.AddRange(new object[] { "Đang chiếu", "Sắp chiếu" });
            _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            if (_cmbStatus.Items.Count > 0) _cmbStatus.SelectedIndex = 0;

            _formPanel.Controls.Add(_rowStatus);
            _formPanel.Controls.Add(_rowPoster);
            _formPanel.Controls.Add(_rowActor);
            _formPanel.Controls.Add(_rowGenre);
            _formPanel.Controls.Add(_rowTitle);

            _split.Panel1.ResumeLayout(false);
            _split.Panel2.ResumeLayout(false);
            ((ISupportInitialize)_split).EndInit();
            _split.ResumeLayout(false);
            ((ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
        }

        private void SetupActionButton(Button btn, string text, System.EventHandler handler)
        {
            btn.Text = text;
            btn.Height = 32;
            btn.AutoSize = true;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn.BackColor = Color.FromArgb(45, 45, 45);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += handler;
        }

        private void SetupTextBox(TextBox tb)
        {
            tb.Dock = DockStyle.Top;
            tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb.ForeColor = Color.White;
            tb.BackColor = Color.FromArgb(32, 32, 32);
            tb.BorderStyle = BorderStyle.FixedSingle;
        }

        private void SetupRow(Panel row, Label lbl, string labelText, TextBox tb)
        {
            row.Dock = DockStyle.Top;
            row.Height = 64;

            lbl.Dock = DockStyle.Top;
            lbl.Height = 18;
            lbl.Text = labelText;
            lbl.ForeColor = Color.Gainsboro;
            lbl.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);

            SetupTextBox(tb);

            row.Controls.Add(tb);
            row.Controls.Add(lbl);
        }

        private void SetupRowCombo(Panel row, Label lbl, string labelText, ComboBox cmb)
        {
            row.Dock = DockStyle.Top;
            row.Height = 64;

            lbl.Dock = DockStyle.Top;
            lbl.Height = 18;
            lbl.Text = labelText;
            lbl.ForeColor = Color.Gainsboro;
            lbl.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);

            cmb.Dock = DockStyle.Top;
            cmb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmb.ForeColor = Color.White;
            cmb.BackColor = Color.FromArgb(32, 32, 32);

            row.Controls.Add(cmb);
            row.Controls.Add(lbl);
        }
    }
}

