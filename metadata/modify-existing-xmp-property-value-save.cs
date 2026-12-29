// Title: Modify an existing XMP property value
// Description: Load an EPS file, modify an existing XMP property value, and save the updated EPS output stream.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-named-value/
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
        string outputPath = "output_modified.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        try
        {
            PsDocument document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify an existing XMP property (dc:title)
            xmp["dc:title"] = new XmpValue("Modified Title");

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            inputStream.Close();
        }
    }
}
