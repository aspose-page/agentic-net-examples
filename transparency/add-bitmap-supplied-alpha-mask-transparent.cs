// Title: Add a bitmap with a supplied alpha mask using the transparent-image drawing operation
// Description: Create a PS document, add a bitmap with a supplied alpha mask using the transparent-image drawing operation, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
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
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        string imagePath = Path.Combine("data", "sample.transparent.png");

        PsSaveOptions options = new PsSaveOptions();
        options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(200, 200, 200);

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            document.Translate(20, 100);

            using (Bitmap image = new Bitmap(imagePath))
            {
                Matrix transform = new Matrix(1, 0, 0, 1, 350, 0);
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
