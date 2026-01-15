using DevExpress.Utils.Extensions;
using DevExpress.XtraEditors.Camera;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;

namespace Alignment
{
    public partial class CameraLive : Form
    {
        private CameraControl cameraControl;

        public CameraLive()
        {
            InitializeComponent();
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "Camera Control Demo";
            this.Width = 550;
            this.Height = 550;
            this.StartPosition = FormStartPosition.CenterScreen;
            
            cameraControl = new CameraControl();
            cameraControl.Dock = DockStyle.Fill;
            
            cameraControl.CameraStateChanged += CameraControl_CameraStateChanged;
            panel1.AddControl(cameraControl);
            //this.Controls.Add(cameraControl);
            this.Controls.Add(panel1);

        }   

        private void CameraControl_CameraStateChanged(object sender, string state)
        {
            Console.WriteLine($"[Camera event] => {state}");
        }
    }
}
