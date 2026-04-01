using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Forms
{
    partial class AdminMainForm
    {
        private IContainer components = null;

        private Panel _menu;
        private Panel _contentHost;
        private Panel _rightInfo;

        private Label _brand;
        private Button _btnDashboard;
        private Button _btnMovies;
        private Button _btnSchedules;
        private Button _btnTickets;
        private Button _btnAccounts;
        private Button _btnStaff;
        private Button _btnLogout;

        private Label _infoLabel;
        private Label _infoHint;
        private FlowLayoutPanel _assetsFlow;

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
            this._menu = new System.Windows.Forms.Panel();
            this._btnLogout = new System.Windows.Forms.Button();
            this._btnStaff = new System.Windows.Forms.Button();
            this._btnAccounts = new System.Windows.Forms.Button();
            this._btnTickets = new System.Windows.Forms.Button();
            this._btnSchedules = new System.Windows.Forms.Button();
            this._btnMovies = new System.Windows.Forms.Button();
            this._btnDashboard = new System.Windows.Forms.Button();
            this._brand = new System.Windows.Forms.Label();
            this._contentHost = new System.Windows.Forms.Panel();
            this._rightInfo = new System.Windows.Forms.Panel();
            this._infoLabel = new System.Windows.Forms.Label();
            this._infoHint = new System.Windows.Forms.Label();
            this._assetsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._menu.SuspendLayout();
            this._rightInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // _menu
            // 
            this._menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this._menu.Controls.Add(this._brand);
            this._menu.Controls.Add(this._btnLogout);
            this._menu.Controls.Add(this._btnStaff);
            this._menu.Controls.Add(this._btnAccounts);
            this._menu.Controls.Add(this._btnTickets);
            this._menu.Controls.Add(this._btnSchedules);
            this._menu.Controls.Add(this._btnMovies);
            this._menu.Controls.Add(this._btnDashboard);
            this._menu.Dock = System.Windows.Forms.DockStyle.Left;
            this._menu.Location = new System.Drawing.Point(0, 0);
            this._menu.Name = "_menu";
            this._menu.Padding = new System.Windows.Forms.Padding(12, 16, 12, 16);
            this._menu.Size = new System.Drawing.Size(220, 850);
            this._menu.TabIndex = 0;
            // 
            // _btnLogout
            // 
            this._btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnLogout.FlatAppearance.BorderSize = 0;
            this._btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnLogout.ForeColor = System.Drawing.Color.White;
            this._btnLogout.Location = new System.Drawing.Point(12, 268);
            this._btnLogout.Name = "_btnLogout";
            this._btnLogout.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnLogout.Size = new System.Drawing.Size(196, 42);
            this._btnLogout.TabIndex = 0;
            this._btnLogout.Text = "Logout";
            this._btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnLogout.UseVisualStyleBackColor = false;
            // 
            // _btnStaff
            // 
            this._btnStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnStaff.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnStaff.FlatAppearance.BorderSize = 0;
            this._btnStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnStaff.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnStaff.ForeColor = System.Drawing.Color.White;
            this._btnStaff.Location = new System.Drawing.Point(12, 226);
            this._btnStaff.Name = "_btnStaff";
            this._btnStaff.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnStaff.Size = new System.Drawing.Size(196, 42);
            this._btnStaff.TabIndex = 1;
            this._btnStaff.Text = "Staff";
            this._btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnStaff.UseVisualStyleBackColor = false;
            // 
            // _btnAccounts
            // 
            this._btnAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnAccounts.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAccounts.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnAccounts.FlatAppearance.BorderSize = 0;
            this._btnAccounts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnAccounts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAccounts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnAccounts.ForeColor = System.Drawing.Color.White;
            this._btnAccounts.Location = new System.Drawing.Point(12, 184);
            this._btnAccounts.Name = "_btnAccounts";
            this._btnAccounts.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnAccounts.Size = new System.Drawing.Size(196, 42);
            this._btnAccounts.TabIndex = 2;
            this._btnAccounts.Text = "Accounts";
            this._btnAccounts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnAccounts.UseVisualStyleBackColor = false;
            // 
            // _btnTickets
            // 
            this._btnTickets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnTickets.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnTickets.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnTickets.FlatAppearance.BorderSize = 0;
            this._btnTickets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnTickets.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnTickets.ForeColor = System.Drawing.Color.White;
            this._btnTickets.Location = new System.Drawing.Point(12, 142);
            this._btnTickets.Name = "_btnTickets";
            this._btnTickets.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnTickets.Size = new System.Drawing.Size(196, 42);
            this._btnTickets.TabIndex = 3;
            this._btnTickets.Text = "Tickets";
            this._btnTickets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnTickets.UseVisualStyleBackColor = false;
            // 
            // _btnSchedules
            // 
            this._btnSchedules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnSchedules.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSchedules.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnSchedules.FlatAppearance.BorderSize = 0;
            this._btnSchedules.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnSchedules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSchedules.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnSchedules.ForeColor = System.Drawing.Color.White;
            this._btnSchedules.Location = new System.Drawing.Point(12, 100);
            this._btnSchedules.Name = "_btnSchedules";
            this._btnSchedules.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnSchedules.Size = new System.Drawing.Size(196, 42);
            this._btnSchedules.TabIndex = 4;
            this._btnSchedules.Text = "Schedules";
            this._btnSchedules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnSchedules.UseVisualStyleBackColor = false;
            // 
            // _btnMovies
            // 
            this._btnMovies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnMovies.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnMovies.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnMovies.FlatAppearance.BorderSize = 0;
            this._btnMovies.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnMovies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnMovies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnMovies.ForeColor = System.Drawing.Color.White;
            this._btnMovies.Location = new System.Drawing.Point(12, 58);
            this._btnMovies.Name = "_btnMovies";
            this._btnMovies.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnMovies.Size = new System.Drawing.Size(196, 42);
            this._btnMovies.TabIndex = 5;
            this._btnMovies.Text = "Movies";
            this._btnMovies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnMovies.UseVisualStyleBackColor = false;
            // 
            // _btnDashboard
            // 
            this._btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this._btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this._btnDashboard.FlatAppearance.BorderSize = 0;
            this._btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this._btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnDashboard.ForeColor = System.Drawing.Color.White;
            this._btnDashboard.Location = new System.Drawing.Point(12, 16);
            this._btnDashboard.Name = "_btnDashboard";
            this._btnDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._btnDashboard.Size = new System.Drawing.Size(196, 42);
            this._btnDashboard.TabIndex = 6;
            this._btnDashboard.Text = "Dashboard";
            this._btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._btnDashboard.UseVisualStyleBackColor = false;
            // 
            // _brand
            // 
            this._brand.Dock = System.Windows.Forms.DockStyle.Top;
            this._brand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._brand.ForeColor = System.Drawing.Color.White;
            this._brand.Location = new System.Drawing.Point(12, 310);
            this._brand.Name = "_brand";
            this._brand.Size = new System.Drawing.Size(196, 46);
            this._brand.TabIndex = 7;
            this._brand.Text = "Cinemaa";
            // 
            // _contentHost
            // 
            this._contentHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contentHost.Location = new System.Drawing.Point(0, 0);
            this._contentHost.Name = "_contentHost";
            this._contentHost.Padding = new System.Windows.Forms.Padding(16);
            this._contentHost.Size = new System.Drawing.Size(1400, 850);
            this._contentHost.TabIndex = 2;
            // 
            // _rightInfo
            // 
            this._rightInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this._rightInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this._rightInfo.Controls.Add(this._assetsFlow);
            this._rightInfo.Controls.Add(this._infoHint);
            this._rightInfo.Controls.Add(this._infoLabel);
            this._rightInfo.Dock = System.Windows.Forms.DockStyle.Right;
            this._rightInfo.Location = new System.Drawing.Point(1140, 0);
            this._rightInfo.Name = "_rightInfo";
            this._rightInfo.Padding = new System.Windows.Forms.Padding(12, 16, 12, 16);
            this._rightInfo.Size = new System.Drawing.Size(260, 850);
            this._rightInfo.TabIndex = 1;
            // 
            // _infoLabel
            // 
            this._infoLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this._infoLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._infoLabel.ForeColor = System.Drawing.Color.White;
            this._infoLabel.Location = new System.Drawing.Point(12, 16);
            this._infoLabel.Name = "_infoLabel";
            this._infoLabel.Size = new System.Drawing.Size(232, 26);
            this._infoLabel.TabIndex = 0;
            this._infoLabel.Text = "Info";
            // 
            // _infoHint
            // 
            this._infoHint.Dock = System.Windows.Forms.DockStyle.Top;
            this._infoHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._infoHint.ForeColor = System.Drawing.Color.Gainsboro;
            this._infoHint.Location = new System.Drawing.Point(12, 42);
            this._infoHint.Name = "_infoHint";
            this._infoHint.Size = new System.Drawing.Size(232, 60);
            this._infoHint.TabIndex = 1;
            this._infoHint.Text = "Right panel placeholder.\r\nAdd stats/summary here.";

            // _assetsFlow
            // 
            this._assetsFlow.Dock = System.Windows.Forms.DockStyle.Top;
            this._assetsFlow.AutoScroll = true;
            this._assetsFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this._assetsFlow.WrapContents = true;
            this._assetsFlow.Location = new System.Drawing.Point(12, 118);
            this._assetsFlow.Name = "_assetsFlow";
            this._assetsFlow.Size = new System.Drawing.Size(232, 200);
            this._assetsFlow.TabIndex = 2;
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.Controls.Add(this._menu);
            this.Controls.Add(this._rightInfo);
            this.Controls.Add(this._contentHost);
            this.Name = "AdminMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cinemaa - Admin";
            this._menu.ResumeLayout(false);
            this._rightInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

