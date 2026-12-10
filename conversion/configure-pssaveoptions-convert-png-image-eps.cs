// Title: Configure PsSaveOptions
// Description: Configure PsSaveOptions and convert a PNG image to EPS, saving result to a FileStream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Paths for input PNG and output EPS
        string inputPath = "input.png";
        string outputPath = "output.eps";

        // Create a minimal PNG image (1x1 pixel) if it does not exist
        if (!File.Exists(inputPath))
        {
            byte[] pngBytes = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/5+BAQAE/wJ/6V6ZAAAAAElFTkSuQmCC");
            File.WriteAllBytes(inputPath, pngBytes);
        }

        // Configure PsSaveOptions
        PsSaveOptions options = new PsSaveOptions();
        options.Transparent = true; // example setting

        // Convert PNG to EPS and save to a FileStream
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsDocument.SaveImageAsEps(inputStream, outputStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
