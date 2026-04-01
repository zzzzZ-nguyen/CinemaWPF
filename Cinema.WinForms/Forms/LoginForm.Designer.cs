using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibVLCSharp.WinForms;

namespace Cinemaa.Forms
{
    partial class LoginForm
    {
        private IContainer components = null;

        private VideoView _videoView;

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
            this._videoView = new LibVLCSharp.WinForms.VideoView();
            this.videoView1 = new LibVLCSharp.WinForms.VideoView();
            this._cardPanel = new System.Windows.Forms.Panel();
            this._registerPanel = new System.Windows.Forms.Panel();
            this._registerHeader = new System.Windows.Forms.Label();
            this._txtUsernameReg = new System.Windows.Forms.TextBox();
            this._txtEmailReg = new System.Windows.Forms.TextBox();
            this._txtPasswordReg = new System.Windows.Forms.TextBox();
            this._txtConfirmPasswordReg = new System.Windows.Forms.TextBox();
            this._btnRegister = new System.Windows.Forms.Button();
            this._linkToLogin = new System.Windows.Forms.LinkLabel();
            this._loginPanel = new System.Windows.Forms.Panel();
            this._loginHeader = new System.Windows.Forms.Label();
            this._txtUsernameLogin = new System.Windows.Forms.TextBox();
            this._txtPasswordLogin = new System.Windows.Forms.TextBox();
            this._btnLogin = new System.Windows.Forms.Button();
            this._linkToRegister = new System.Windows.Forms.LinkLabel();
            this._title = new System.Windows.Forms.Label();
            this._topBar = new System.Windows.Forms.Panel();
            this._btnClose = new System.Windows.Forms.Button();
            this._overlay = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this._videoView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).BeginInit();
            this._cardPanel.SuspendLayout();
            this._registerPanel.SuspendLayout();
            this._loginPanel.SuspendLayout();
            this._topBar.SuspendLayout();
            this._overlay.SuspendLayout();
            this.SuspendLayout();
            // 
            // _videoView
            // 
            this._videoView.BackColor = System.Drawing.Color.Black;
            this._videoView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._videoView.ImeMode = System.Windows.Forms.ImeMode.On;
            this._videoView.Location = new System.Drawing.Point(0, 0);
            this._videoView.MediaPlayer = null;
            this._videoView.Name = "_videoView";
            this._videoView.Size = new System.Drawing.Size(730, 700);
            this._videoView.TabIndex = 0;
            // 
            // videoView1
            // 
            this.videoView1.BackColor = System.Drawing.Color.Black;
            this.videoView1.Location = new System.Drawing.Point(535, 298);
            this.videoView1.MediaPlayer = null;
            this.videoView1.Name = "videoView1";
            this.videoView1.Size = new System.Drawing.Size(75, 23);
            this.videoView1.TabIndex = 2;
            this.videoView1.Text = "videoView1";
            // 
            // _cardPanel
            // 
            this._cardPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            // add controls in visual order: topBar -> title -> mode header -> login/register panels
            this._cardPanel.Controls.Add(this._registerPanel);
            this._cardPanel.Controls.Add(this._loginPanel);
            this._cardPanel.Controls.Add(this._modePanel);
            this._cardPanel.Controls.Add(this._title);
            this._cardPanel.Controls.Add(this._topBar);
            this._cardPanel.Location = new System.Drawing.Point(6, 0);
            this._cardPanel.Name = "_cardPanel";
            this._cardPanel.Padding = new System.Windows.Forms.Padding(18);
            this._cardPanel.Size = new System.Drawing.Size(414, 700);
            this._cardPanel.TabIndex = 0;
            // 
            // _registerPanel
            // 
            this._registerPanel.BackColor = System.Drawing.Color.Transparent;
            this._registerPanel.Controls.Add(this._registerHeader);
            this._registerPanel.Controls.Add(this._txtUsernameReg);
            this._registerPanel.Controls.Add(this._txtEmailReg);
            this._registerPanel.Controls.Add(this._txtPasswordReg);
            this._registerPanel.Controls.Add(this._txtConfirmPasswordReg);
            this._registerPanel.Controls.Add(this._btnRegister);
            this._registerPanel.Controls.Add(this._linkToLogin);
            this._registerPanel.ImeMode = System.Windows.Forms.ImeMode.On;
            this._registerPanel.Location = new System.Drawing.Point(18, 123);
            this._registerPanel.Name = "_registerPanel";
            this._registerPanel.Size = new System.Drawing.Size(332, 265);
            this._registerPanel.TabIndex = 3;
            this._registerPanel.Visible = false;

