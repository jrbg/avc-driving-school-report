# AVC Driving School – Report Web Application

A .NET-based web application that processes uploaded PDF reports from AVC Driving School, extracts structured data using text parsing and pattern matching, and generates a formatted Excel report for operational and sales tracking.

---

## Overview

This application allows users to upload one or more PDF files containing driving course records. The system converts the PDF content into text, detects whether each record belongs to a **Theoretical Driving Course (TDC)** or **Practical Driving Course (PDC)**, extracts key details, validates duplicate entries, and produces a final Excel report with totals and summary sections.

---

## Key Features

- **Batch PDF Upload**  
  Upload multiple PDF files in a single session.

- **PDF Text Extraction & Parsing**  
  Converts PDF content into strings and uses pattern matching (Regex) to extract:
  - LTO Client ID  
  - Name and personal details  
  - Transaction type (TDC / PDC)  
  - Course restrictions and transmission type  
  - Certificate number and dates  
  - Total hours and status

- **Validation Logic**  
  Groups records by LTO Client ID and marks only the most recent upload as **VALID**, automatically marking older duplicates as **INVALID** and excluding them from total amounts.

- **Excel Report Generation**  
  Produces a structured Excel file with:
  - Separate sections for TDC and PDC
  - Subtotals per section
  - Grand total (Total Sales)
  - Summary footer with transaction counts and invalid reprints

---

## Technology Stack

- **Backend:** .NET (ASP.NET MVC)
- **Language:** C#
- **PDF Parsing:** UglyToad.PdfPig
- **Excel Generation:** ClosedXML
- **Frontend:** Razor Views
- **Data Format:** JSON (Session storage)
- **Version Control:** Git / GitHub

---

## Application Flow

1. User uploads one or more PDF files.
2. The system extracts text from each PDF.
3. Business rules determine whether the record is **TDC** or **PDC**.
4. Key fields are parsed and mapped into a structured data model.
5. Records are validated and grouped by LTO Client ID.
6. A formatted Excel report is generated and made available for download.

---

## How to Run Locally

### Prerequisites
- .NET SDK 7.0 or later
- Visual Studio or VS Code


