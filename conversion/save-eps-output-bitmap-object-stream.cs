// Title: Save EPS output using Bitmap object with stream after converting a PNG image
// Description: Save EPS output using Bitmap object with stream after converting a PNG image.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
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
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "output.eps";

        // Load PNG image into Bitmap
        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            // Prepare a memory stream to receive EPS data
            using (MemoryStream epsStream = new MemoryStream())
            {
                // Save the bitmap as EPS using default save options
                PsSaveOptions saveOptions = new PsSaveOptions();
                PsDocument.SaveImageAsEps(bitmap, epsStream, saveOptions);

                // Write the EPS data from the memory stream to a file
                File.WriteAllBytes(outputPath, epsStream.ToArray());
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