            // _modePanel (header with toggles)
            this._modePanel = new System.Windows.Forms.Panel();
            this._lnkCreate = new System.Windows.Forms.LinkLabel();
            this._lnkSignIn = new System.Windows.Forms.LinkLabel();
            this._modePanel.Location = new System.Drawing.Point(18, 100);
            this._modePanel.Name = "_modePanel";
            this._modePanel.Size = new System.Drawing.Size(332, 24);
            this._modePanel.TabIndex = 4;

            // _lnkCreate
            this._lnkCreate.ActiveLinkColor = System.Drawing.Color.White;
            this._lnkCreate.LinkColor = System.Drawing.Color.White;
            this._lnkCreate.Location = new System.Drawing.Point(0, 0);
            this._lnkCreate.Name = "_lnkCreate";
            this._lnkCreate.Size = new System.Drawing.Size(160, 24);
            this._lnkCreate.Text = "Create account";
            this._lnkCreate.Click += new System.EventHandler(this.LinkToRegister_Click);

            // _lnkSignIn
            this._lnkSignIn.ActiveLinkColor = System.Drawing.Color.White;
            this._lnkSignIn.LinkColor = System.Drawing.Color.White;
            this._lnkSignIn.Location = new System.Drawing.Point(170, 0);
            this._lnkSignIn.Name = "_lnkSignIn";
            this._lnkSignIn.Size = new System.Drawing.Size(160, 24);
            this._lnkSignIn.Text = "Sign in";
            this._lnkSignIn.Click += new System.EventHandler(this.LinkToLogin_Click);

            this._modePanel.Controls.Add(this._lnkCreate);
            this._modePanel.Controls.Add(this._lnkSignIn);
            // 
            // _registerHeader
            // 
            this._registerHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._registerHeader.ForeColor = System.Drawing.Color.White;
            this._registerHeader.Location = new System.Drawing.Point(0, 0);
            this._registerHeader.Name = "_registerHeader";
            this._registerHeader.Size = new System.Drawing.Size(332, 32);
            this._registerHeader.TabIndex = 0;
            this._registerHeader.Text = "Create account";
            // 
            // _txtUsernameReg
            // 
            this._txtUsernameReg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._txtUsernameReg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtUsernameReg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtUsernameReg.ForeColor = System.Drawing.Color.Gainsboro;
            this._txtUsernameReg.Location = new System.Drawing.Point(0, 40);
            this._txtUsernameReg.Name = "_txtUsernameReg";
            this._txtUsernameReg.Size = new System.Drawing.Size(332, 32);
            this._txtUsernameReg.TabIndex = 1;
            this._txtUsernameReg.Tag = "Username";
            this._txtUsernameReg.Text = "Username";
          
