// Title: Specify the output image width
// Description: Load a PS file, specify the output image width and height through image save options, and save TIFF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.ps";
        string outputPath = "output.tiff";

        // Load the PostScript document
        PsDocument document = new PsDocument(inputPath);

        // Desired image dimensions
        int width = 800;
        int height = 600;

        // Configure image save options for TIFF output
        var saveOptions = new ImageSaveOptions(
            new Aspose.Page.Drawing.Size(width, height),
            ImageFormat.Tiff);

        // Convert the PS document to image bytes
        byte[][] images = document.SaveAsImagesBytes(saveOptions);

        // Write the first page image to the output file
        if (images != null && images.Length > 0)
        {
            File.WriteAllBytes(outputPath, images[0]);
            Console.WriteLine($"Saved {outputPath}");
        }
        else
        {
            Console.WriteLine("No image data generated.");
        }
    }
}
