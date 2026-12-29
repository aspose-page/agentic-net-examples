// Title: Load a bitmap using System
// Description: Load a bitmap using System.Drawing.Bitmap, add as an opaque image to a PS document, and save to a memory stream.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string imagePath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.ps";

        using (MemoryStream outPsStream = new MemoryStream())
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options);

            document.WriteGraphicsSave();
            document.Translate(0, 0);

            using (Bitmap image = new Bitmap(imagePath))
            {
                Matrix transform = new Matrix(); // identity matrix
                document.DrawImage(image, transform, Color.Empty);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();

            File.WriteAllBytes(outputPath, outPsStream.ToArray());
        }
    }
}
