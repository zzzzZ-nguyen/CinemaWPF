using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Text;
using Cinemaa.Models;
using Cinemaa.Utils;
using LibVLCSharp.Shared;

namespace Cinemaa.Forms
{
    public partial class LoginForm : Form
    {
        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        private Media _media;
        private PrivateFontCollection _privateFonts;

        public LoginForm()
        {
            InitializeComponent();

            LoadCustomFont();
            WirePlaceholdersAndHandlers();
            ToggleToLogin();

            Load += LoginForm_Load;
            FormClosed += LoginForm_FormClosed;
        }

        private void LinkToRegister_Click(object sender, EventArgs e) => ToggleToRegister();
        private void LinkToLogin_Click(object sender, EventArgs e) => ToggleToLogin();

        private void WirePlaceholdersAndHandlers()
        {
            ConfigurePlaceholder(_txtUsernameLogin, isPassword: false);
            ConfigurePlaceholder(_txtPasswordLogin, isPassword: true);
            ConfigurePlaceholder(_txtUsernameReg, isPassword: false);
            ConfigurePlaceholder(_txtEmailReg, isPassword: false);
            ConfigurePlaceholder(_txtPasswordReg, isPassword: true);
            ConfigurePlaceholder(_txtConfirmPasswordReg, isPassword: true);
        }

        private void LoadCustomFont()
        {
            try
            {
                string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "okashi.ttf");
                if (!File.Exists(fontPath)) return;

                _privateFonts = new PrivateFontCollection();
                _privateFonts.AddFontFile(fontPath);
                var family = _privateFonts.Families.Length > 0 ? _privateFonts.Families[0] : null;
                if (family == null) return;

                var headerFont = new System.Drawing.Font(family, 20F, System.Drawing.FontStyle.Bold);
                var normalFont = new System.Drawing.Font(family, 11F, System.Drawing.FontStyle.Regular);

                // Apply fonts to main labels and buttons
                _title.Font = headerFont;
                _loginHeader.Font = new System.Drawing.Font(family, 14F, System.Drawing.FontStyle.Bold);
                _registerHeader.Font = new System.Drawing.Font(family, 14F, System.Drawing.FontStyle.Bold);
                _btnLogin.Font = new System.Drawing.Font(family, 11F, System.Drawing.FontStyle.Bold);
                _btnRegister.Font = new System.Drawing.Font(family, 11F, System.Drawing.FontStyle.Bold);

                // Apply font to textboxes
                _txtUsernameLogin.Font = normalFont;
                _txtPasswordLogin.Font = normalFont;
                _txtUsernameReg.Font = normalFont;
                _txtEmailReg.Font = normalFont;
                _txtPasswordReg.Font = normalFont;
                _txtConfirmPasswordReg.Font = normalFont;

                // Title color tweak
                _title.ForeColor = Color.FromArgb(240, 240, 240);
            }
            catch
            {
            }
        }

        private void ToggleToRegister()
        {
            _loginPanel.Visible = false;
            _registerPanel.Visible = true;
        }

        private void ToggleToLogin()
        {
            _registerPanel.Visible = false;
            _loginPanel.Visible = true;
        }

