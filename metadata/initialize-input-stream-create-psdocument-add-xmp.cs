// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, add XMP properties, write to stream, then modify array items and rewrite EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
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
        // Paths
        string dataDir = "data";
        string inputImagePath = Path.Combine(dataDir, "sample.tif");
        string tempEpsPath = "temp_input.eps";
        string outputEpsPath1 = "output1.eps";
        string outputEpsPath2 = "output2.eps";

        // Convert image to EPS (initial file)
        PsDocument.SaveImageAsEps(inputImagePath, tempEpsPath, new PsSaveOptions());

        // First pass: add XMP properties and array items
        using (FileStream inStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add simple properties
            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:String1", new XmpValue("Hello World"));

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("Title1"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("Creator1"));

            // Save EPS with added metadata
            using (FileStream outStream = new FileStream(outputEpsPath1, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
        }

        // Second pass: modify array items and rewrite EPS
        using (FileStream inStream2 = new FileStream(outputEpsPath1, FileMode.Open, FileAccess.Read))
        {
            PsDocument document2 = new PsDocument(inStream2);
            XmpMetadata xmp2 = document2.GetXmpMetadata();

            // Modify existing array items
            xmp2.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp2.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save modified EPS
            using (FileStream outStream2 = new FileStream(outputEpsPath2, FileMode.Create, FileAccess.Write))
            {
                document2.Save(outStream2);
            }
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputEpsPath2)}");
    }
}
