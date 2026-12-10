// Title: Load a fully transparent bitmap using System
// Description: Load a fully transparent bitmap using System.Drawing.Bitmap, add it to a PS document, and save with default options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Base64-encoded 1x1 fully transparent PNG
        const string transparentPngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";
        byte[] pngBytes = Convert.FromBase64String(transparentPngBase64);

        // Write the PNG to a temporary file
        string tempPngPath = Path.Combine(Path.GetTempPath(), "transparent.png");
        File.WriteAllBytes(tempPngPath, pngBytes);

        // Create default save options
        PsSaveOptions options = new PsSaveOptions();

        // Convert the PNG to a PostScript document
        PsDocument.SaveImageAsEps(tempPngPath, outputPath, options);

        // Clean up temporary file
        if (File.Exists(tempPngPath))
        {
            File.Delete(tempPngPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
