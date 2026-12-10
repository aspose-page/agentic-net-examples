// Title: Translate a transparent image using the cross-platform drawing backend matrix
// Description: Create a PS document, translate a transparent image using the cross-platform drawing backend matrix, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using AsposeColor = Aspose.Page.Drawing.Color;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.BackgroundColor = AsposeColor.FromArgb(255, 255, 255);

            PsDocument document = new PsDocument(outStream, options, false);

            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap("data/sample.png"))
            {
                Matrix transform = new Matrix();
                transform.Translate(100f, 50f);
                document.DrawTransparentImage(image, transform, 255);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();

            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
