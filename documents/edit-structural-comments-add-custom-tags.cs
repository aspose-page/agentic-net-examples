// Title: Edit structural comments to add custom tags
// Description: Load an EPS file, edit structural comments to add custom tags, and save the EPS.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Text;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output.eps";

        // Load the EPS to ensure it is a valid file
        var document = new PsDocument(inputPath);

        // Read the EPS content as text
        string content = File.ReadAllText(inputPath);

        // Define the custom structural comment to add
        string customTag = "%%CustomTag: MyCustomValue";

        // Insert the custom tag after the %%BoundingBox comment if present, otherwise at the end
        if (!content.Contains(customTag))
        {
            string[] lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            var sb = new StringBuilder();
            bool inserted = false;

            foreach (string line in lines)
            {
                sb.AppendLine(line);
                if (!inserted && line.StartsWith("%%BoundingBox"))
                {
                    sb.AppendLine(customTag);
                    inserted = true;
                }
            }

            if (!inserted)
            {
                sb.AppendLine(customTag);
            }

            content = sb.ToString();
        }

        // Write the modified EPS to the output file
        File.WriteAllText(outputPath, content);

        // Verify that the saved file can be loaded without error
        var verifyDoc = new PsDocument(outputPath);
        // No further processing; just ensuring no exception is thrown

        Console.WriteLine($"Saved {outputPath}");
    }
}
