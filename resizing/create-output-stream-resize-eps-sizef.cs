// Title: Create an output stream
// Description: Create an output stream, resize EPS using SizeF in inches, and write resized EPS into the stream.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input EPS file path (provided in the data folder)
        string inputPath = Path.Combine("data", "sample.eps");
        // Desired size in inches
        SizeF newSizeInInches = new SizeF(2.0f, 2.0f); // 2 inches width and height

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Create an output memory stream
        using (MemoryStream outputStream = new MemoryStream())
        {
            // Resize the EPS and write to the memory stream
            document.ResizeEps(outputStream, newSizeInInches, Units.Inches);

            // Ensure the stream is ready for reading
            outputStream.Position = 0;

            // Optionally save the resized EPS to a file for verification
            string outputPath = "resized.eps";
            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                outputStream.CopyTo(fileStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
