using Alignment;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;

using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using static Alignment.FormRun;


namespace Alignment
{
    public partial class FormTeach : Form
    {
        private List<TemplateInfo> teachPoints = new List<TemplateInfo>();
        private Bitmap loadedImage;
        private string currentImagePath = "";


        private bool isSelecting = false;
        private PointF startPt, endPt;
        private List<TemplateInfo> templates = new List<TemplateInfo>();
        private Mat teachImage;


        // ====== Global variables ======
        
        
        private List<TemplateInfo> teachTemplates = new List<TemplateInfo>();

        private bool isMouseDown = false;
        private System.Drawing.Point startPoint;
        private Rectangle selectionRect;


        public FormTeach()
        {
            InitializeComponent();
            InitUI();
        }

        private PictureBox pictureBox;
        private ListBox listBoxPoints;
        private Button btnLoad, btnSave, btnClear, btnRun, btnInterface;
        int dx, dy;
        private void InitUI()
        {
            this.Text = "AOI Teach Mode";
            this.Width = 1000;
            this.Height = 700;
            dx = 0;
            dy = 30;
            pictureBox = new PictureBox()
            {
                Dock = DockStyle.Left,
                Width = 700,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            #region Đăng ký sự kiện cho pictureBox
            //pictureBox.MouseClick += PictureBox_MouseClick;
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;
            #endregion

            listBoxPoints = new ListBox()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10)
            };

            Panel panelRight = new Panel()
            {
                Dock = DockStyle.Right,
                Width = 280,
                Padding = new Padding(10)
            };

            btnLoad = new Button() { Text = "Load Image", Dock = DockStyle.Top, Height = 40 };
            btnSave = new Button() { Text = "Save Points", Dock = DockStyle.Top, Height = 40 };
            btnClear = new Button() { Text = "Clear Points", Dock = DockStyle.Top, Height = 40 };
            btnRun = new Button() { Text = "Run Align", Height = 40,Dock = DockStyle.Top };
            btnInterface = new Button() { Text = "Test interface", Height = 40, Dock = DockStyle.Top };

            #region Đăng ký sự kiện cho các buttons
            btnLoad.Click += BtnLoad_Click;
            btnSave.Click += BtnSave_Click;
            btnClear.Click += BtnClear_Click;
            btnRun.Click += (s, e) => new FormRun("Form starting...").ShowDialog();
            btnInterface.Click += BtnInterface_Click;

            #endregion

            panelRight.Controls.Add(listBoxPoints);
            panelRight.Controls.Add(btnInterface);
            panelRight.Controls.Add(btnRun);
            panelRight.Controls.Add(btnClear);
            panelRight.Controls.Add(btnSave);
            panelRight.Controls.Add(btnLoad);

            this.Controls.Add(pictureBox);
            this.Controls.Add(panelRight);
        }

