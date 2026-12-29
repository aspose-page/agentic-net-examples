// Title: Load the first local XPS file
// Description: Load the first local XPS file, merge one additional XPS file, and save the combined XPS document.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/net/merge/xps/
// Source: https://docs.aspose.com/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string input1 = "input1.xps";
        string input2 = "input2.xps";
        string output = "merged.xps";

        // Create first XPS file
        var doc1 = new XpsDocument();
        var canvas1 = doc1.AddCanvas();
        var rect1 = doc1.Utils.CreateRectangle(new RectangleF(0, 0, 200, 100));
        canvas1.AddPath(rect1);
        doc1.Save(input1);

        // Create second XPS file
        var doc2 = new XpsDocument();
        var canvas2 = doc2.AddCanvas();
        var rect2 = doc2.Utils.CreateRectangle(new RectangleF(50, 50, 200, 100));
        canvas2.AddPath(rect2);
        doc2.Save(input2);

        // Load the first XPS document
        var mainDoc = new XpsDocument(input1);

        // Merge the second XPS file into the first and save the result
        string[] filesToMerge = new string[] { input2 };
        mainDoc.Merge(filesToMerge, output);

        Console.WriteLine($"Saved {output}");
    }
}
