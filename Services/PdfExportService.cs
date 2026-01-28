using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using HtmlAgilityPack;
using VibeScribe.Models;
using Colors = QuestPDF.Helpers.Colors;

namespace VibeScribe.Services
{
    public class PdfExportService
    {
        public PdfExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GeneratePdf(List<JournalEntry> entries, DateTime from, DateTime to)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Segoe UI"));

                    page.Header()
                        .Text($"Journal Export: {from:MMM dd, yyyy} - {to:MMM dd, yyyy}")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            foreach (var entry in entries)
                            {
                                x.Item().PaddingBottom(1, Unit.Centimetre).Column(c =>
                                {
                                    // Date Header
                                    c.Item().Text(entry.Date.ToString("D")).FontSize(14).Bold().FontColor(Colors.Grey.Darken2);
                                    
                                    // Title
                                    c.Item().Text(entry.Title).FontSize(16).SemiBold().FontColor(Colors.Black);

                                    // Moods
                                    c.Item().PaddingBottom(5).Row(row =>
                                    {
                                        if (entry.PrimaryMood != null)
                                        {
                                            row.ConstantItem(100).Text($"{entry.PrimaryMood.Emoji} {entry.PrimaryMood.Name}").FontSize(10).FontColor(Colors.Grey.Medium);
                                        }
                                    });

                                    // Content with HTML formatting preserved
                                    c.Item().Column(contentColumn =>
                                    {
                                        RenderHtmlContent(contentColumn, entry.Content);
                                    });
                                    
                                    // Divider
                                    c.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                                });
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                });
            });

            return document.GeneratePdf();
        }

        private void RenderHtmlContent(ColumnDescriptor column, string htmlContent)
        {
            if (string.IsNullOrEmpty(htmlContent))
            {
                column.Item().Text("No content").FontSize(11).Italic().FontColor(Colors.Grey.Medium);
                return;
            }

            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);

            RenderNode(column, doc.DocumentNode);
        }

        private void RenderNode(ColumnDescriptor column, HtmlNode node)
        {
            foreach (var child in node.ChildNodes)
            {
                switch (child.NodeType)
                {
                    case HtmlNodeType.Text:
                        var text = HtmlEntity.DeEntitize(child.InnerText).Trim();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            column.Item().Text(text).FontSize(11).LineHeight(1.5f);
                        }
                        break;

                    case HtmlNodeType.Element:
                        switch (child.Name.ToLower())
                        {
                            case "h1":
                                column.Item().PaddingTop(10).Text(child.InnerText)
                                    .FontSize(18).Bold().FontColor(Colors.Black);
                                break;

                            case "h2":
                                column.Item().PaddingTop(8).Text(child.InnerText)
                                    .FontSize(16).Bold().FontColor(Colors.Black);
                                break;

                            case "h3":
                                column.Item().PaddingTop(6).Text(child.InnerText)
                                    .FontSize(14).SemiBold().FontColor(Colors.Black);
                                break;

                            case "p":
                                column.Item().PaddingBottom(8).Text(text =>
                                {
                                    RenderInlineElements(text, child);
                                });
                                break;

                            case "strong":
                            case "b":
                                column.Item().Text(child.InnerText).Bold().FontSize(11);
                                break;

                            case "em":
                            case "i":
                                column.Item().Text(child.InnerText).Italic().FontSize(11);
                                break;

                            case "u":
                                column.Item().Text(child.InnerText).Underline().FontSize(11);
                                break;

                            case "ul":
                                foreach (var li in child.SelectNodes(".//li") ?? Enumerable.Empty<HtmlNode>())
                                {
                                    column.Item().Row(row =>
                                    {
                                        row.ConstantItem(20).Text("•").FontSize(11);
                                        row.RelativeItem().Text(li.InnerText).FontSize(11).LineHeight(1.5f);
                                    });
                                }
                                break;

                            case "ol":
                                int index = 1;
                                foreach (var li in child.SelectNodes(".//li") ?? Enumerable.Empty<HtmlNode>())
                                {
                                    column.Item().Row(row =>
                                    {
                                        row.ConstantItem(20).Text($"{index}.").FontSize(11);
                                        row.RelativeItem().Text(li.InnerText).FontSize(11).LineHeight(1.5f);
                                    });
                                    index++;
                                }
                                break;

                            case "blockquote":
                                column.Item().PaddingLeft(15).BorderLeft(3)
                                    .BorderColor(Colors.Grey.Medium)
                                    .PaddingVertical(5)
                                    .Text(child.InnerText)
                                    .FontSize(11)
                                    .Italic()
                                    .FontColor(Colors.Grey.Darken1);
                                break;

                            case "a":
                                var href = child.GetAttributeValue("href", "#");
                                column.Item().Text(text =>
                                {
                                    text.Span(child.InnerText).FontColor(Colors.Blue.Medium).Underline();
                                    text.Span($" ({href})").FontSize(9).FontColor(Colors.Grey.Medium);
                                });
                                break;

                            case "br":
                                column.Item().Text(" ");
                                break;

                            case "div":
                                RenderNode(column, child);
                                break;

                            default:
                                // For other tags, just render inner text
                                if (!string.IsNullOrWhiteSpace(child.InnerText))
                                {
                                    column.Item().Text(child.InnerText).FontSize(11).LineHeight(1.5f);
                                }
                                break;
                        }
                        break;
                }
            }
        }

        private void RenderInlineElements(TextDescriptor text, HtmlNode node)
        {
            foreach (var child in node.ChildNodes)
            {
                switch (child.NodeType)
                {
                    case HtmlNodeType.Text:
                        var textContent = HtmlEntity.DeEntitize(child.InnerText);
                        if (!string.IsNullOrWhiteSpace(textContent))
                        {
                            text.Span(textContent).FontSize(11);
                        }
                        break;

                    case HtmlNodeType.Element:
                        switch (child.Name.ToLower())
                        {
                            case "strong":
                            case "b":
                                text.Span(child.InnerText).Bold();
                                break;

                            case "em":
                            case "i":
                                text.Span(child.InnerText).Italic();
                                break;

                            case "u":
                                text.Span(child.InnerText).Underline();
                                break;

                            case "a":
                                var href = child.GetAttributeValue("href", "#");
                                text.Span(child.InnerText).FontColor(Colors.Blue.Medium).Underline();
                                break;

                            case "br":
                                text.Span("\n");
                                break;

                            default:
                                RenderInlineElements(text, child);
                                break;
                        }
                        break;
                }
            }
        }

        private string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            var doc = new HtmlDocument();
            doc.LoadHtml(input);
            return doc.DocumentNode.InnerText;
        }
    }
}
