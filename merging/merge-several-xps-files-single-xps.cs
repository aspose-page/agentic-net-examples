// Title: Merge several XPS files into a single XPS document
// Description: Merge several XPS files into a single XPS document, providing an array of XPS file paths for merging.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string firstInput = "data/sample.xps";
        string[] additionalInputs = { "data/sample.alt.xps" };
        string outputPath = "merged.xps";

        XpsDocument document = new XpsDocument(firstInput);
        document.Merge(additionalInputs, outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
