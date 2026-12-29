// Title: Iterate over a folder of EPS files
// Description: Iterate over a folder of EPS files, load each with PsDocument, and batch convert to JPG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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
        string inputFolder = "data";
        string outputFolder = "."; // current directory

        string[] epsFiles = Directory.GetFiles(inputFolder, "*.eps");
        foreach (string epsPath in epsFiles)
        {
            // Load EPS document
            PsDocument document = new PsDocument(epsPath);

            // Set image save options for JPEG
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

            // Determine output file name
            string baseName = Path.GetFileNameWithoutExtension(epsPath);
            string outputFileName = baseName + ".jpg";
            string outputPath = Path.Combine(outputFolder, outputFileName);

            // Save as JPEG
            document.SaveAsImage(options, outputFolder, outputFileName);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
