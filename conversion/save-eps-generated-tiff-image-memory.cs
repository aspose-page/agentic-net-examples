// Title: Save EPS generated from a TIFF image to a memory stream for further processing
// Description: Save EPS generated from a TIFF image to a memory stream for further processing.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.tif");
        string outputPath = Path.Combine("output", "sample.eps");

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        using (Bitmap bitmap = new Bitmap(inputPath))
        using (MemoryStream epsStream = new MemoryStream())
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument.SaveImageAsEps(bitmap, epsStream, saveOptions);
            epsStream.Position = 0;

            using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                epsStream.CopyTo(file);
            }
        }
    }
}
