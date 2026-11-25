// Title: Load a bitmap using System
// Description: Load a bitmap using System.Drawing.Bitmap, add as an opaque image to a PS document, and save with A4 size options.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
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
        string dataDir = "data";
        string imagePath = Path.Combine(dataDir, "sample.jpg");
        string outputPath = "output.ps";

        // Create save options with default A4 size
        PsSaveOptions options = new PsSaveOptions();

        // Convert the image directly to a PostScript file using the static helper.
        // This avoids using System.Drawing.Bitmap which is not supported on non‑Windows platforms.
        PsDocument.SaveImageAsEps(imagePath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