        private void BtnInterface_Click(object sender, EventArgs e)
        {
            OrderService osv = new OrderService(new PayPalProcessor());
            osv.PlaceOrder(11.6m);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.bmp;*.png;*.jpg";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                currentImagePath = dlg.FileName;
                teachImage = Cv2.ImRead(currentImagePath, ImreadModes.Color);
                pictureBox.Image = BitmapConverter.ToBitmap(teachImage);
                teachTemplates.Clear();
                listBoxPoints.Items.Clear();

                teachImage = CommonMethods.ToMat((Bitmap)pictureBox.Image);
            }
        }


        //private void PictureBox_MouseClick(object sender, MouseEventArgs e)
        //{
        //    if (loadedImage == null) return;

        //    // Chuyển tọa độ click trong PictureBox sang tọa độ thật trong ảnh
        //    PointF imgPoint = GetImageCoordinates(e.Location);
        //    //teachPoints.Add(imgPoint);

        //    listBoxPoints.Items.Add($"({imgPoint.X:F1}, {imgPoint.Y:F1})");

        //    // Vẽ dấu chấm trên ảnh
        //    DrawPointOnImage(imgPoint);
        //}

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown)
            {
                selectionRect = new Rectangle(
                    Math.Min(startPoint.X, e.X),
                    Math.Min(startPoint.Y, e.Y),
                    Math.Abs(e.X - startPoint.X),
                    Math.Abs(e.Y - startPoint.Y)
                );
                pictureBox.Invalidate(); // vẽ lại khung ROI
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (teachImage == null) return;
            isMouseDown = true;
            startPoint = e.Location;
            selectionRect = new Rectangle(e.Location, new System.Drawing.Size(0, 0));
        }


        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isMouseDown) return;
            isMouseDown = false;

            // ===== Lấy ROI trong toạ độ ảnh gốc =====
            // Kích thước thật của ảnh gốc
            float imageW = teachImage.Width;
            float imageH = teachImage.Height;

            // Kích thước khung hiển thị PictureBox
            float boxW = pictureBox.Width;
            float boxH = pictureBox.Height;

            // Tính tỷ lệ scale (ảnh gốc so với khung hiển thị)
            float scale = Math.Min(boxW / imageW, boxH / imageH);

            // Tính phần viền đen (offset)
            float offsetX = (boxW - imageW * scale) / 2f;
            float offsetY = (boxH - imageH * scale) / 2f;

            // Quy đổi tọa độ vùng ROI về ảnh gốc
            int x = (int)((selectionRect.X - offsetX) / scale);
            int y = (int)((selectionRect.Y - offsetY) / scale);
            int w = (int)(selectionRect.Width / scale);
            int h = (int)(selectionRect.Height / scale);

            // Giới hạn trong vùng ảnh
            x = Math.Max(0, Math.Min(x, (int)imageW - 1));
            y = Math.Max(0, Math.Min(y, (int)imageH - 1));
            w = Math.Min(w, (int)imageW - x);
            h = Math.Min(h, (int)imageH - y);

            if (w < 5 || h < 5)
            {
                MessageBox.Show("ROI quá nhỏ!");
                return;
            }

            Rect roi = new Rect(x, y, w, h);
            Mat cropped = new Mat(teachImage, roi);

            // ===== Tính tâm ROI (Cx, Cy) =====
            float cx = x + w / 2f;
            float cy = y + h / 2f;

            // ===== Lưu template crop ra file =====
            string templateFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates");
            Directory.CreateDirectory(templateFolder);
            string templateFile = Path.Combine(templateFolder, $"template_{teachTemplates.Count + 1:D2}.png");
            Cv2.ImWrite(templateFile, cropped);

            // ===== Thêm vào danh sách teachTemplates =====
            TemplateInfo info = new TemplateInfo()
            {
                Name = $"Mark_{teachTemplates.Count + 1}",
                X = x,
                Y = y,
                W = w,
                H = h,
                Cx = cx,
                Cy = cy,
                File = templateFile
            };
            teachTemplates.Add(info);

            listBoxPoints.Items.Add($"{info.Name} | ({cx:F1},{cy:F1}) [{w}x{h}]");
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (isMouseDown && selectionRect.Width > 0 && selectionRect.Height > 0)
            {
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    e.Graphics.DrawRectangle(pen, selectionRect);
                }
            }
        }


        private PointF GetImageCoordinates(PointF mousePoint)
        {
            if (pictureBox.Image == null) return PointF.Empty;

            var img = pictureBox.Image;
            var pbSize = pictureBox.ClientSize;

            // Tính tỉ lệ phóng / thu khi hiển thị ảnh
            float ratioWidth = (float)img.Width / pbSize.Width;
            float ratioHeight = (float)img.Height / pbSize.Height;

            // Lấy tỉ lệ hiển thị thật (zoom fit)
            float zoom = Math.Min((float)pbSize.Width / img.Width,
                                  (float)pbSize.Height / img.Height);

            // Tính offset (vì ảnh có thể không chiếm hết PictureBox)
            float xOffset = (pbSize.Width - img.Width * zoom) / 2;
            float yOffset = (pbSize.Height - img.Height * zoom) / 2;

            // Chuyển đổi từ toạ độ click (pixel trên PictureBox) sang ảnh gốc
            float imgX = (mousePoint.X - xOffset) / zoom;
            float imgY = (mousePoint.Y - yOffset) / zoom;

            imgX = Math.Max(0, Math.Min(img.Width - 1, imgX));
            imgY = Math.Max(0, Math.Min(img.Height - 1, imgY));

            return new PointF(imgX, imgY);
        }

        private void DrawPointOnImage(PointF pt)
        {
            if (loadedImage == null) return;

            using (Graphics g = Graphics.FromImage(loadedImage))
            {
                g.FillEllipse(Brushes.Red, pt.X - 4, pt.Y - 4, 8, 8);
                g.DrawString((teachPoints.Count).ToString(),
                    new Font("Arial", 10, FontStyle.Bold),
                    Brushes.Yellow, pt.X + 5, pt.Y + 5);
            }

            pictureBox.Image = (Bitmap)loadedImage.Clone();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            teachPoints.Clear();
            listBoxPoints.Items.Clear();
            if (!string.IsNullOrEmpty(currentImagePath))
                loadedImage = new Bitmap(currentImagePath);
            pictureBox.Image = loadedImage;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (teachTemplates.Count == 0)
            {
                MessageBox.Show("Chưa có template nào để lưu!");
                return;
            }

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "JSON File|*.json";
            dlg.FileName = "teach_templates.json";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var data = new TeachData()
                {
                    image = Path.GetFileName(currentImagePath),
                    templates = teachTemplates
                };

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(dlg.FileName, json);

                MessageBox.Show("Đã lưu file: " + dlg.FileName);
            }
        }


    }
}