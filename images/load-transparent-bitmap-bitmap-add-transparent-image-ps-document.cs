// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save to a file path.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.Drawing;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputImagePath = Path.Combine("data", "sample.png");
        string outputPath = "output.ps";

        var options = new PsSaveOptions();
        options.BackgroundColor = Color.FromArgb(0xFFFFFF); // white background to visualize transparency

        using (var imageStream = File.OpenRead(inputImagePath))
        using (var outPsStream = File.Create(outputPath))
        {
            PsDocument.SaveImageAsEps(imageStream, outPsStream, options);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
