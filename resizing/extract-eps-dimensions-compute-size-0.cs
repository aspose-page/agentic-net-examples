// Title: Extract EPS dimensions
// Description: Extract EPS dimensions, compute new size as 0.75 of original in inches, apply SizeF, and save file.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-20-1-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string inputPath = Path.Combine(dataDir, "input.eps");
        string outputPath = "output_resized.eps";

        // Write a simple EPS file with a bounding box
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 300 200\n%%EndComments\nnewpath\n0 0 moveto\n300 0 lineto\n300 200 lineto\n0 200 lineto\nclosepath\nstroke\nshowpage\n";
        File.WriteAllText(inputPath, epsContent);

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original size (in points)
        Size originalSize = document.ExtractEpsSize();

        // Convert to inches (1 point = 1/72 inch)
        float widthInches = originalSize.Width / 72f;
        float heightInches = originalSize.Height / 72f;

        // Compute new size as 0.75 of original
        SizeF newSizeInches = new SizeF(widthInches * 0.75f, heightInches * 0.75f);

        // Resize EPS and save to output path using inches as units
        document.ResizeEps(outputPath, newSizeInches, Units.Inches);

        Console.WriteLine($"Saved {outputPath}");
    }
}
