// Title: Add new XMP entries
// Description: Create PsDocument, add new XMP entries, modify four simple values, and save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);

        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify four simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp["dc:title"] = new XmpValue("New Title");
            xmp["dc:creator"] = new XmpValue("New Creator");
            xmp["xmp:CreatorTool"] = new XmpValue("Aspose.Example");

            // Add new entries
            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:String1", new XmpValue("AddedString"));
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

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
