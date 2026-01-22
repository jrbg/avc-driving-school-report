using AVC_Report.Models;
using AVC_Report.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
namespace AVC_Report.Controllers
{
    public class ReportController : Controller
    {
        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UploadBatch(List<IFormFile> pdfFiles)
        {
            var results = new List<DrivingReportRow>();

            if (pdfFiles == null || pdfFiles.Count == 0)
                return View("BatchResult", results);

            foreach (var pdf in pdfFiles)
            {
                if (pdf == null || pdf.Length == 0)
                    continue;

                var tempPath = Path.Combine(
                    Path.GetTempPath(),
                    Guid.NewGuid() + ".pdf");

                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    pdf.CopyTo(stream);
                }

                var row = PdfReportParser.Parse(tempPath);
                row.UploadTime = DateTime.Now;
                results.Add(row);
            }

            // VALID / INVALID
            var grouped = results.GroupBy(r => r.LTOClientId);
            foreach (var g in grouped)
            {
                var ordered = g.OrderByDescending(r => r.UploadTime).ToList();
                ordered.First().ValidationStatus = "VALID";

                foreach (var old in ordered.Skip(1))
                {
                    old.ValidationStatus = "INVALID";
                    old.Amount = 0;
                }
            }

            // SAVE TO SESSION
            HttpContext.Session.Set(
                "DrivingReportRows",
                System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(results));

            return View("BatchResult", results);
        }

        [HttpPost]
        public IActionResult GenerateExcelReport()
        {
            if (!HttpContext.Session.TryGetValue("DrivingReportRows", out var data))
            {
                TempData["Error"] = "Session expired. Please upload PDFs again.";
                return RedirectToAction("Upload");
            }

            var rows = System.Text.Json.JsonSerializer
                .Deserialize<List<DrivingReportRow>>(data);

            if (rows == null || rows.Count == 0)
            {
                TempData["Error"] = "No data available to generate report.";
                return RedirectToAction("Upload");
            }

            var reportsDir = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Reports");

            if (!Directory.Exists(reportsDir))
                Directory.CreateDirectory(reportsDir);

            var fileName = $"Driving_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(reportsDir, fileName);

            var fileBytes = ExcelReportService.GenerateFinalReport(rows, filePath);

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}
