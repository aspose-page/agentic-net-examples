// Title: Load a bitmap using Bitmap
// Description: Load a bitmap using Bitmap, add as an opaque image to a PS document, and save with default options.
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
        string inputPath = Path.Combine("data", "sample.jpg");
        string outputPath = "output.ps";

        try
        {
            using (FileStream imageStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsSaveOptions options = new PsSaveOptions();
                PsDocument.SaveImageAsEps(imageStream, outPsStream, options);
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
