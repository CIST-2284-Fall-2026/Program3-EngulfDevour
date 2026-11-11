using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;
using Common.Models;

namespace Common.Services;

public static class BalanceSheetDocument
{
    private static readonly XNamespace Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    public static byte[] Export(IReadOnlyList<BalanceLine> assets, IReadOnlyList<BalanceLine> liabilities, DateOnly date)
    {
        var totals = BalanceSheetService.Calculate(assets, liabilities);
        using var buffer = new MemoryStream();
        using (var package = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            WritePart(package, "[Content_Types].xml", XDocument.Parse("""
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
                  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
                  <Default Extension="xml" ContentType="application/xml"/>
                  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
                  <Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/>
                </Types>
                """));
            WritePart(package, "_rels/.rels", XDocument.Parse("""
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
                </Relationships>
                """));
            WritePart(package, "word/_rels/document.xml.rels", XDocument.Parse("""
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
                  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
                </Relationships>
                """));
            WritePart(package, "word/styles.xml", XDocument.Parse("""
                <w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
                  <w:style w:type="paragraph" w:styleId="Title">
                    <w:name w:val="Title"/>
                    <w:pPr><w:keepNext/><w:spacing w:after="200"/></w:pPr>
                    <w:rPr><w:b/><w:color w:val="000000"/><w:sz w:val="44"/></w:rPr>
                  </w:style>
                  <w:style w:type="paragraph" w:styleId="Heading1">
                    <w:name w:val="heading 1"/>
                    <w:pPr><w:keepNext/><w:spacing w:before="240" w:after="80"/></w:pPr>
                    <w:rPr><w:b/><w:sz w:val="26"/></w:rPr>
                  </w:style>
                </w:styles>
                """));
            WritePart(package, "word/document.xml",
                new XDocument(new XElement(Word + "document", new XAttribute(XNamespace.Xmlns + "w", Word),
                    new XElement(Word + "body",
                        Paragraph("Balance Sheet", "Title"),
                        Paragraph("Engulf & Devour"),
                        Paragraph(date.ToString("MMMM d, yyyy", UsCulture)),
                        Paragraph("Assets", "Heading1"),
                        Table(assets, "Total Assets", totals.Assets),
                        Paragraph("Liabilities", "Heading1"),
                        Table(liabilities, "Total Liabilities", totals.Liabilities),
                        Paragraph($"Equity  {Currency(totals.Equity)}", "Heading1"),
                        new XElement(Word + "sectPr",
                            new XElement(Word + "pgSz", new XAttribute(Word + "w", 12240), new XAttribute(Word + "h", 15840)),
                            new XElement(Word + "pgMar",
                                new XAttribute(Word + "top", 1440), new XAttribute(Word + "right", 1440),
                                new XAttribute(Word + "bottom", 1440), new XAttribute(Word + "left", 1440),
                                new XAttribute(Word + "header", 720), new XAttribute(Word + "footer", 720),
                                new XAttribute(Word + "gutter", 0)))))));
        }

        return buffer.ToArray();
    }

    private static XElement Table(IReadOnlyList<BalanceLine> lines, string totalLabel, decimal total) =>
        new(Word + "tbl",
            new XElement(Word + "tblPr",
                new XElement(Word + "tblW", new XAttribute(Word + "w", 9360), new XAttribute(Word + "type", "dxa")),
                new XElement(Word + "tblBorders", new[] { "top", "left", "bottom", "right", "insideH", "insideV" }
                    .Select(edge => new XElement(Word + edge, new XAttribute(Word + "val", "single"),
                        new XAttribute(Word + "sz", 4), new XAttribute(Word + "color", "BAC9C2"))))),
            new XElement(Word + "tblGrid", GridColumn(6700), GridColumn(2660)),
            Row("Name", "Amount", bold: true, header: true),
            lines.Select(line => Row(line.Name, Currency(line.Amount))),
            Row(totalLabel, Currency(total), bold: true));

    private static XElement GridColumn(int width) =>
        new(Word + "gridCol", new XAttribute(Word + "w", width));

    private static XElement Row(string name, string amount, bool bold = false, bool header = false) =>
        new(Word + "tr",
            new XElement(Word + "trPr", new XElement(Word + "cantSplit"), header ? new XElement(Word + "tblHeader") : null),
            new XElement(Word + "tc", Paragraph(name, bold: bold)),
            new XElement(Word + "tc", Paragraph(amount, bold: bold, rightAlign: true)));

    private static XElement Paragraph(string text, string? style = null, bool bold = false, bool rightAlign = false) =>
        new(Word + "p",
            new XElement(Word + "pPr",
                style is null ? null : new XElement(Word + "pStyle", new XAttribute(Word + "val", style)),
                rightAlign ? new XElement(Word + "jc", new XAttribute(Word + "val", "right")) : null),
            new XElement(Word + "r",
                bold ? new XElement(Word + "rPr", new XElement(Word + "b")) : null,
                new XElement(Word + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), text)));

    private static string Currency(decimal amount) => amount.ToString("C2", UsCulture);

    private static void WritePart(ZipArchive package, string name, XDocument document)
    {
        using var stream = package.CreateEntry(name).Open();
        document.Save(stream);
    }
}
