// Title: From an EPS file
// Description: Create a PsDocument from an EPS file, set AdditionalFontsFolders, and save as PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (licensed)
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
        // Prepare a simple EPS file
        string epsPath = "sample.eps";
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath 0.5 setgray fill\nshowpage";
        File.WriteAllText(epsPath, epsContent);

        // Open EPS stream and create PsDocument
        using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            // Set up image save options for PNG and additional fonts folder
            ImageSaveOptions options = new ImageSaveOptions(true); // suppress errors
            options.ImageFormat = ImageFormat.Png;
            options.AdditionalFontsFolders = new string[] { "." };

            // Convert EPS pages to PNG byte arrays
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save the first page as PNG
            if (imagesBytes != null && imagesBytes.Length > 0)
            {
                string outputPath = "output.png";
                File.WriteAllBytes(outputPath, imagesBytes[0]);
                Console.WriteLine($"Saved {outputPath}");
            }
            else
            {
                Console.WriteLine("No images were generated.");
            }
        }
    }
}
