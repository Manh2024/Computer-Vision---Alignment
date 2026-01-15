using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace Alignment
{
    public partial class FormRun:Form
    {
        public string image { get; set; }
        public List<TemplateInfo> templates { get; set; }
        public class TeachData { public string image { get; set; } public List<TemplateInfo> templates { get; set; } }
        public FormRun(string message)
        {
            MessageBox.Show(message.ToString());
            InitializeComponent();
            RunAlign();
        }
        // ====== Run Align function ======
        public void RunAlign()
        {
            string teachJsonPath = "teach_templates.json";
            string testImagePath = "image_need_align.jpg";  // Đặt ảnh test thật vào đây

            if (!File.Exists(teachJsonPath) || !File.Exists(testImagePath))
            {
                Console.WriteLine("Không tìm thấy file teach_templates.json hoặc ảnh test!");
                return;
            }

            // --- Load JSON teach ---
            var teachData = JsonSerializer.Deserialize<TeachData>(
                File.ReadAllText(teachJsonPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // --- Load ảnh test ---
            Mat imgTestGray = Cv2.ImRead(testImagePath, ImreadModes.Grayscale);
            Mat imgTestColor = Cv2.ImRead(testImagePath, ImreadModes.Color);

            // --- Khai báo danh sách điểm ---
            List<Point2f> teachPts = new List<Point2f>();
            List<Point2f> testPts = new List<Point2f>();

            // --- Cấu hình ROI và xoay ---
            int roiExpand = 80;             // kích thước ROI quanh Mark (px)
            int[] angles = { -15, -10, -5, 0, 5, 10, 15 };  // góc xoay thử (độ)
            double minCorr = 0.5;           // ngưỡng correlation chấp nhận

            Console.WriteLine("========= TEMPLATE MATCHING =========");

            foreach (var t in teachData.templates)
            {
                string tmplPath = Path.Combine("Templates", Path.GetFileName(t.File));
                if (!File.Exists(tmplPath))
                {
                    Console.WriteLine($"❌ Không tìm thấy {tmplPath}");
                    continue;
                }

                Mat tmpl0 = Cv2.ImRead(tmplPath, ImreadModes.Grayscale);
                Cv2.EqualizeHist(tmpl0, tmpl0);   // cân sáng template

                // --- Crop ROI quanh vị trí teach ---
                int roiX = Math.Max((int)(t.Cx - t.W / 2 - roiExpand), 0);
                int roiY = Math.Max((int)(t.Cy - t.H / 2 - roiExpand), 0);
                int roiW = Math.Min(t.W + 2 * roiExpand, imgTestGray.Width - roiX);
                int roiH = Math.Min(t.H + 2 * roiExpand, imgTestGray.Height - roiY);
                Rect roiRect = new Rect(roiX, roiY, roiW, roiH);
                Mat roiImg = new Mat(imgTestGray, roiRect);
                Cv2.EqualizeHist(roiImg, roiImg);

                double bestScore = -1.0;
                Point bestLoc = new Point();
                Size bestSize = tmpl0.Size();

                foreach (int angle in angles)
                {
                    Mat tmpl = (angle == 0) ? tmpl0 : RotateKeepSize(tmpl0, angle);
                    Mat result = new Mat();
                    Cv2.MatchTemplate(roiImg, tmpl, result, TemplateMatchModes.CCoeffNormed);
                    Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out Point maxLoc);

                    if (maxVal > bestScore)
                    {
                        bestScore = maxVal;
                        bestLoc = maxLoc;
                        bestSize = tmpl.Size();
                    }
                }

                if (bestScore < minCorr)
                {
                    Console.WriteLine($"⚠️  {t.Name} Corr thấp: {bestScore:F2} (bỏ qua)");
                    continue;
                }

                // --- Tính tọa độ mark tìm được trong test ---
                float cxTest = roiX + bestLoc.X + bestSize.Width / 2f;
                float cyTest = roiY + bestLoc.Y + bestSize.Height / 2f;

                teachPts.Add(new Point2f(t.Cx, t.Cy));
                testPts.Add(new Point2f(cxTest, cyTest));

                Cv2.Rectangle(imgTestColor,
                    new Rect((int)(cxTest - bestSize.Width / 2f), (int)(cyTest - bestSize.Height / 2f),
                             bestSize.Width, bestSize.Height),
                    Scalar.Lime, 2);
                Cv2.Circle(imgTestColor, (int)cxTest, (int)cyTest, 5, Scalar.Red, -1);

                Console.WriteLine($"✅ {t.Name}: Corr={bestScore:F3} Teach({t.Cx:F1},{t.Cy:F1}) → Test({cxTest:F1},{cyTest:F1})");
            }

            if (testPts.Count < 3)
            {
                Console.WriteLine("Không đủ điểm để align (cần ≥3)");
                return;
            }

            // --- Tính ma trận affine ổn định hơn ---
            Mat mask = new Mat();
            Mat A = Cv2.EstimateAffinePartial2D(InputArray.Create(testPts), InputArray.Create(teachPts), mask, RobustEstimationAlgorithms.RANSAC, 3.0, (ulong)0.99, 2000, 10);

            if (A.Empty())
            {
                Console.WriteLine("❌ Không tính được affine transform!");
                return;
            }

            // --- Kiểm tra RMS lỗi tái chiếu ---
            double rms = CalcReprojError(testPts, teachPts, A);
            Console.WriteLine($"RMS Error: {rms:F2} px");

            // --- Warp ảnh test về hệ teach ---
            Mat aligned = new Mat();
            Cv2.WarpAffine(imgTestColor, aligned, A, imgTestColor.Size(),
                InterpolationFlags.Linear, BorderTypes.Constant, Scalar.Black);

            Cv2.ImShow("Matched Points", imgTestColor);
            Cv2.ImShow("Aligned Result", aligned);
            Cv2.WaitKey();
        }

        // ==== Hàm xoay template ====
        private static Mat RotateKeepSize(Mat src, double angle)
        {
            Point2f center = new Point2f(src.Width / 2f, src.Height / 2f);
            Mat rotMat = Cv2.GetRotationMatrix2D(center, angle, 1.0);
            Mat dst = new Mat();
            Cv2.WarpAffine(src, dst, rotMat, new Size(src.Width, src.Height),
                InterpolationFlags.Linear, BorderTypes.Constant, new Scalar(0));
            return dst;
        }

        // ==== Hàm tính RMS error (Affine) ====
        private static double CalcReprojError(List<Point2f> testPts, List<Point2f> teachPts, Mat A)
        {
            double sum = 0;
            for (int i = 0; i < testPts.Count; i++)
            {
                Point2f src = testPts[i];
                Point2f dst = new Point2f(
                    (float)(A.At<double>(0, 0) * src.X + A.At<double>(0, 1) * src.Y + A.At<double>(0, 2)),
                    (float)(A.At<double>(1, 0) * src.X + A.At<double>(1, 1) * src.Y + A.At<double>(1, 2))
                );
                double dx = dst.X - teachPts[i].X;
                double dy = dst.Y - teachPts[i].Y;
                sum += dx * dx + dy * dy;
            }
            return Math.Sqrt(sum / testPts.Count);
        }

    }
}