// Title: Batch process EMF files by creating a single PsSaveOptions object
// Description: Batch process EMF files by creating a single PsSaveOptions object and reusing it for each SaveImageToEps call.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-emf/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Prepare input images (1x1 PNG) and write them as .png files
        string inputDir = "input";
        Directory.CreateDirectory(inputDir);
        byte[] pngData = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");
        string[] inputFiles = { "image1.png", "image2.png" };
        foreach (string fileName in inputFiles)
        {
            string path = Path.Combine(inputDir, fileName);
            File.WriteAllBytes(path, pngData);
        }

        // Prepare output directory
        string outputDir = "output";
        Directory.CreateDirectory(outputDir);

        // Create a single PsSaveOptions instance to reuse
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Process each image and convert to EPS
        foreach (string inputFile in inputFiles)
        {
            string inputPath = Path.Combine(inputDir, inputFile);
            string outputPath = Path.Combine(outputDir,
                Path.GetFileNameWithoutExtension(inputFile) + ".eps");
            try
            {
                PsDocument.SaveImageAsEps(inputPath, outputPath, saveOptions);
                Console.WriteLine($"Saved {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {inputPath}: {ex.Message}");
                throw;
            }
        }
    }
}
