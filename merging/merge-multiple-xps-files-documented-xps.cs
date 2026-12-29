// Title: Merge multiple XPS files using the documented XPS merge method
// Description: Merge multiple XPS files using the documented XPS merge method and save the combined XPS file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string doc1Path = "doc1.xps";
        string doc2Path = "doc2.xps";
        string mergedPath = "merged.xps";

        // Create first XPS document and save it
        var doc1 = new XpsDocument();
        doc1.Save(doc1Path);

        // Create second XPS document and save it
        var doc2 = new XpsDocument();
        doc2.Save(doc2Path);

        // Load the first document for merging
        var merger = new XpsDocument(doc1Path);

        // Files to merge with the first document
        string[] filesToMerge = new string[] { doc2Path };

        // Merge and save the combined XPS document
        merger.Merge(filesToMerge, mergedPath);

        Console.WriteLine($"Saved {mergedPath}");
    }
}
