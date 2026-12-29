// Title: Retrieve XMP metadata
// Description: Retrieve XMP metadata and extract the creation date property, then save it as a CSV entry.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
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
        string epsPath = Path.Combine("data", "sample.eps");
        string csvPath = "output.csv";

        try
        {
            using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
            {
                PsDocument psDocument = new PsDocument(psStream);
                XmpMetadata xmp = psDocument.GetXmpMetadata();

                string createDate = "";
                if (xmp.Contains("xmp:CreateDate"))
                {
                    createDate = xmp["xmp:CreateDate"].ToStringValue();
                }

                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    writer.WriteLine("FileName,CreateDate");
                    writer.WriteLine($"{Path.GetFileName(epsPath)},{createDate}");
                }

                Console.WriteLine($"Saved {csvPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
