// Title: Create a Bitmap from a PNG file
// Description: Create a Bitmap from a PNG file, convert to EPS, and store the EPS using a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.png");
        string outputPath = "output.eps";

        try
        {
            // Load PNG into Bitmap
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                // Prepare save options
                PsSaveOptions saveOptions = new PsSaveOptions();

                // Save to EPS using a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    PsDocument.SaveImageAsEps(bitmap, ms, saveOptions);
                    // Write the EPS data from memory stream to a file
                    File.WriteAllBytes(outputPath, ms.ToArray());
                }
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
