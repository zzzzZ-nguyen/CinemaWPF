using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    partial class ManageAccountsControl
    {
        private IContainer components = null;

        private Label _header;
        private SplitContainer _split;

        private DataGridView _grid;
        private DataGridViewTextBoxColumn _colUsername;
        private DataGridViewTextBoxColumn _colFullName;
        private DataGridViewTextBoxColumn _colRole;
        private DataGridViewTextBoxColumn _colStatus;

        private Panel _right;
        private FlowLayoutPanel _actions;
        private Button _btnRefresh;
        private Button _btnSave;
        private Button _btnDelete;

        private Panel _formPanel;
        private Panel _rowUsername;
        private Label _lblUsername;
        private TextBox _txtUsername;
        private Panel _rowFullName;
        private Label _lblFullName;
        private TextBox _txtFullName;
        private Panel _rowPassword;
        private Label _lblPassword;
        private TextBox _txtPassword;
        private Panel _rowRole;
        private Label _lblRole;
        private ComboBox _cmbRole;
        private Panel _rowStatus;
        private Label _lblStatus;
        private ComboBox _cmbStatus;
        private Panel _rowSuper;
        private Label _lblSuper;
        private TextBox _txtSuperAdminPass;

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
            _colUsername = new DataGridViewTextBoxColumn();
            _colFullName = new DataGridViewTextBoxColumn();
            _colRole = new DataGridViewTextBoxColumn();
            _colStatus = new DataGridViewTextBoxColumn();
            _right = new Panel();
            _actions = new FlowLayoutPanel();
            _btnRefresh = new Button();
            _btnSave = new Button();
            _btnDelete = new Button();
            _formPanel = new Panel();
            _rowUsername = new Panel();
            _lblUsername = new Label();
            _txtUsername = new TextBox();
            _rowFullName = new Panel();
            _lblFullName = new Label();
            _txtFullName = new TextBox();
            _rowPassword = new Panel();
            _lblPassword = new Label();
            _txtPassword = new TextBox();
            _rowRole = new Panel();
            _lblRole = new Label();
            _cmbRole = new ComboBox();
            _rowStatus = new Panel();
            _lblStatus = new Label();
            _cmbStatus = new ComboBox();
            _rowSuper = new Panel();
            _lblSuper = new Label();
            _txtSuperAdminPass = new TextBox();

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
            _header.Text = "Manage Accounts";
            _header.ForeColor = Color.White;
            _header.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Controls.Add(_header);

            // split
            _split.Dock = DockStyle.Fill;
            _split.SplitterDistance = 620;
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

            _colUsername.HeaderText = "Username";
            _colUsername.DataPropertyName = "Username";
            _colUsername.Width = 140;

            _colFullName.HeaderText = "FullName";
            _colFullName.DataPropertyName = "FullName";
            _colFullName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            _colRole.HeaderText = "Role";
            _colRole.DataPropertyName = "Role";
            _colRole.Width = 100;

            _colStatus.HeaderText = "Status";
            _colStatus.DataPropertyName = "Status";
            _colStatus.Width = 100;

            _grid.Columns.AddRange(new DataGridViewColumn[] { _colUsername, _colFullName, _colRole, _colStatus });
            _split.Panel1.Padding = new Padding(0, 10, 10, 0);
            _split.Panel1.Controls.Add(_grid);

            // right
            _right.Dock = DockStyle.Fill;
            _right.Padding = new Padding(10, 10, 0, 0);
            _split.Panel2.Controls.Add(_right);

            // actions
            _actions.Dock = DockStyle.Top;
            _actions.Height = 44;
            _actions.FlowDirection = FlowDirection.LeftToRight;
            _right.Controls.Add(_actions);

            SetupActionButton(_btnRefresh, "Refresh", BtnRefresh_Click);
            SetupActionButton(_btnSave, "Save / Grant", BtnSave_Click);
            SetupActionButton(_btnDelete, "Delete", BtnDelete_Click);
            _actions.Controls.Add(_btnRefresh);
            _actions.Controls.Add(_btnSave);
            _actions.Controls.Add(_btnDelete);

            // formPanel
            _formPanel.Dock = DockStyle.Top;
            _formPanel.Padding = new Padding(0, 10, 0, 0);
            _formPanel.AutoSize = true;
            _right.Controls.Add(_formPanel);
            _right.Controls.SetChildIndex(_formPanel, 0);

            SetupRow(_rowUsername, _lblUsername, "Username", _txtUsername, isPassword: false);
            SetupRow(_rowFullName, _lblFullName, "FullName", _txtFullName, isPassword: false);
            SetupRow(_rowPassword, _lblPassword, "Password", _txtPassword, isPassword: false);
            SetupRowCombo(_rowRole, _lblRole, "Role", _cmbRole, new object[] { "Admin", "Staff", "Customer" });
            SetupRowCombo(_rowStatus, _lblStatus, "Status", _cmbStatus, new object[] { "Active", "Locked" });
            SetupRow(_rowSuper, _lblSuper, "Super admin password (ahihi)", _txtSuperAdminPass, isPassword: true);

            _formPanel.Controls.Add(_rowSuper);
            _formPanel.Controls.Add(_rowStatus);
            _formPanel.Controls.Add(_rowRole);
            _formPanel.Controls.Add(_rowPassword);
            _formPanel.Controls.Add(_rowFullName);
            _formPanel.Controls.Add(_rowUsername);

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

        private void SetupTextBox(TextBox tb, bool isPassword)
        {
            tb.Dock = DockStyle.Top;
            tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb.ForeColor = Color.White;
            tb.BackColor = Color.FromArgb(32, 32, 32);
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.UseSystemPasswordChar = isPassword;
        }

        private void SetupRow(Panel row, Label lbl, string labelText, TextBox tb, bool isPassword)
        {
            row.Dock = DockStyle.Top;
            row.Height = 64;

            lbl.Dock = DockStyle.Top;
            lbl.Height = 18;
            lbl.Text = labelText;
            lbl.ForeColor = Color.Gainsboro;
            lbl.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);

            SetupTextBox(tb, isPassword);

            row.Controls.Add(tb);
            row.Controls.Add(lbl);
        }

        private void SetupRowCombo(Panel row, Label lbl, string labelText, ComboBox cmb, object[] items)
        {
            row.Dock = DockStyle.Top;
            row.Height = 64;

            lbl.Dock = DockStyle.Top;
            lbl.Height = 18;
            lbl.Text = labelText;
            lbl.ForeColor = Color.Gainsboro;
            lbl.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);

            cmb.Dock = DockStyle.Top;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmb.ForeColor = Color.White;
            cmb.BackColor = Color.FromArgb(32, 32, 32);
            cmb.Items.AddRange(items);
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;

            row.Controls.Add(cmb);
            row.Controls.Add(lbl);
        }
    }
}

