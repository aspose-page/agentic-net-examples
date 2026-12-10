// Title: Load the first XPS file
// Description: Load the first XPS file, merge additional XPS files while retaining their source page dimensions, and save XPS output.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Prepare file paths
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        string firstPath = Path.Combine(dataDir, "first.xps");
        string secondPath = Path.Combine(dataDir, "second.xps");
        string thirdPath = Path.Combine(dataDir, "third.xps");
        string outputPath = "merged_output.xps";

        // Create simple XPS files if they do not exist
        if (!File.Exists(firstPath))
        {
            var doc = new XpsDocument();
            doc.Save(firstPath);
        }
        if (!File.Exists(secondPath))
        {
            var doc = new XpsDocument();
            doc.Save(secondPath);
        }
        if (!File.Exists(thirdPath))
        {
            var doc = new XpsDocument();
            doc.Save(thirdPath);
        }

        // Load the first XPS document
        var mainDoc = new XpsDocument(firstPath);

        // Files to merge with the first document
        string[] filesToMerge = new string[] { secondPath, thirdPath };

        // Merge and save the result as XPS
        mainDoc.Merge(filesToMerge, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
