using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class QRCoderController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string value)
        {
            //using (MemoryStream memoryStream = new MemoryStream())
            //{
            //    QRCodeGenerator createqRCode = new QRCodeGenerator();
            //    QRCodeGenerator.QRCode squareCode = createqRCode.CreateQrCode(value, QRCodeGenerator.ECCLevel.Q);
            //    using (Bitmap image = squareCode.GetGraphic(10))
            //    {
            //        image.Save(memoryStream, ImageFormat.Png);
            //        ViewBag.QRCodeImage = "data:image/png;base64," + Convert.ToBase64String(memoryStream.ToArray());
            //    }
            //}

            using (var memoryStream = new MemoryStream())
            {
                // QR kod verisini oluştur
                using (var qrGenerator = new QRCodeGenerator())
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(value ?? "", QRCodeGenerator.ECCLevel.Q);

                    // QRCode nesnesini bu şekilde oluştur
                    using (var qrCode = new QRCode(qrCodeData))
                    {
                        using (Bitmap qrImage = qrCode.GetGraphic(10))
                        {
                            qrImage.Save(memoryStream, ImageFormat.Png);
                            ViewBag.QRCodeImage = "data:image/png;base64," + Convert.ToBase64String(memoryStream.ToArray());
                        }
                    }
                }
            }

            return View();
        }
    }
}
