using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Alignment
{
    public partial class CameraControl : UserControl
    {
        // 🔹 Trạng thái camera
        private bool _isRunning = false;
        public string cameraStatus => lblStatus.Text;


        // 🔹 Sự kiện gửi ra ngoài (có dữ liệu kèm theo)
        public event EventHandler<string> CameraStateChanged;
        
 

        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        

        public CameraControl()
        {
            InitializeComponent();

            InitUI();
        }

        // 🔹 Khởi tạo giao diện
        private void InitUI()
        {
            //this.Dock = DockStyle.Left;
            this.BackColor = Color.FromArgb(240, 240, 240);

            btnStart = new Button
            {
                Text = "Start Camera",
                Location = new Point(20, 20),
                Size = new Size(120, 40),
                BackColor = Color.LightGreen
            };
            btnStart.Click += BtnStart_Click;

            btnStop = new Button
            {
                Text = "Stop Camera",
                Location = new Point(160, 20),
                Size = new Size(120, 40),
                BackColor = Color.LightCoral,
                Enabled = false
            };
            btnStop.Click += BtnStop_Click;

            lblStatus = new Label
            {
                Text = "Status: Idle",
                AutoSize = true,
                Location = new Point(20, 80),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray
            };

            this.Controls.Add(btnStart);
            this.Controls.Add(btnStop);
            this.Controls.Add(lblStatus);
        }

        // 🔹 Khi nhấn Start
        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            _isRunning = true;
            UpdateUI("Started");

            // 🔹 Gửi event ra ngoài
            CameraStateChanged?.Invoke(this, "Started");
        }

        // 🔹 Khi nhấn Stop
        private void BtnStop_Click(object sender, EventArgs e)
        {
            if (!_isRunning) return;

            _isRunning = false;
            UpdateUI("Stopped");

            // 🔹 Gửi event ra ngoài
            CameraStateChanged?.Invoke(this, "Stopped");
        }

        // 🔹 Cập nhật trạng thái giao diện
        private void UpdateUI(string state)
        {
            lblStatus.Text = $"Status: {state}";
            lblStatus.ForeColor = state == "Started" ? Color.Green : Color.Red;
            btnStart.Enabled = !_isRunning;
            btnStop.Enabled = _isRunning;
        }

        // 🔹 Public method để Form ngoài có thể truy cập
        public bool IsCameraRunning => _isRunning;
    }
}
