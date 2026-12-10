// Title: Merge XPS files from a path array into one XPS output file
// Description: Merge XPS files from a path array into one XPS output file, retaining the source page dimensions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string[] inputFiles = { "doc1.xps", "doc2.xps", "doc3.xps" };

        // Create simple XPS files if they do not exist
        foreach (var path in inputFiles)
        {
            if (!File.Exists(path))
            {
                var doc = new XpsDocument();
                doc.Save(path);
            }
        }

        // Load the first document
        var mainDoc = new XpsDocument(inputFiles[0]);

        // Files to merge (excluding the first one)
        string[] filesToMerge = { inputFiles[1], inputFiles[2] };

        string outputPath = "merged.xps";

        // Merge and save the result
        mainDoc.Merge(filesToMerge, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
