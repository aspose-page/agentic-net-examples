// Title: From a PS file
// Description: Create a PsDocument from a PS file, configure ImageSaveOptions, and export to TIFF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, tiff
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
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
        // Create a simple PostScript file
        string psContent = "%!PS-Adobe-3.0\nnewpath\n100 100 moveto\n200 200 lineto\nstroke\nshowpage\n";
        string inputPath = "sample.ps";
        File.WriteAllText(inputPath, psContent);

        // Open the PS file as a stream and create PsDocument
        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            // Configure image save options for TIFF
            ImageSaveOptions options = new ImageSaveOptions();
            options.ImageFormat = ImageFormat.Tiff;
            options.Resolution = 300f; // optional resolution

            // Convert each page to a TIFF byte array
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page as a separate TIFF file
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outputPath = $"output_page{i + 1}.tif";
                File.WriteAllBytes(outputPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
