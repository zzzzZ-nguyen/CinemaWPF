using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Cinemaa.Controls
{
    partial class StaffControl
    {
        private IContainer components = null;

        private Label _header;
        private FlowLayoutPanel _flow;
        private Label _detail;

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
            this._header = new System.Windows.Forms.Label();
            this._flow = new System.Windows.Forms.FlowLayoutPanel();
            this._detail = new System.Windows.Forms.Label();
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
            this._header.Text = "Staff";
            // 
            // _flow
            // 
            this._flow.AutoScroll = true;
            this._flow.Dock = System.Windows.Forms.DockStyle.Top;
            this._flow.Location = new System.Drawing.Point(0, 34);
            this._flow.Name = "_flow";
            this._flow.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this._flow.Size = new System.Drawing.Size(150, 140);
            this._flow.TabIndex = 1;
            this._flow.WrapContents = false;
            // 
            // _detail
            // 
            this._detail.Dock = System.Windows.Forms.DockStyle.Fill;
            this._detail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._detail.ForeColor = System.Drawing.Color.Gainsboro;
            this._detail.Location = new System.Drawing.Point(0, 174);
            this._detail.Name = "_detail";
            this._detail.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this._detail.Size = new System.Drawing.Size(150, 0);
            this._detail.TabIndex = 2;
            this._detail.Text = "Chọn một thành viên để xem chi tiết.";
            // 
            // StaffControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.Controls.Add(this._detail);
            this.Controls.Add(this._flow);
            this.Controls.Add(this._header);
            this.Name = "StaffControl";
            this.ResumeLayout(false);

        }
    }
}

