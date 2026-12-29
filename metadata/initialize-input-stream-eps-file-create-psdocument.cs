// Title: Initialize input stream for EPS file
// Description: Initialize input stream for EPS file, create PsDocument, change XMP metadata array items, save through output stream.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_changed_array_items.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            if (xmp.Contains("dc:subject"))
            {
                xmp.SetArrayItem("dc:subject", 0, new XmpValue("NewSubject"));
            }
            else
            {
                xmp.AddArrayItem("dc:subject", new XmpValue("NewSubject"));
            }

            if (xmp.Contains("dc:creator"))
            {
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            }
            else
            {
                xmp.AddArrayItem("dc:creator", new XmpValue("NewCreator"));
            }

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
