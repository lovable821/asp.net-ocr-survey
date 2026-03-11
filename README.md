# ASP.NET OCR Survey

A professional ASP.NET Web Forms application for conducting surveys with integrated Optical Character Recognition (OCR) capabilities. Extract text from images and documents automatically, manage survey responses, and export data with ease.

---

## Demo Video

Watch a walkthrough of the application in action:

**[▶ Watch Demo on Google Drive](https://drive.google.com/file/d/1IiKTN4r5aMyb4WuYQo5YKMbu9EINl6-U/view?usp=sharing)**

---

## Features

- **Survey Creation & Management** — Create, edit, and manage surveys with an intuitive admin interface
- **Multi-Engine OCR Integration** — Supports Tesseract, Google Cloud Vision, and Azure Computer Vision for flexible text extraction
- **Receipt Processing** — Upload and process receipt images with automated data extraction
- **User Authentication** — Secure login with OTP verification
- **Responsive UI** — Modern Material Design Bootstrap interface for desktop and mobile
- **Export & Reporting** — Export survey results to Excel (EPPlus) for analysis and reporting
- **Submission History** — Track and review submitted responses

---

## Tech Stack

- **Framework:** ASP.NET Web Forms (.NET Framework 4.8)
- **OCR Engines:** Tesseract, Google Cloud Vision API, Azure Computer Vision
- **Database:** SQL Server (configurable via `Web.config`)
- **Frontend:** Bootstrap, jQuery, Material Design for Bootstrap (MDB)
- **Export:** EPPlus, ClosedXML, DocumentFormat.OpenXml

---

## Prerequisites

- .NET Framework 4.8
- Visual Studio 2022 or later (or Visual Studio 2019)
- SQL Server (LocalDB, Express, or full edition)
- IIS Express (included with Visual Studio)

---

## Getting Started

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd asp-ocr-survey
```

### 2. Open in Visual Studio

Open `Survey.sln` in Visual Studio and restore NuGet packages (right-click solution → Restore NuGet Packages).

### 3. Configure the Application

- Update `Web.config` with your database connection string
- Configure OCR service credentials in `appsettings.json` or `Web.config`:
  - **Google Cloud Vision:** Service account JSON or API key
  - **Azure Computer Vision:** Endpoint and subscription key
  - **Tesseract:** Uses bundled language data (no API key required)

### 4. Build & Run

1. Build the solution (Ctrl+Shift+B)
2. Press F5 or click Run to launch with IIS Express
3. Access the application at `https://localhost:44323` (or your configured port)

---

## Usage

- **Login** — Authenticate via the login page (OTP verification may be required)
- **Create Surveys** — Use the admin interface to design and publish surveys
- **Upload & Process** — Upload images or documents for OCR processing
- **View Results** — Browse submission history and export data to Excel

---

## Project Structure

```
├── Handler/          # OCR handlers (Tesseract, Azure, Google Vision)
├── DAL/               # Data access layer
├── Content/           # Styles and static assets
├── Scripts/            # JavaScript libraries
├── Receipt.aspx       # Receipt upload and processing
├── ReceiptListing.aspx # Receipt management
├── History.aspx       # Submission history
└── Web.config         # Application configuration
```

---

## Contributing

Contributions are welcome. Please open an issue to discuss proposed changes, or submit a pull request for improvements and bug fixes.

---

## License

This project is licensed under the MIT License.
