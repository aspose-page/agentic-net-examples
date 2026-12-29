// Title: From scratch with EPS save options
// Description: Create an EPS document from scratch with EPS save options and save the single-page EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        // Create EPS save options and set format to EPS
        PsSaveOptions options = new PsSaveOptions();
        options.SaveFormat = PsSaveFormat.EPS;
        options.PageSize = new Size(500, 500); // width and height in points

        // Create a new EPS document with the specified output path and options
        PsDocument document = new PsDocument(outputPath, options);

        // Open a single page with desired size (e.g., 500x500 points)
        document.OpenPage(500f, 500f);

        // Close the page
        document.ClosePage();

        // Save the EPS document
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
