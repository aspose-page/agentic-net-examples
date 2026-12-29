// Title: Load the first local XPS file
// Description: Load the first local XPS file, merge two additional XPS files, and save the combined XPS document.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/net/merge/xps/
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/working-with-xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string input1 = "input1.xps";
        string input2 = "input2.xps";
        string input3 = "input3.xps";
        string output = "merged.xps";

        // Create simple XPS files if they do not exist
        CreateEmptyXps(input1);
        CreateEmptyXps(input2);
        CreateEmptyXps(input3);

        // Load the first XPS document
        XpsDocument document = new XpsDocument(input1);

        // Merge the additional XPS files and save the result
        string[] filesToMerge = new string[] { input2, input3 };
        document.Merge(filesToMerge, output);

        Console.WriteLine($"Merged XPS saved to {output}");
    }

    static void CreateEmptyXps(string path)
    {
        if (File.Exists(path))
            return;

        XpsDocument doc = new XpsDocument();
        doc.Save(path);
    }
}