            // 
            // _txtEmailReg
            // 
            this._txtEmailReg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._txtEmailReg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtEmailReg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtEmailReg.ForeColor = System.Drawing.Color.Gainsboro;
            this._txtEmailReg.Location = new System.Drawing.Point(0, 80);
            this._txtEmailReg.Name = "_txtEmailReg";
            this._txtEmailReg.Size = new System.Drawing.Size(332, 32);
            this._txtEmailReg.TabIndex = 2;
            this._txtEmailReg.Tag = "Email (saved as FullName)";
            this._txtEmailReg.Text = "Email (saved as FullName)";
            // 
            // _txtPasswordReg
            // 
            this._txtPasswordReg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._txtPasswordReg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtPasswordReg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtPasswordReg.ForeColor = System.Drawing.Color.Gainsboro;
            this._txtPasswordReg.Location = new System.Drawing.Point(0, 120);
            this._txtPasswordReg.Name = "_txtPasswordReg";
            this._txtPasswordReg.Size = new System.Drawing.Size(332, 32);
            this._txtPasswordReg.TabIndex = 3;
            this._txtPasswordReg.Tag = "Password";
            this._txtPasswordReg.Text = "Password";
            // 
            // _txtConfirmPasswordReg
            // 
            this._txtConfirmPasswordReg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._txtConfirmPasswordReg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtConfirmPasswordReg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtConfirmPasswordReg.ForeColor = System.Drawing.Color.Gainsboro;
            this._txtConfirmPasswordReg.Location = new System.Drawing.Point(0, 160);
            this._txtConfirmPasswordReg.Name = "_txtConfirmPasswordReg";
            this._txtConfirmPasswordReg.Size = new System.Drawing.Size(332, 32);
            this._txtConfirmPasswordReg.TabIndex = 4;
            this._txtConfirmPasswordReg.Tag = "Confirm password";
            this._txtConfirmPasswordReg.Text = "Confirm password";
            // 
            // _btnRegister
            // 
            this._btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(58)))), ((int)(((byte)(48)))));
            this._btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRegister.FlatAppearance.BorderSize = 0;
            this._btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnRegister.ForeColor = System.Drawing.Color.White;
            this._btnRegister.Location = new System.Drawing.Point(0, 200);
            this._btnRegister.Name = "_btnRegister";
            this._btnRegister.Size = new System.Drawing.Size(332, 42);
            this._btnRegister.TabIndex = 5;
            this._btnRegister.Text = "Register";
            this._btnRegister.UseVisualStyleBackColor = false;
            this._btnRegister.Click += new System.EventHandler(this.RegisterBtn_Click);
            this._btnRegister.MouseEnter += new System.EventHandler(this.ActionButton_MouseEnter);
            this._btnRegister.MouseLeave += new System.EventHandler(this.ActionButton_MouseLeave);
            // 
            // _linkToLogin
            // 
            this._linkToLogin.ActiveLinkColor = System.Drawing.Color.White;
            this._linkToLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._linkToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this._linkToLogin.LinkColor = System.Drawing.Color.White;
            this._linkToLogin.Location = new System.Drawing.Point(0, 248);
            this._linkToLogin.Name = "_linkToLogin";
            this._linkToLogin.Size = new System.Drawing.Size(332, 26);
            this._linkToLogin.TabIndex = 6;
            this._linkToLogin.TabStop = true;
            this._linkToLogin.Text = "Already have an account? Login";
            this._linkToLogin.VisitedLinkColor = System.Drawing.Color.White;
            this._linkToLogin.Click += new System.EventHandler(this.LinkToLogin_Click);
            // 
            // _loginPanel
            // 
            this._loginPanel.BackColor = System.Drawing.Color.Transparent;
            this._loginPanel.Controls.Add(this._loginHeader);
            this._loginPanel.Controls.Add(this._txtUsernameLogin);
            this._loginPanel.Controls.Add(this._txtPasswordLogin);
            this._loginPanel.Controls.Add(this._btnLogin);
            this._loginPanel.Controls.Add(this._linkToRegister);
            this._loginPanel.ImeMode = System.Windows.Forms.ImeMode.On;
            this._loginPanel.Location = new System.Drawing.Point(18, 120);
            this._loginPanel.Name = "_loginPanel";
            this._loginPanel.Size = new System.Drawing.Size(332, 240);
            this._loginPanel.TabIndex = 2;
            // 
            // _loginHeader
            // 
            this._loginHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._loginHeader.ForeColor = System.Drawing.Color.White;
            this._loginHeader.Location = new System.Drawing.Point(0, 0);
            this._loginHeader.Name = "_loginHeader";
            this._loginHeader.Size = new System.Drawing.Size(332, 32);
            this._loginHeader.TabIndex = 0;
            this._loginHeader.Text = "Sign in";
            // 
            // _txtUsernameLogin
            // 
            this._txtUsernameLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._txtUsernameLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtUsernameLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtUsernameLogin.ForeColor = System.Drawing.Color.Gainsboro;
            this._txtUsernameLogin.Location = new System.Drawing.Point(0, 40);
            this._txtUsernameLogin.Name = "_txtUsernameLogin";
            this._txtUsernameLogin.Size = new System.Drawing.Size(332, 32);
            this._txtUsernameLogin.TabIndex = 1;
            this._txtUsernameLogin.Tag = "Username";
            this._txtUsernameLogin.Text = "Username";
            // 
            // _txtPasswordLogin
            // 
            this._txtPasswordLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this._txtPasswordLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtPasswordLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtPasswordLogin.ForeColor = System.Drawing.Color.Gainsboro;
            this._txtPasswordLogin.Location = new System.Drawing.Point(0, 80);
            this._txtPasswordLogin.Name = "_txtPasswordLogin";
            this._txtPasswordLogin.Size = new System.Drawing.Size(332, 32);
            this._txtPasswordLogin.TabIndex = 2;
            this._txtPasswordLogin.Tag = "Password";
            this._txtPasswordLogin.Text = "Password";
            // 
            // _btnLogin
            // 
            this._btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(58)))), ((int)(((byte)(48)))));
            this._btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogin.FlatAppearance.BorderSize = 0;
            this._btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnLogin.ForeColor = System.Drawing.Color.White;
            this._btnLogin.Location = new System.Drawing.Point(0, 120);
            this._btnLogin.Name = "_btnLogin";
            this._btnLogin.Size = new System.Drawing.Size(332, 42);
            this._btnLogin.TabIndex = 3;
            this._btnLogin.Text = "Login";
            this._btnLogin.UseVisualStyleBackColor = false;
            this._btnLogin.Click += new System.EventHandler(this.LoginBtn_Click);
            this._btnLogin.MouseEnter += new System.EventHandler(this.ActionButton_MouseEnter);
            this._btnLogin.MouseLeave += new System.EventHandler(this.ActionButton_MouseLeave);
            // 
            // _linkToRegister
            // 
            this._linkToRegister.ActiveLinkColor = System.Drawing.Color.White;
            this._linkToRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._linkToRegister.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this._linkToRegister.LinkColor = System.Drawing.Color.White;
            this._linkToRegister.Location = new System.Drawing.Point(0, 170);
            this._linkToRegister.Name = "_linkToRegister";
            this._linkToRegister.Size = new System.Drawing.Size(332, 23);
            this._linkToRegister.TabIndex = 4;
            this._linkToRegister.TabStop = true;
            this._linkToRegister.Text = "Don\'t have an account? Register";
            this._linkToRegister.VisitedLinkColor = System.Drawing.Color.White;
            this._linkToRegister.Click += new System.EventHandler(this.LinkToRegister_Click);
            // 
            // _title
            // 
            this._title.Dock = System.Windows.Forms.DockStyle.Top;
            this._title.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._title.ForeColor = System.Drawing.Color.White;
            this._title.Location = new System.Drawing.Point(18, 49);
            this._title.Name = "_title";
            this._title.Size = new System.Drawing.Size(378, 48);
            this._title.TabIndex = 1;
            this._title.Text = "Welcome";
            // 
            // _topBar
            // 
            this._topBar.BackColor = System.Drawing.Color.Transparent;
            this._topBar.Controls.Add(this._btnClose);
            this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._topBar.Location = new System.Drawing.Point(18, 18);
            this._topBar.Name = "_topBar";
            this._topBar.Size = new System.Drawing.Size(378, 31);
            this._topBar.TabIndex = 0;
            // 
            // _btnClose
            // 
            this._btnClose.BackColor = System.Drawing.Color.Transparent;
            this._btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this._btnClose.FlatAppearance.BorderSize = 0;
            this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClose.ForeColor = System.Drawing.Color.White;
            this._btnClose.Location = new System.Drawing.Point(334, 0);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(44, 31);
            this._btnClose.TabIndex = 2;
            this._btnClose.Text = "✕";
            this._btnClose.UseVisualStyleBackColor = false;
            this._btnClose.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // _overlay
            // 
            this._overlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this._overlay.Controls.Add(this._cardPanel);
            this._overlay.Dock = System.Windows.Forms.DockStyle.Right;
            this._overlay.Location = new System.Drawing.Point(730, 0);
            this._overlay.Name = "_overlay";
            this._overlay.Padding = new System.Windows.Forms.Padding(26);
            this._overlay.Size = new System.Drawing.Size(420, 700);
            this._overlay.TabIndex = 1;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1150, 700);
            this.Controls.Add(this.videoView1);
            this.Controls.Add(this._videoView);
            this.Controls.Add(this._overlay);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cinemaa";
            ((System.ComponentModel.ISupportInitialize)(this._videoView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).EndInit();
            this._cardPanel.ResumeLayout(false);
            this._cardPanel.PerformLayout();
            this._registerPanel.ResumeLayout(false);
            this._registerPanel.PerformLayout();
            this._loginPanel.ResumeLayout(false);
            this._loginPanel.PerformLayout();
            this._topBar.ResumeLayout(false);
            this._overlay.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private VideoView videoView1;
        private Panel _cardPanel;
        private Panel _registerPanel;
        private Label _registerHeader;
        private TextBox _txtUsernameReg;
        private TextBox _txtEmailReg;
        private TextBox _txtPasswordReg;
        private TextBox _txtConfirmPasswordReg;
        private Button _btnRegister;
        private LinkLabel _linkToLogin;
        private Panel _loginPanel;
        private Label _loginHeader;
        private TextBox _txtUsernameLogin;
        private TextBox _txtPasswordLogin;
        private Button _btnLogin;
        private LinkLabel _linkToRegister;
        private Label _title;
        private Panel _topBar;
        private Button _btnClose;
        private Panel _overlay;
        private Panel _modePanel;
        private LinkLabel _lnkCreate;
        private LinkLabel _lnkSignIn;

        // Helper removed: inlined control setup to avoid design-time binding issues
    }
}

