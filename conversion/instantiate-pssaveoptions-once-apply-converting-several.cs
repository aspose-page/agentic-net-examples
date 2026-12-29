// Title: Instantiate PsSaveOptions once
// Description: Instantiate PsSaveOptions once and apply it while converting several GIF files to EPS using stream overloads.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Minimal 1x1 pixel GIF (transparent)
        byte[] gifData = Convert.FromBase64String("R0lGODdhAQABAIAAAAUEBAAAACwAAAAAAQABAAACAkQBADs=");

        string[] inputFiles = { "image1.gif", "image2.gif" };
        for (int i = 0; i < inputFiles.Length; i++)
        {
            File.WriteAllBytes(inputFiles[i], gifData);
        }

        // Create a single PsSaveOptions instance to reuse
        PsSaveOptions saveOptions = new PsSaveOptions();
        saveOptions.Transparent = true;

        for (int i = 0; i < inputFiles.Length; i++)
        {
            string inputPath = inputFiles[i];
            string outputPath = Path.ChangeExtension(inputPath, ".eps");

            using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                PsDocument.SaveImageAsEps(inputStream, outputStream, saveOptions);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
