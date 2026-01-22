using System;

namespace AVC_Report.Models
{
    /// <summary>
    /// Represents a single row of parsed driving report data
    /// extracted from uploaded PDF files.
    /// </summary>
    public class DrivingReportRow
    {
        // --------------------
        // Core Identification
        // --------------------

        public string LTOClientId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;

        // --------------------
        // Transaction Details
        // --------------------

        public string Transaction { get; set; } = string.Empty;
        public string Restriction { get; set; } = string.Empty;

        /// <summary>
        /// Status of the transaction (e.g. ACTIVE, COMPLETED, UNKNOWN)
        /// </summary>
        public string Status { get; set; } = "UNKNOWN"; // NEVER NULL

        public decimal Amount { get; set; }

        // --------------------
        // Certificate / Dates
        // --------------------

        public string CertificateNo { get; set; } = string.Empty;
        public string DateStarted { get; set; } = string.Empty;
        public string DateCompleted { get; set; } = string.Empty;
        public string IssuedAt { get; set; } = string.Empty;
        public string TotalNumberOfHours { get; set; } = string.Empty;

        // --------------------
        // Validation / Metadata
        // --------------------

        /// <summary>
        /// VALID or INVALID based on latest upload per LTOClientId
        /// </summary>
        public string ValidationStatus { get; set; } = "VALID";

        /// <summary>
        /// Timestamp when this row was generated from a PDF upload
        /// </summary>
        public DateTime UploadTime { get; set; }

        // --------------------
        // Additional Info
        // --------------------

        public string AuthorizedRepresentative { get; set; } = string.Empty;

        /// <summary>
        /// Transmission type (AT / MT)
        /// </summary>
        public string Transmission { get; set; } = string.Empty;

        public string BirthDate { get; set; } = string.Empty;
    }
}
