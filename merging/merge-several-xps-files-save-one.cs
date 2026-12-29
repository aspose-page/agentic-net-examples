// Title: Merge several XPS files
// Description: Merge several XPS files and save one XPS document without requesting a custom merge page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string firstFile = "data/sample.xps";
        string[] filesToMerge = { "data/sample.alt.xps" };
        string outputFile = "merged.xps";

        XpsDocument document = new XpsDocument(firstFile);
        document.Merge(filesToMerge, outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
