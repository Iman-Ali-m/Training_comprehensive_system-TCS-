## Due to the private nature of the project, some parts have been omitted.
# Training Comprehensive System (TCS)

A comprehensive Windows desktop application built for managing coaches, training records, financial payments, and generating professional reports. 

## Features
* **Coach Management:** Complete registration forms, personal details, organizational forms, and document uploads.
* **Dynamic Form Builder:** Admins can create custom fields (text, dates, files, checkboxes, etc.) to expand the registration form.
* **Chess Training:** Track continuous chess training sessions, scores, and dates.
* **Payment Management:** Manage coaches' financial records, payments, and receipt uploads.
* **Reporting & Exports:**
  * Generate professional PDF and Excel resumes.
  * Export data to Excel with RTL (Right-to-Left) support.
  * Export coaches' documents as ZIP files.
  * Generate date-range filtered reports for Chess and Payments.
* **User Management:** Role-based access control (Admin, Manager, etc.) to restrict access to specific modules.
* **Backup & Restore:** Create and restore full backups of the database and uploaded files.

## Technologies Used
* **Language:** C# (.NET Framework 4.8)
* **UI Framework:** WPF (Windows Presentation Foundation)
* **Database:** SQLite (with Dapper ORM)
* **PDF Generation:** QuestPDF
* **Excel Export:** ClosedXML
* **Installer:** Inno Setup

## Prerequisites
* Windows 7 SP1, Windows 8, Windows 10, or Windows 11.
* .NET Framework 4.8 Runtime (Included in the installer).

