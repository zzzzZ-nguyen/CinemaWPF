using System;
using System.Drawing;
using System.Windows.Forms;
using Cinemaa.Models;

namespace Cinemaa.Controls
{
    public partial class ManageTicketsControl : UserControl
    {
        public ManageTicketsControl()
        {
            InitializeComponent();
            Load += ManageTicketsControl_Load;
        }

        private void ManageTicketsControl_Load(object sender, EventArgs e) => LoadTickets();
        private void BtnReload_Click(object sender, EventArgs e) => LoadTickets();

        private void LoadTickets()
        {
            try
            {
                var tickets = DatabaseHelper.GetAllTickets();
                _grid.DataSource = tickets;
                _lblCount.Text = $"Tickets: {tickets?.Count ?? 0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải vé: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

