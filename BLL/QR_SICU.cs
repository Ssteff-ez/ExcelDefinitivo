using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using ZXing;

namespace BotSicu
{
    public static class QR_SICU
    {
        public static byte[] GenerarQR(string datos)
        {
            var barcodeWriter = new BarcodeWriter();
            barcodeWriter.Format = BarcodeFormat.QR_CODE;
            barcodeWriter.Options.Width = 400;
            barcodeWriter.Options.Height = 400;
            barcodeWriter.Options.Margin = 2;

            var barcodeBitmap = barcodeWriter.Write(datos);

            // Convertir Bitmap a byte[] para enviarlo por Telegram
            using (var stream = new MemoryStream())
            {
                barcodeBitmap.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }
    }
}