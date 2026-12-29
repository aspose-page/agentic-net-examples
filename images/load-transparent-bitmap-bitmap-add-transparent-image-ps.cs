// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save to a memory stream.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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
        string imagePath = Path.Combine("data", "sample.transparent.png");
        string outputPath = "output.ps";

        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            PsSaveOptions saveOptions = new PsSaveOptions();

            using (MemoryStream memoryStream = new MemoryStream())
            {
                PsDocument document = new PsDocument(memoryStream, saveOptions);
                document.WriteGraphicsSave();

                Matrix transform = new Matrix(1, 0, 0, 1, 100, 100);
                document.DrawTransparentImage(bitmap, transform, 255);

                document.WriteGraphicsRestore();
                document.ClosePage();
                document.Save();

                File.WriteAllBytes(outputPath, memoryStream.ToArray());
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
