using QRCoder;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.BLL.Services.Implementation
{
    public class QRCodeService
    {
        public byte[] GenerateQRCode(string text)
        {
            using var generator = new QRCodeGenerator();

            using var data = generator.CreateQrCode(
                text,
                QRCodeGenerator.ECCLevel.Q);

            using var qrCode = new PngByteQRCode(data);

            return qrCode.GetGraphic(10);
        }
    }
}
