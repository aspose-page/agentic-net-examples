// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, modify XMP metadata array items, keep the input available, then save EPS with output stream.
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
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath = "output_modified.eps";

        var inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        var document = new PsDocument(inputStream);

        XmpMetadata xmp = document.GetXmpMetadata();

        xmp.SetArrayItem("dc:title", 0, new XmpValue("Modified Title"));
        xmp.SetArrayItem("dc:creator", 0, new XmpValue("Modified Creator"));

        using (var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.Save(outputStream);
        }

        inputStream.Close();

        Console.WriteLine($"Saved {outputPath}");
    }
}
