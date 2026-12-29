// Title: Add new XMP metadata entries
// Description: Add new XMP metadata entries, then save EPS without further modifications.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputImage = "data/sample.jpg";
        string intermediateEps = "temp.eps";
        string outputEps = "output.eps";

        // Convert image to EPS to ensure proper structure for XMP injection
        PsDocument.SaveImageAsEps(inputImage, intermediateEps, new PsSaveOptions());

        // Open the generated EPS, add XMP metadata, and save to a new file
        FileStream inStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read);
        try
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add custom XMP entries
            xmp.Add("xmp:CustomString", new XmpValue("Added via Aspose"));
            xmp.Add("xmp:CustomInt", new XmpValue(2023));

            using (FileStream outStream = new FileStream(outputEps, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }
        finally
        {
            inStream.Close();
        }

        Console.WriteLine($"Saved {outputEps}");
    }
}
