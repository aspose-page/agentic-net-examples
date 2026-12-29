// Title: Initialize input
// Description: Initialize input and output streams, add new XMP entries, modify values, and save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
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
        string imagePath = "data/sample.png";
        string tempEpsPath = "temp.eps";
        string outputEpsPath = "output.eps";

        // Convert image to EPS (creates a proper EPS structure)
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the generated EPS for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get (or create) XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add new entries
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("dc:title", new XmpValue("NewTitle"));
            xmp.Add("xmp:Intg1", new XmpValue(123));

            // Modify existing entry
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = now;

            // Save EPS with updated metadata
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputEpsPath}");
    }
}
