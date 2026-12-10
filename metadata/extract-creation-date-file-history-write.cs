// Title: Extract the creation date from file history
// Description: Extract the creation date from file history and write it to an XML element.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Prepare input EPS file
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string epsPath = Path.Combine(dataDir, "input.eps");
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                            "%%Creator: SampleCreator\n" +
                            "%%CreateDate: 2023-11-01T12:34:56Z\n" +
                            "%%BoundingBox: 0 0 100 100\n" +
                            "%%EndComments\n" +
                            "%%EOF";
        File.WriteAllText(epsPath, epsContent);

        // Load EPS document
        using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            string createDate = string.Empty;
            if (xmp.Contains("xmp:CreateDate"))
            {
                var value = xmp["xmp:CreateDate"];
                if (value != null)
                {
                    createDate = value.ToString();
                }
            }

            // Build XML
            XDocument xmlDoc = new XDocument(
                new XElement("Metadata",
                    new XElement("CreateDate", createDate)
                )
            );

            string outputPath = "output.xml";
            xmlDoc.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
