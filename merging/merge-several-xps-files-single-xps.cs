// Title: Merge several XPS files into a single XPS document
// Description: Merge several XPS files into a single XPS document, providing an array of XPS file paths for merging.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Prepare sample XPS files
        string[] sourceFiles = { "doc1.xps", "doc2.xps", "doc3.xps" };
        foreach (string file in sourceFiles)
        {
            if (!File.Exists(file))
            {
                var doc = new XpsDocument();
                doc.Save(file);
            }
        }

        // Load the first document
        var mainDoc = new XpsDocument(sourceFiles[0]);

        // Files to merge (excluding the first one)
        string[] filesToMerge = { sourceFiles[1], sourceFiles[2] };

        // Merge into a new XPS file
        string outputPath = "merged.xps";
        mainDoc.Merge(filesToMerge, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
