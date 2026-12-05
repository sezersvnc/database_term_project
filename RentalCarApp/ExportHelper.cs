using System.Data;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace RentalCarApp
{
    // saves a DataTable as Excel (ClosedXML) or PDF (QuestPDF)
    public static class ExportHelper
    {
        public static byte[] ToExcel(DataTable table, string title)
        {
            using (var workbook = new XLWorkbook())
            {
                var sheet = workbook.Worksheets.Add("Report");
                sheet.Cell(1, 1).Value = title;
                sheet.Cell(1, 1).Style.Font.Bold = true;
                sheet.Cell(1, 1).Style.Font.FontSize = 14;
                sheet.Cell(2, 1).Value = "Created: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                // the table starts at row 4
                sheet.Cell(4, 1).InsertTable(table, "ReportTable");
                sheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        public static byte[] ToPdf(DataTable table, string title)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text(title).FontSize(16).Bold();
                        col.Item().Text("Car Rental System - " + DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingBottom(10);
                    });

                    page.Content().Table(t =>
                    {
                        t.ColumnsDefinition(cols =>
                        {
                            foreach (DataColumn c in table.Columns)
                                cols.RelativeColumn();
                        });

                        // header row
                        foreach (DataColumn c in table.Columns)
                        {
                            t.Cell().Background(Colors.Grey.Darken3).Padding(4)
                                .Text(c.ColumnName).FontColor(Colors.White).Bold();
                        }

                        // data rows
                        foreach (DataRow row in table.Rows)
                        {
                            foreach (DataColumn c in table.Columns)
                            {
                                t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(4)
                                    .Text(FormatValue(row[c]));
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        // dates without time, numbers with 2 decimals
        public static string FormatValue(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is DateTime d) return d.ToString("dd.MM.yyyy");
            if (value is decimal m) return m.ToString("N2");
            return value.ToString();
        }
    }
}
