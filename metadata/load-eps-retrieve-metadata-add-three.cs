// Title: Load EPS
// Description: Load EPS, retrieve metadata, add three new entries, modify simple values, then save.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "sample.eps";
        if (!File.Exists(inputPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                "%%Creator: TestCreator\n" +
                "%%Title: Test EPS\n" +
                "%%CreationDate: D:20231214\n" +
                "%%EndComments\n" +
                "%%BeginProlog\n" +
                "%%EndProlog\n" +
                "%%BeginSetup\n" +
                "%%EndSetup\n" +
                "%%Page: 1 1\n" +
                "newpath\n" +
                "0 0 moveto\n" +
                "100 0 lineto\n" +
                "100 100 lineto\n" +
                "0 100 lineto\n" +
                "closepath\n" +
                "stroke\n" +
                "%%EOF";
            File.WriteAllText(inputPath, epsContent);
        }

        using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify an existing simple value
            DateTime now = DateTime.UtcNow;
            xmp["xmp:ModifyDate"] = now;

            // Add three new entries
            xmp.Add("dc:creator", new XmpValue("NewCreator"));
            xmp.Add("dc:title", new XmpValue("NewTitle"));
            xmp.Add("xmp:CustomProperty", new XmpValue("CustomValue"));

            string outputPath = "output.eps";
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
