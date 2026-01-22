using AVC_Report.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AVC_Report.Services
{
    /// <summary>
    /// Generates a formatted Excel driving report using ClosedXML.
    /// Output includes TDC, PDC, and Grand Total sections with summary footer.
    /// </summary>
    public static class ExcelReportService
    {
        private const int TotalColumns = 14;

        public static byte[] GenerateFinalReport(
            List<DrivingReportRow> rows,
            string savePath)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Driving Report");

            int row = 1;

            // ======================
            // HELPER METHODS
            // ======================

            void WriteSectionTitle(string title)
            {
                ws.Cell(row, 1).Value = title;
                ws.Range(row, 1, row, TotalColumns).Merge();
                ws.Range(row, 1, row, TotalColumns).Style
                    .Font.SetBold()
                    .Font.SetFontSize(12)
                    .Fill.SetBackgroundColor(XLColor.LightGray);
                row++;
            }

            void WriteHeader()
            {
                string[] headers =
                {
                    "Name","Gender","Birth Date","Certificate No","Transaction",
                    "Restriction","Transmission","Date Started","Date Completed",
                    "Issued","Total Hours","Amount","Status","Authorized Representative"
                };

                for (int col = 1; col <= headers.Length; col++)
                    ws.Cell(row, col).Value = headers[col - 1];

                ws.Range(row, 1, row, TotalColumns).Style
                    .Font.SetBold()
                    .Fill.SetBackgroundColor(XLColor.Yellow);

                row++;
            }

            void WriteRow(DrivingReportRow r)
            {
                ws.Cell(row, 1).Value = r.Name;
                ws.Cell(row, 2).Value = r.Sex;
                ws.Cell(row, 3).Value = r.BirthDate;
                ws.Cell(row, 4).Value = r.CertificateNo;
                ws.Cell(row, 5).Value =
                    r.Transaction == "PDC"
                        ? "Practical Driving Course"
                        : "Theoretical Driving Course";
                ws.Cell(row, 6).Value = r.Restriction;
                ws.Cell(row, 7).Value = r.Transmission;
                ws.Cell(row, 8).Value = r.DateStarted;
                ws.Cell(row, 9).Value = r.DateCompleted;
                ws.Cell(row, 10).Value = r.IssuedAt;
                ws.Cell(row, 11).Value = r.TotalNumberOfHours;
                ws.Cell(row, 12).Value = r.Amount;
                ws.Cell(row, 12).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(row, 13).Value = r.ValidationStatus;
                ws.Cell(row, 14).Value = r.AuthorizedRepresentative;

                row++;
            }

            void WriteTotal(decimal total)
            {
                ws.Cell(row, 11).Value = "Total";
                ws.Cell(row, 12).Value = total;
                ws.Range(row, 11, row, 12).Style.Font.SetBold();
                row++;
            }

            void ApplyTableBorder(int fromRow, int toRow)
            {
                ws.Range(fromRow, 1, toRow, TotalColumns)
                  .Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(fromRow, 1, toRow, TotalColumns)
                  .Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            // ======================
            // TDC SECTION
            // ======================

            WriteSectionTitle("THEORETICAL DRIVING COURSE");
            WriteHeader();

            int tdcStart = row - 1;

            var tdcRows = rows.Where(r => r.Transaction == "TDC").ToList();
            foreach (var r in tdcRows)
                WriteRow(r);

            var tdcTotal = tdcRows.Sum(r => r.Amount);
            WriteTotal(tdcTotal);

            ApplyTableBorder(tdcStart, row - 1);

            row += 2;

            // ======================
            // PDC SECTION
            // ======================

            WriteSectionTitle("PRACTICAL DRIVING COURSE");
            WriteHeader();

            int pdcStart = row - 1;

            var pdcRows = rows.Where(r => r.Transaction == "PDC").ToList();
            foreach (var r in pdcRows)
                WriteRow(r);

            var pdcTotal = pdcRows.Sum(r => r.Amount);
            WriteTotal(pdcTotal);

            ApplyTableBorder(pdcStart, row - 1);

            row += 2;

            // ======================
            // GRAND TOTAL
            // ======================

            var grandTotal = tdcTotal + pdcTotal;

            ws.Cell(row, 11).Value = "TOTAL SALES";
            ws.Cell(row, 12).Value = grandTotal;
            ws.Range(row, 11, row, 12)
              .Style.Font.SetBold()
              .Fill.SetBackgroundColor(XLColor.Yellow);

            row += 3;

            // ======================
            // FOOTER (ONE BOX ONLY)
            // ======================

            int footerStart = row;

            ws.Cell(row++, 1).Value = DateTime.Now.ToString("dd/MM/yyyy");

            ws.Cell(row, 1).Value = $"TOTAL SALES: {grandTotal}";
            ws.Range(row, 1, row, 4).Merge();
            ws.Range(row, 1, row, 4).Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(XLColor.Yellow);
            row += 2;

            int totalCount = rows.Count;
            int invalidCount = rows.Count(r => r.ValidationStatus == "INVALID");
            int pdcCount = rows.Count(r => r.Transaction == "PDC");
            int pdcInvalid = rows.Count(r => r.Transaction == "PDC" && r.ValidationStatus == "INVALID");
            int tdcCount = rows.Count(r => r.Transaction == "TDC");
            int tdcInvalid = rows.Count(r => r.Transaction == "TDC" && r.ValidationStatus == "INVALID");

            ws.Cell(row++, 1).Value =
                $"* {totalCount} TRANSACTION INCLUDING {invalidCount} INVALID REPRINT";
            ws.Cell(row++, 1).Value =
                $"* PDC - {pdcCount} INCLUDING {pdcInvalid} INVALID REPRINT";
            ws.Cell(row++, 1).Value =
                $"* TDC - {tdcCount} INCLUDING {tdcInvalid} INVALID REPRINT";

            row++;

            ws.Cell(row++, 1).Value = "Prepared by: Andrea";
            ws.Cell(row++, 1).Value = "Received by: Paul";

            ws.Range(footerStart, 1, row - 1, 4)
              .Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

            ws.Columns().AdjustToContents();

            // Save to disk (optional archive)
            workbook.SaveAs(savePath);

            // Return as downloadable file
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}
