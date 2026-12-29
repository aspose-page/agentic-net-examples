// Title: Merge XPS files from a path array into one XPS output file
// Description: Merge XPS files from a path array into one XPS output file, retaining the source page dimensions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Input XPS files
        string[] inputs = { "data/sample.xps", "data/sample.alt.xps" };

        // Load the first XPS document
        XpsDocument document = new XpsDocument(inputs[0]);

        // Files to merge with the first document
        string[] filesToMerge = { inputs[1] };

        // Output merged XPS file
        string outputPath = "merged.xps";

        // Perform merge
        document.Merge(filesToMerge, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
