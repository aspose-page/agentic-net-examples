// Title: Translate a transparent image using the cross-platform drawing backend matrix
// Description: Create a PS document, translate a transparent image using the cross-platform drawing backend matrix, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, image, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "output.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();

            PsDocument document = new PsDocument(outPsStream, options, false);
            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap("data/sample.transparent.png"))
            {
                Matrix matrix = new Matrix();
                matrix.Translate(100f, 50f);
                document.DrawTransparentImage(image, matrix, 255);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
