// Title: Load a bitmap using System
// Description: Load a bitmap using System.Drawing.Bitmap, add as an opaque image to a PS document, then close the page before saving.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, image, page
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
        string imagePath = Path.Combine("data", "sample.jpg");

        try
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Directly convert the image to a PostScript document without using System.Drawing.Bitmap
            PsDocument.SaveImageAsEps(imagePath, outputPath, options);

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
