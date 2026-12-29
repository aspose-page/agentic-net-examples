// Title: Extract document parts
// Description: Load an XPS file, extract document parts, and write part names to a plain text report.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, xps, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/working-with-xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.IO.Compression;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        const string xpsPath = "sample.xps";
        const string reportPath = "report.txt";

        // Create a simple XPS document and save it
        using (var doc = new XpsDocument())
        {
            doc.AddPage(true);
            doc.Save(xpsPath);
        }

        // Extract part names from the XPS package
        try
        {
            using (var archive = ZipFile.OpenRead(xpsPath))
            {
                var partNames = new System.Collections.Generic.List<string>();
                foreach (var entry in archive.Entries)
                {
                    partNames.Add(entry.FullName);
                }
                File.WriteAllLines(reportPath, partNames);
            }

            Console.WriteLine($"Report saved to {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
