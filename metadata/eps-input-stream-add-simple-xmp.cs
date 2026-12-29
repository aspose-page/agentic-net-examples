// Title: From EPS input stream
// Description: Create PsDocument from EPS input stream, add simple XMP properties, then change array items, and save EPS.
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
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Paths
        string inputImagePath = "data/sample.jpg";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output.eps";

        // Create a temporary EPS from an existing image
        PsDocument.SaveImageAsEps(inputImagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for editing
        FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            // Obtain XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add simple properties
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(111.11));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            // Add array items (ensure arrays exist)
            xmp.AddArrayItem("dc:title", new XmpValue("OriginalTitle"));
            xmp.AddArrayItem("dc:creator", new XmpValue("OriginalCreator"));

            // Change array items at index 0
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save the modified EPS
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
