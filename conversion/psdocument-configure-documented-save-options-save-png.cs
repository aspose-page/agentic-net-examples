// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save PNG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Input PostScript file
        string inputPath = "data/sample.ps";

        // Load the PS document
        PsDocument document = new PsDocument(inputPath);

        // Configure image save options for PNG output
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
        options.SupressErrors = true;

        // Save the PS document as PNG images and get the image bytes
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        // Write each page image to a PNG file
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outputPath = $"output_page{i}.png";
            File.WriteAllBytes(outputPath, imagesBytes[i]);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
