// Title: Load the first XPS file
// Description: Load the first XPS file, merge additional XPS files while retaining their source page dimensions, and save XPS output.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-6-release-notes/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        try
        {
            string firstXps = Path.Combine("data", "sample.xps");
            string[] filesToMerge = { Path.Combine("data", "sample.alt.xps") };
            string outputXps = "merged.xps";

            XpsDocument document = new XpsDocument(firstXps);
            document.Merge(filesToMerge, outputXps);

            Console.WriteLine($"Saved {outputXps}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
