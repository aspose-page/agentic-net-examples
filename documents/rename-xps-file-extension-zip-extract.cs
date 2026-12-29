// Title: Rename an XPS file extension to
// Description: Rename an XPS file extension to .zip, extract its contents, and list entries in a manifest text file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, xps, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xps/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.IO.Compression;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        const string xpsFile = "sample.xps";
        const string zipFile = "sample.zip";
        const string extractDir = "extracted";
        const string manifestFile = "manifest.txt";

        // Create a simple XPS document
        var document = new XpsDocument();
        document.AddPage(true);
        document.Save(xpsFile);
        Console.WriteLine($"Saved {xpsFile}");

        // Rename .xps to .zip
        if (File.Exists(zipFile))
            File.Delete(zipFile);
        File.Move(xpsFile, zipFile);
        Console.WriteLine($"Renamed {xpsFile} to {zipFile}");

        // Extract zip contents
        if (Directory.Exists(extractDir))
            Directory.Delete(extractDir, true);
        ZipFile.ExtractToDirectory(zipFile, extractDir);
        Console.WriteLine($"Extracted {zipFile} to {extractDir}");

        // Create manifest listing all entries
        var entries = Directory.GetFiles(extractDir, "*", SearchOption.AllDirectories);
        using (var writer = new StreamWriter(manifestFile))
        {
            foreach (var entry in entries)
            {
                string relative = Path.GetRelativePath(extractDir, entry);
                writer.WriteLine(relative);
            }
        }
        Console.WriteLine($"Created manifest {manifestFile}");
    }
}
