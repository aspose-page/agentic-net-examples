// Title: Resize EPS using SizeF defined in inches
// Description: Resize EPS using SizeF defined in inches, then close the output stream after saving the file.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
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

        // Define new size in inches
        SizeF newSizeInInches = new SizeF(4f, 3f);

        // Resize and save to output stream, then close the stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.ResizeEps(outStream, newSizeInInches, Units.Inches);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
