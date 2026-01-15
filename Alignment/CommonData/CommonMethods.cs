using OpenCvSharp.Extensions;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alignment
{
    public static class CommonMethods
    {
        public static Bitmap ToBitmap(this Mat mat)
        {
            if (mat == null) return null;
            return BitmapConverter.ToBitmap(mat);
        }

        public static Mat ToMat(this Bitmap bitmap)
        {
            if (bitmap == null) return null;

            if (bitmap.PixelFormat != PixelFormat.Format24bppRgb)
            {
                var bm = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(bm))
                {
                    g.DrawImage(bitmap, new Rectangle(0, 0, bm.Width, bm.Height));
                    return BitmapConverter.ToMat(bm);
                }
            }
            else
            {
                return BitmapConverter.ToMat(bitmap);
            }
        }
    }
}
