// Title: Edit structural comments to include revision number
// Description: Load an EPS file, edit structural comments to include revision number, and save.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output.eps";

        // Load EPS with Aspose.Page to ensure it's a valid EPS document
        var document = new PsDocument(inputPath);

        // Read the EPS file as text
        string[] lines = File.ReadAllLines(inputPath);
        // Find the index after the first line (usually the header) to insert the revision comment
        int insertIndex = 1;
        // Insert the revision structural comment
        string revisionComment = "%%Revision: 2";
        var updatedLines = new string[lines.Length + 1];
        Array.Copy(lines, 0, updatedLines, 0, insertIndex);
        updatedLines[insertIndex] = revisionComment;
        Array.Copy(lines, insertIndex, updatedLines, insertIndex + 1, lines.Length - insertIndex);
        // Write the modified EPS to the output file
        File.WriteAllLines(outputPath, updatedLines);

        Console.WriteLine($"Saved {outputPath}");
    }
}
