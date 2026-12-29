// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, enable ConvertFontsToTTF in save options, and save PNG output using PngSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        // Create a simple XPS file to work with
        string inputPath = "input.xps";
        var doc = new XpsDocument();
        doc.AddPage(); // add a default empty page
        doc.Save(inputPath);

        // Load the XPS document from file
        using (Stream xpsStream = File.OpenRead(inputPath))
        {
            var loadedDoc = new XpsDocument(xpsStream, new XpsLoadOptions());

            // Configure PNG save options with ConvertFontsToTTF enabled
            var pngOptions = new PngSaveOptions
            {
                ConvertFontsToTTF = true
            };

            // Save the XPS document as PNG images and get the byte arrays
            byte[][][] images = loadedDoc.SaveAsImageBytes(pngOptions);

            // Write each resulting PNG byte array to a file
            for (int i = 0; i < images.Length; i++)
            {
                for (int j = 0; j < images[i].Length; j++)
                {
                    string outFile = $"output_{i + 1}_{j + 1}.png";
                    File.WriteAllBytes(outFile, images[i][j]);
                    Console.WriteLine($"Saved {outFile}");
                }
            }
        }
    }
}
