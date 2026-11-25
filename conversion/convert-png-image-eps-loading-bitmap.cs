// Title: Convert a PNG image to EPS by loading from a Bitmap object
// Description: Convert a PNG image to EPS by loading from a Bitmap object and saving to a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        const string inputPath = "input.png";
        const string outputPath = "output.eps";

        // Create a simple 1x1 PNG image if it does not exist
        if (!File.Exists(inputPath))
        {
            byte[] pngBytes = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");
            File.WriteAllBytes(inputPath, pngBytes);
        }

        try
        {
            using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (MemoryStream epsStream = new MemoryStream())
            {
                PsSaveOptions saveOptions = new PsSaveOptions();
                PsDocument.SaveImageAsEps(inputStream, epsStream, saveOptions);

                // Write the EPS data from the memory stream to a file
                File.WriteAllBytes(outputPath, epsStream.ToArray());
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
