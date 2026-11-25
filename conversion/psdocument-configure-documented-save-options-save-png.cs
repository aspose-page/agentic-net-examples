// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save PNG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare a simple PostScript file
        string psPath = "sample.ps";
        string psContent = "%!PS-Adobe-3.0\n/Helvetica findfont 24 scalefont setfont\n100 500 moveto (Hello Aspose.Page) show\nshowpage";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        PsDocument document = new PsDocument(psPath);

        // Configure image save options for PNG
        ImageSaveOptions options = new ImageSaveOptions();
        options.ImageFormat = ImageFormat.Png; // Aspose.Page.Drawing.Imaging.ImageFormat

        // Save pages as PNG byte arrays
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        // Write each page to a PNG file
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outPath = $"output_page{i}.png";
            File.WriteAllBytes(outPath, imagesBytes[i]);
            Console.WriteLine($"Saved {outPath}");
        }
    }
}
