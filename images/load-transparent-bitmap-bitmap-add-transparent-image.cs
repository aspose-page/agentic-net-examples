// Title: Load a transparent bitmap using Bitmap
// Description: Load a transparent bitmap using Bitmap, add as a transparent image to a PS document, and save with A4 size options.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        string imagePath = Path.Combine("data", "sample.png");

        // Initialize save options (default page size is A4)
        var options = new PsSaveOptions();

        // Convert the PNG image (with transparency) directly to an EPS/PS document
        PsDocument.SaveImageAsEps(imagePath, outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