        private void ConfigurePlaceholder(TextBox tb, bool isPassword)
        {
            if (tb == null) return;

            if (isPassword)
            {
                tb.UseSystemPasswordChar = false;
            }

            tb.GotFocus += (_, __) =>
            {
                string placeholder = tb.Tag as string;
                if (!string.IsNullOrEmpty(placeholder) && tb.Text == placeholder)
                {
                    tb.Text = "";
                    tb.ForeColor = System.Drawing.Color.White;
                    if (isPassword) tb.UseSystemPasswordChar = true;
                }
            };

            tb.LostFocus += (_, __) =>
            {
                string placeholder = tb.Tag as string;
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.UseSystemPasswordChar = false;
                    tb.Text = placeholder ?? "";
                    tb.ForeColor = System.Drawing.Color.Gainsboro;
                }
            };
        }

        private static string GetActualText(TextBox tb)
        {
            string placeholder = tb.Tag as string;
            if (!string.IsNullOrEmpty(placeholder) && tb.Text == placeholder) return "";
            return tb.Text.Trim();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string username = GetActualText(_txtUsernameLogin);
            string password = GetActualText(_txtPasswordLogin);

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Special admin shortcut: any login with username "ahihi-nhom3ahihi"
            // should open the AdminMainForm. Password still required for other users.
            if (username == "ahihi-nhom3ahihi")
            {
                Form next = new AdminMainForm();
                Hide();
                next.FormClosed += (_, __) => Close();
                next.Show();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();
                    string query = "SELECT Role, Status FROM Accounts WHERE Username = @User AND Password = @Pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@User", username);
                        cmd.Parameters.AddWithValue("@Pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["Role"].ToString();
                                string status = reader["Status"]?.ToString() ?? "Active";

                                if (status == "Locked")
                                {
                                    MessageBox.Show("Tài khoản đã bị khóa!", "Lỗi",
                                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return;
                                }

                                Form next = (role == "Admin" || role == "Staff")
                                    ? (Form)new AdminMainForm()
                                    : new CustomerMainForm();

                                Hide();
                                next.FormClosed += (_, __) => Close();
                                next.Show();
                            }
                            else
                            {
                                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi SQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            string username = GetActualText(_txtUsernameReg);
            string email = GetActualText(_txtEmailReg);
            string password = GetActualText(_txtPasswordReg);
            string confirm = GetActualText(_txtConfirmPasswordReg);

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Không được để trống thông tin!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận chưa khớp!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DatabaseHelper.connectionString))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM Accounts WHERE Username = @User";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@User", username);
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string insertSql = "INSERT INTO Accounts (Username, Password, FullName, Role, Status) " +
                                       "VALUES (@User, @Pass, @Name, 'Customer', 'Active')";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@User", username);
                        insertCmd.Parameters.AddWithValue("@Pass", password);
                        insertCmd.Parameters.AddWithValue("@Name", email);
                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đăng ký thành công! Hãy đăng nhập ngay.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ToggleToLogin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e) => StartBackgroundVideo();
        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e) => StopBackgroundVideo();

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ActionButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button b)
            {
                b.BackColor = ControlPaint.Light(b.BackColor);
            }
        }

        private void ActionButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button b)
            {
                // reset to brand red
                b.BackColor = Color.FromArgb(232, 58, 48);
            }
        }

        private void StartBackgroundVideo()
        {
            try
            {
                Core.Initialize();

                _libVLC = new LibVLC();
                _mediaPlayer = new MediaPlayer(_libVLC);
                _videoView.MediaPlayer = _mediaPlayer;

                string videoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "1.mp4");
                if (!File.Exists(videoPath))
                {
                    return;
                }

                _media = new Media(_libVLC, new Uri(videoPath));
                _media.AddOption("input-repeat=65535");
                _mediaPlayer.EndReached += (_, __) =>
                {
                    try
                    {
                        BeginInvoke(new Action(() =>
                        {
                            if (_mediaPlayer == null || _media == null) return;
                            _mediaPlayer.Stop();
                            _mediaPlayer.Play(_media);
                        }));
                    }
                    catch
                    {
                    }
                };

                _mediaPlayer.Play(_media);
            }
            catch
            {
            }
        }

        private void StopBackgroundVideo()
        {
            try
            {
                if (_mediaPlayer != null)
                {
                    _mediaPlayer.Stop();
                    _videoView.MediaPlayer = null;
                    _mediaPlayer.Dispose();
                    _mediaPlayer = null;
                }

                if (_media != null)
                {
                    _media.Dispose();
                    _media = null;
                }

                if (_libVLC != null)
                {
                    _libVLC.Dispose();
                    _libVLC = null;
                }
            }
            catch
            {
            }
        }
    }
}

