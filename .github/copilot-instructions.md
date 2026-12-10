# Copilot Instructions

This repository holds verified, self-contained C# examples for **Aspose.Page for
.NET** (XPS, PostScript and EPS). The package version is in `index.json`.

The canonical guide for coding agents is [`AGENTS.md`](../AGENTS.md) at the root,
plus one `AGENTS.md` per category folder. **Read those first.**

When suggesting code here:

- Keep each example a standalone console program: `class Program`,
  `static void Main`, only the `Aspose.Page` package.
- Namespaces are `Aspose.Page.XPS` and `Aspose.Page.EPS`, in capitals.
- Most XPS objects have no public constructor: use the `XpsDocument` factory
  methods (`CreateSolidColorBrush`, `CreatePathGeometry`, `CreateCanvas`, ...).
- Convert with `SaveAsPdf(path, new PdfSaveOptions())`; `PdfDevice` does not exist.
- `PsDocument` is not `IDisposable`.
- Use `System.Drawing` primitives (`Color`, `PointF`) freely; use
  `System.Drawing.Common` types only where an Aspose.Page member takes them.
- Read inputs from `data/sample.<ext>`, write output with a relative path, and
  print one confirmation line after the work succeeds.
- Never set a licence in an example, and never rename or delete an existing file.
