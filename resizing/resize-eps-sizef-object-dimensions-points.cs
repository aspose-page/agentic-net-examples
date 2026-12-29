// Title: Resize EPS using SizeF object with dimensions in points
// Description: Resize EPS using SizeF object with dimensions in points, then write resized EPS to a new file stream.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "resized.eps";

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Define new size in points
        SizeF newSize = new SizeF(300f, 200f);

        // Resize and write to a new file stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.ResizeEps(outStream, newSize, Units.Points);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
