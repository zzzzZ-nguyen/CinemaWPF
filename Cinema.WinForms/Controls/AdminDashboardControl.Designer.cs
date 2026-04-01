using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    partial class AdminDashboardControl
    {
        private IContainer components = null;

        private Label _header;
        private Panel _bannerPanel;
        private PictureBox _bannerPicture;
        private Panel _bannerTextPanel;
        private Label _bannerTitle;
        private Label _bannerDesc;

        private Panel _searchPanel;
        private TextBox _txtSearch;
        private Label _hint;

        private DataGridView _grid;
        private DataGridViewTextBoxColumn _colTitle;
        private DataGridViewTextBoxColumn _colGenre;
        private DataGridViewTextBoxColumn _colActor;
        private DataGridViewTextBoxColumn _colRating;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this._header = new System.Windows.Forms.Label();
            this._bannerPanel = new System.Windows.Forms.Panel();
            this._bannerPicture = new System.Windows.Forms.PictureBox();
            this._bannerTextPanel = new System.Windows.Forms.Panel();
            this._bannerDesc = new System.Windows.Forms.Label();
            this._bannerTitle = new System.Windows.Forms.Label();
            this._searchPanel = new System.Windows.Forms.Panel();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._hint = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            this._bannerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._bannerPicture)).BeginInit();
            this._bannerTextPanel.SuspendLayout();
            this._searchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // _header
            // 
            this._header.Dock = System.Windows.Forms.DockStyle.Top;
            this._header.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._header.ForeColor = System.Drawing.Color.White;
            this._header.Location = new System.Drawing.Point(0, 0);
            this._header.Name = "_header";
            this._header.Size = new System.Drawing.Size(150, 34);
            this._header.TabIndex = 0;
            this._header.Text = "Dashboard";
            // 
            // _bannerPanel
            // 
            this._bannerPanel.Controls.Add(this._bannerPicture);
            this._bannerPanel.Controls.Add(this._bannerTextPanel);
            this._bannerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._bannerPanel.Location = new System.Drawing.Point(0, 34);
            this._bannerPanel.Name = "_bannerPanel";
            this._bannerPanel.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this._bannerPanel.Size = new System.Drawing.Size(150, 260);
            this._bannerPanel.TabIndex = 1;
            // 
            // _bannerPicture
            // 
            this._bannerPicture.BackColor = System.Drawing.Color.Black;
            this._bannerPicture.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bannerPicture.Location = new System.Drawing.Point(0, 10);
            this._bannerPicture.Name = "_bannerPicture";
            this._bannerPicture.Size = new System.Drawing.Size(150, 170);
            this._bannerPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._bannerPicture.TabIndex = 0;
            this._bannerPicture.TabStop = false;
            // 
            // _bannerTextPanel
            // 
            this._bannerTextPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._bannerTextPanel.Controls.Add(this._bannerDesc);
            this._bannerTextPanel.Controls.Add(this._bannerTitle);
            this._bannerTextPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._bannerTextPanel.Location = new System.Drawing.Point(0, 180);
            this._bannerTextPanel.Name = "_bannerTextPanel";
            this._bannerTextPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this._bannerTextPanel.Size = new System.Drawing.Size(150, 70);
            this._bannerTextPanel.TabIndex = 1;
            // 
            // _bannerDesc
            // 
            this._bannerDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bannerDesc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bannerDesc.ForeColor = System.Drawing.Color.Gainsboro;
            this._bannerDesc.Location = new System.Drawing.Point(12, 36);
            this._bannerDesc.Name = "_bannerDesc";
            this._bannerDesc.Size = new System.Drawing.Size(126, 24);
            this._bannerDesc.TabIndex = 1;
            // 
            // _bannerTitle
            // 
            this._bannerTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._bannerTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bannerTitle.ForeColor = System.Drawing.Color.White;
            this._bannerTitle.Location = new System.Drawing.Point(12, 10);
            this._bannerTitle.Name = "_bannerTitle";
            this._bannerTitle.Size = new System.Drawing.Size(126, 26);
            this._bannerTitle.TabIndex = 0;
            // 
            // _searchPanel
            // 
            this._searchPanel.Controls.Add(this._txtSearch);
            this._searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._searchPanel.Location = new System.Drawing.Point(0, 294);
            this._searchPanel.Name = "_searchPanel";
            this._searchPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._searchPanel.Size = new System.Drawing.Size(150, 44);
            this._searchPanel.TabIndex = 2;
            // 
            // _txtSearch
            // 
            this._txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtSearch.ForeColor = System.Drawing.Color.White;
            this._txtSearch.Location = new System.Drawing.Point(0, 0);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.Size = new System.Drawing.Size(150, 30);
            this._txtSearch.TabIndex = 0;
            // 
            // _hint
            // 
            this._hint.Dock = System.Windows.Forms.DockStyle.Top;
            this._hint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._hint.ForeColor = System.Drawing.Color.Gainsboro;
            this._hint.Location = new System.Drawing.Point(0, 338);
            this._hint.Name = "_hint";
            this._hint.Size = new System.Drawing.Size(150, 18);
            this._hint.TabIndex = 3;
            this._hint.Text = "Search now showing (title/actor)…";
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.ColumnHeadersHeight = 29;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle2;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Location = new System.Drawing.Point(0, 356);
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersWidth = 51;
            this._grid.Size = new System.Drawing.Size(150, 0);
            this._grid.TabIndex = 4;
            // 
            // AdminDashboardControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.Controls.Add(this._grid);
            this.Controls.Add(this._hint);
            this.Controls.Add(this._searchPanel);
            this.Controls.Add(this._bannerPanel);
            this.Controls.Add(this._header);
            this.Name = "AdminDashboardControl";
            this._bannerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._bannerPicture)).EndInit();
            this._bannerTextPanel.ResumeLayout(false);
            this._searchPanel.ResumeLayout(false);
            this._searchPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);

        }
    }
}

