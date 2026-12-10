// Title: Merge several XPS files
// Description: Merge several XPS files and save one XPS document without requesting a custom merge page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Prepare sample XPS files
        Directory.CreateDirectory("data");
        string[] inputFiles = { "data/first.xps", "data/second.xps", "data/third.xps" };
        foreach (string path in inputFiles)
        {
            XpsDocument doc = new XpsDocument();
            doc.AddPage(true);
            doc.Save(path);
        }

        // Load the first document
        XpsDocument baseDoc = new XpsDocument(inputFiles[0]);

        // Files to merge (excluding the first one)
        string[] filesToMerge = { inputFiles[1], inputFiles[2] };

        // Merge and save the result
        string outputPath = "merged.xps";
        baseDoc.Merge(filesToMerge, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
