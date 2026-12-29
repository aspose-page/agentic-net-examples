// Title: Merge the additional files from a path array
// Description: Load an XPS file, merge the additional files from a path array, and save the merged XPS document.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Prepare sample XPS files
        CreateEmptyXps("base.xps");
        CreateEmptyXps("add1.xps");
        CreateEmptyXps("add2.xps");

        // Load the base XPS document
        XpsDocument document = new XpsDocument("base.xps");

        // Files to merge with the base document
        string[] filesToMerge = new[] { "add1.xps", "add2.xps" };

        // Merge and save the result
        string outputPath = "merged.xps";
        document.Merge(filesToMerge, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }

    static void CreateEmptyXps(string path)
    {
        if (File.Exists(path))
            return;

        XpsDocument doc = new XpsDocument();
        doc.Save(path);
    }
}
