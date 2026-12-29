// Title: Generate a Bitmap from a GIF source
// Description: Generate a Bitmap from a GIF source and produce EPS file using custom PsSaveOptions and an output stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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
        string inputPath = Path.Combine("data", "sample.gif");
        string outputPath = "output.eps";

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.SaveFormat = PsSaveFormat.EPS;

            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsDocument document = new PsDocument(outStream, options, false);

                document.WriteGraphicsSave();

                Matrix transform = new Matrix();
                document.DrawImage(bitmap, transform, Color.Empty);

                document.WriteGraphicsRestore();

                document.ClosePage();
                document.Save();
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
