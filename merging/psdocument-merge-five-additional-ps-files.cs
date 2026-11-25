// Title: With PsDocument
// Description: Load PS file with PsDocument, merge five additional PS files defined in a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create a base PS file
        string basePath = Path.Combine(dataDir, "base.ps");
        File.WriteAllText(basePath,
            "%!PS-Adobe-3.0\n" +
            "%%Pages: 1\n" +
            "%%BoundingBox: 0 0 200 200\n" +
            "newpath 0 0 moveto 100 100 lineto stroke\n" +
            "showpage\n");

        // Create five additional PS files
        string[] additionalFiles = new string[5];
        for (int i = 0; i < 5; i++)
        {
            string path = Path.Combine(dataDir, $"add{i + 1}.ps");
            File.WriteAllText(path,
                "%!PS-Adobe-3.0\n" +
                "%%Pages: 1\n" +
                "%%BoundingBox: 0 0 200 200\n" +
                $"newpath {i * 10} {i * 10} moveto {100 + i * 10} {100 + i * 10} lineto stroke\n" +
                "showpage\n");
            additionalFiles[i] = path;
        }

        // Combine all PS files into a single stream
        using (MemoryStream combinedStream = new MemoryStream())
        {
            // Write base file
            byte[] baseBytes = File.ReadAllBytes(basePath);
            combinedStream.Write(baseBytes, 0, baseBytes.Length);

            // Append additional files
            foreach (string file in additionalFiles)
            {
                byte[] bytes = File.ReadAllBytes(file);
                combinedStream.Write(bytes, 0, bytes.Length);
            }

            combinedStream.Position = 0;

            // Load combined PS document
            PsDocument document = new PsDocument(combinedStream);

            // Save as PDF
            string outputPath = "output.pdf";
            document.SaveAsPdf(outputPath, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
