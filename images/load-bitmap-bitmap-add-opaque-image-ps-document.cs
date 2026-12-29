// Title: Load a bitmap using Bitmap
// Description: Load a bitmap using Bitmap, add as an opaque image to a PS document, and save to a memory stream.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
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
        using (Bitmap bitmap = new Bitmap(imagePath))
        using (MemoryStream memoryStream = new MemoryStream())
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument document = new PsDocument(memoryStream, saveOptions);

            document.WriteGraphicsSave();

            Matrix transform = new Matrix();
            transform.Translate(0, 0);
            document.DrawImage(bitmap, transform, Color.Empty);

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();

            string outputPath = "output.ps";
            File.WriteAllBytes(outputPath, memoryStream.ToArray());
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
