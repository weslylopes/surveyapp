using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Text;
using System.Threading.Tasks;
using MessagingToolkit.QRCode.Codec;
using MessagingToolkit.QRCode.Codec.Data;
namespace Servidor.BO
{
    public class TratarFotos
    {

        public static string resizeImageAndSave(string imagePath, int largura, int altura, string prefixo)
        {
            System.Drawing.Image fullSizeImg = System.Drawing.Image.FromFile(imagePath);
            var thumbnailImg = new Bitmap(largura, altura);
            var thumbGraph = Graphics.FromImage(thumbnailImg);
            thumbGraph.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            thumbGraph.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            thumbGraph.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            var imageRectangle = new Rectangle(0, 0, largura, altura);
            thumbGraph.DrawImage(fullSizeImg, imageRectangle);
            string targetPath = imagePath.Replace(Path.GetFileNameWithoutExtension(imagePath), Path.GetFileNameWithoutExtension(imagePath) + prefixo);
            thumbnailImg.Save(targetPath, System.Drawing.Imaging.ImageFormat.Jpeg);
            thumbnailImg.Dispose();
            return targetPath;
        }

        public static string resizeImageAndSaveCaminho(string imagePath, int largura, int altura, string trocar, string este)
        {
            System.Drawing.Image fullSizeImg = System.Drawing.Image.FromFile(imagePath);
            var thumbnailImg = new Bitmap(largura, altura);
            var thumbGraph = Graphics.FromImage(thumbnailImg);
            thumbGraph.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            thumbGraph.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            thumbGraph.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            var imageRectangle = new Rectangle(0, 0, largura, altura);
            thumbGraph.DrawImage(fullSizeImg, imageRectangle);

            string targetPath = imagePath.Replace(Path.GetDirectoryName(imagePath), Path.GetDirectoryName(imagePath));
            //string targetPath = Path.GetDirectoryName(imagePath) + caminho + Path.GetFileName(imagePath);
            targetPath = targetPath.Replace(trocar, este);
            thumbnailImg.Save(targetPath, System.Drawing.Imaging.ImageFormat.Jpeg);
            thumbnailImg.Dispose();
            return targetPath;
        }

        public static string teste(string origem, int largura, int altura, string SalveComo)
        {
            System.Drawing.Image fullSizeImg = System.Drawing.Image.FromFile(origem);
            var thumbnailImg = new Bitmap(largura, altura);
            var thumbGraph = Graphics.FromImage(thumbnailImg);
            thumbGraph.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            thumbGraph.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            thumbGraph.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            var imageRectangle = new Rectangle(0, 0, largura, altura);
            thumbGraph.DrawImage(fullSizeImg, imageRectangle);

            string targetPath = Path.GetDirectoryName(SalveComo) + Path.GetDirectoryName(origem);
            //string targetPath = Path.GetDirectoryName(imagePath) + caminho + Path.GetFileName(imagePath);
            thumbnailImg.Save(targetPath, System.Drawing.Imaging.ImageFormat.Jpeg);
            thumbnailImg.Dispose();
            return targetPath;
        }

        public string ImageToBase64(Image image, System.Drawing.Imaging.ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                image.Save(ms, format);
                byte[] imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }

        public Bitmap GerarQRCode(int width, int height, string text)
        {
            try
            {
                QRCodeEncoder qe = new QRCodeEncoder();

                Bitmap img = qe.Encode(text);

                return img;

                //BarcodeWriter bw = new BarcodeWriter();
                //var encOptions = new ZXing.Common.EncodingOptions() { Width = width, Height = height, Margin = 0 };
                //bw.Options = encOptions;
                //bw.Format = ZXing.BarcodeFormat.QR_CODE;
                //var resultado = new Bitmap(bw.Write(text));
                //return resultado;

                //BarcodeWriter writer = new BarcodeWriter();
                //writer.Format = BarcodeFormat.QR_CODE;
                //writer.Options = new EncodingOptions()
                //{
                //    Width = imgQrCode.Width,
                //    Height = imgQrCode.Height,
                //    Margin = 2
                //};

                //imgQrCode.Image = new Bitmap(writer.Write(txtMensagem.Text));


            }
            catch
            {
                throw;
            }
        }

    }
}
