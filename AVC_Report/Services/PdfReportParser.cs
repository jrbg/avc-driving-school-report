using AVC_Report.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace AVC_Report.Services
{
    /// <summary>
    /// Parses AVC driving school PDF reports and converts them into
    /// strongly-typed DrivingReportRow objects.
    /// </summary>
    public static class PdfReportParser
    {
        // ================= PRICE LIST =================
        private static readonly Dictionary<string, decimal> PriceMap =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "SRP", 700 },

                { "A", 950 },
                { "AA1", 950 },

                { "B", 1700 },
                { "BB1", 1700 },
                { "BB1B2", 1700 },

                { "AB", 2400 },
                { "AA1B", 2400 },
                { "A1B", 2400 },

                { "ABB1", 2400 },
                { "AA1BB1", 2400 },
                { "A1BB1", 2400 },

                { "ABB1B2", 2400 },
                { "AA1BB1B2", 2400 },
                { "A1BB1B2", 2400 },

                { "C", 6500 }
            };

        // ================= MAIN PARSE =================
        public static DrivingReportRow Parse(string filePath)
        {
            var text = ExtractText(filePath);

            var transaction = text.Contains(
                "PRACTICAL DRIVING COURSE",
                StringComparison.OrdinalIgnoreCase)
                ? "PDC"
                : "TDC";

            var status = ExtractStatus(text, transaction);
            if (string.IsNullOrWhiteSpace(status))
                status = "UNKNOWN";

            var (dateStarted, dateCompleted) = ExtractDates(text);

            return new DrivingReportRow
            {
                LTOClientId = Regex.Match(text, @"\d{2}-\d{6}-\d+").Value,
                Name = GetBetween(text, "Name:", "Address:"),
                Sex = Regex.Match(text, @"(MALE|FEMALE)", RegexOptions.IgnoreCase).Value,

                Transaction = transaction,
                Restriction = ExtractRestriction(text, transaction),
                Transmission = ExtractTransmission(text),

                Status = status,
                Amount = ComputeAmount(status),

                CertificateNo = ExtractCertificateNo(text),
                DateStarted = dateStarted,
                DateCompleted = dateCompleted,
                IssuedAt = ExtractIssuedAt(text),
                TotalNumberOfHours = ExtractTotalHours(text),

                AuthorizedRepresentative = ExtractAuthorizedRepresentative(text),
                BirthDate = ExtractBirthDate(text)
            };
        }

        // ================= HELPERS =================

        private static string ExtractText(string path)
        {
            using var pdf = PdfDocument.Open(path);
            var text = string.Empty;

            foreach (var page in pdf.GetPages())
            {
                text += page.Text;
            }

            return Regex.Replace(text, @"\s+", " ").Trim();
        }

        private static string ExtractStatus(string text, string transaction)
        {
            // TDC always SRP
            if (transaction == "TDC")
                return "SRP";

            // Match: P-AA1-AT / P-AA1-MT / P-BB1 / etc.
            var match = Regex.Match(
                text,
                @"P-([A-Z0-9]+)(?:-(AT|MT))?",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value.ToUpperInvariant()
                : "UNKNOWN";
        }

        private static string ExtractTransmission(string text)
        {
            var match = Regex.Match(
                text,
                @"P-[A-Z0-9]+-(AT|MT)",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value.ToUpperInvariant()
                : string.Empty;
        }

        private static decimal ComputeAmount(string status)
        {
            return PriceMap.TryGetValue(status, out var amount)
                ? amount
                : 0;
        }

        private static string ExtractRestriction(string text, string transaction)
        {
            if (transaction == "TDC")
                return "SRP";

            var matches = Regex.Matches(text, @"P-[A-Z0-9]+", RegexOptions.IgnoreCase);

            return matches.Count > 0
                ? matches[^1].Value.Replace("P-", "", StringComparison.OrdinalIgnoreCase)
                : string.Empty;
        }

        private static (string, string) ExtractDates(string text)
        {
            var match = Regex.Match(
                text,
                @"Date Completed:(\d{2}/\d{2}/\d{4})(\d{2}/\d{2}/\d{4})",
                RegexOptions.IgnoreCase);

            return match.Success
                ? (match.Groups[1].Value, match.Groups[2].Value)
                : (string.Empty, string.Empty);
        }

        private static string ExtractCertificateNo(string text)
        {
            return Regex.Match(text, @"DSPC-\d{6}-\d+").Value;
        }

        private static string ExtractTotalHours(string text)
        {
            var match = Regex.Match(
                text,
                @"Total\s*Number\s*of\s*Hours[^0-9]*(\d+)",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value
                : string.Empty;
        }

        private static string ExtractIssuedAt(string text)
        {
            var match = Regex.Match(
                text,
                @"uploaded on\s*(\d{2}/\d{2}/\d{4})\s*at\s*([\d:]+(am|pm))",
                RegexOptions.IgnoreCase);

            return match.Success
                ? $"{match.Groups[1].Value} {match.Groups[2].Value}"
                : string.Empty;
        }

        private static string GetBetween(string text, string start, string end)
        {
            var match = Regex.Match(
                text,
                $"{Regex.Escape(start)}(.*?){Regex.Escape(end)}",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value.Trim()
                : string.Empty;
        }

        private static string ExtractAuthorizedRepresentative(string text)
        {
            var beforeAuthRep = text;
            var authIndex = text.IndexOf(
                "Authorized Representative",
                StringComparison.OrdinalIgnoreCase);

            if (authIndex > 0)
                beforeAuthRep = text.Substring(0, authIndex);

            var matches = Regex.Matches(
                beforeAuthRep,
                @"[A-ZÑ\s]+,\s*[A-ZÑ\s]+,\s*[A-ZÑ\s]+",
                RegexOptions.IgnoreCase);

            if (matches.Count == 0)
                return string.Empty;

            var raw = matches[^1].Value.Trim();
            var parts = raw
                .Split(',')
                .Select(p => p.Trim())
                .ToList();

            if (parts.Count < 3)
                return raw;

            var lastName = parts[0];
            var firstMiddle = parts[1];
            var surname = parts[2];

            return $"{firstMiddle} {lastName} {surname}";
        }

        private static string ExtractBirthDate(string text)
        {
            var match = Regex.Match(
                text,
                @"Date of Birth:\s*(\d{2}/\d{2}/\d{4})",
                RegexOptions.IgnoreCase);

            return match.Success
                ? match.Groups[1].Value
                : string.Empty;
        }
    }
}
