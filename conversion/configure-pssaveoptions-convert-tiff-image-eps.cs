// Title: Configure PsSaveOptions
// Description: Configure PsSaveOptions and convert a TIFF image to EPS, saving via Bitmap and stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, tiff, convert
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
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input TIFF image path
        string inputPath = Path.Combine("data", "sample.tif");
        // Output EPS paths
        string outputPathBitmap = "output_from_bitmap.eps";
        string outputPathStream = "output_from_stream.eps";

        // Load the TIFF image into a Bitmap
        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            // Configure PsSaveOptions
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(600, 800);
            options.BackgroundColor = Aspose.Page.Drawing.Color.White;
            options.Transparent = false;
            options.EmbedFonts = true;

            // Save EPS using Bitmap and file path
            PsDocument.SaveImageAsEps(bitmap, outputPathBitmap, options);
            Console.WriteLine($"Saved {outputPathBitmap}");

            // Save EPS using Bitmap and a memory stream
            using (MemoryStream ms = new MemoryStream())
            {
                PsDocument.SaveImageAsEps(bitmap, ms, options);
                // Write stream content to file
                File.WriteAllBytes(outputPathStream, ms.ToArray());
                Console.WriteLine($"Saved {outputPathStream}");
            }
        }
    }
}
