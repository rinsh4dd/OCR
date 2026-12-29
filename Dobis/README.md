# DoBis OCR

A .NET 10 Web API that reads an uploaded document image (passport, ID card or any other document) and returns its details as JSON.

It uses one OCR engine, PaddleOCR (PP-OCRv5):

| Endpoint | Engine |
|---|---|
| `POST /api/paddle-ocr/extract` | PaddleOCR (PP-OCRv5) |

## What it extracts

Built for UAE personal and business documents. Every document returns the **same standard keys** (around 120, e.g. `invoiceNumber`, `supplierTrn`, `vatAmount`, `totalAmount`, `emiratesIdNumber`, `annualRent`), whatever wording the document uses. The full list is in **[docs/DOCUMENT_KEYS.md](docs/DOCUMENT_KEYS.md)** and live at `GET /api/catalog`.

How to call the API (key, rate limit, request and response, errors): **[docs/API.md](docs/API.md)**.

| Category | Document types recognised (`documentType`) |
|---|---|
| Personal | `Passport`, `EmiratesId`, `IdCard`, `ResidenceVisa`, `DrivingLicense`, `VehicleRegistration`, `SalaryCertificate`, `LabourContract`, `TenancyContract`, `UtilityBill`, `BankStatement` |
| Business | `TradeLicense`, `VatCertificate`, `TaxInvoice`, `Invoice`, `CreditNote`, `Receipt`, `Quotation`, `PurchaseOrder`, `DeliveryNote` |
| Anything else | `Generic`: labelled values only |

How values are found:
- **Passports and ID cards:** from the machine-readable zone (MRZ), with every ICAO 9303 check digit validated (`mrzValidation.isValid`). A UAE-issued ID card becomes `EmiratesId`, with the `emiratesIdNumber`.
- **Labels:** about 600 English and Arabic labels map to the standard keys ("Inv No", "Invoice #", "رقم الفاتورة" all become `invoiceNumber`). The value can be on the same row or on the row below.
- **Patterns, without a label:** TRN, Emirates ID number, IBAN, UAE phone, email, website, VAT rate, currency.
- **Formatting:** dates become `yyyy-MM-dd` (read day-first), amounts become `1250.00`.
- **Checks:** `isExpired`, and `amountsVerified` (subtotal - discount + VAT = total).

For passports and ID cards, `mrzValidation.isValid = true` means every check digit matched, so the data was read correctly.

## Running it

Requirements: .NET 10 SDK on Windows x64.

```bash
dotnet run --project src/DoBis.OCR.API
```

- API: http://localhost:5133
- Test UI in the browser: http://localhost:5133/scalar (upload a file and try it)
- Ready-made requests: `src/DoBis.OCR.API/DoBis.OCR.API.http`
- Sample images: `samples/` (ICAO specimen passport and ID card, plus an invoice)

## Web app (React)

`web/` is a React + TypeScript (Vite) front end for the API, styled with Tailwind CSS v4 (plain light business UI). A sample gallery (`web/public/samples`, fictional data) lets you try a passport, Emirates ID, tax invoice, receipt, tenancy contract, trade licence, salary certificate, PDFs, Word and Excel files with one click.

```bash
# terminal 1: API
dotnet run --project src/DoBis.OCR.API

# terminal 2: web app
cd web
npm install
npm run dev        # http://localhost:5173
```

- Upload by drag-and-drop or file picker, with an image preview
- Click **Extract** to read the document with PaddleOCR
- Each result shows the document type, the MRZ check status, the extracted fields, every text line with its confidence, and the raw JSON (with a copy button)
- File type and size are checked in the browser before upload. API errors show the `message` from `ApiResponse`
- API address: `VITE_API_BASE_URL` (default `http://localhost:5133`, see `web/.env.example`)
- API key: `VITE_OCR_API_KEY` (must equal the API's `OcrApiKey`), e.g. in `web/.env`

Code layout: `src/api/ocrApi.ts` (API calls), `src/types/ocr.ts` (response types), `src/components/*` (UI), `src/utils/format.ts`.

## Request

`multipart/form-data` with a single field named `file`.

- **Any common file:** PDF (text or scanned, multi-page), images (jpg, png, bmp, webp, gif, tiff incl. multi-page, iPhone HEIC/HEIF, AVIF), Word (.docx), Excel (.xlsx), text (txt, csv, html, json, xml)
- The type is detected from the file's content, not its extension
- PDF pages with real text are read directly (exact, no OCR). Scanned pages are converted to an image (200 DPI) and OCR'd
- Max size: 20 MB. Up to 20 pages are read
- Not supported: old binary .doc / .xls (save as .docx / .xlsx / PDF)

```bash
curl -F "file=@samples/passport.png" http://localhost:5133/api/paddle-ocr/extract
```

```js
// React
const form = new FormData();
form.append("file", selectedFile);
const res = await fetch("http://localhost:5133/api/paddle-ocr/extract", { method: "POST", body: form });
const { success, message, data, errors } = await res.json();
if (!success) alert(message);
```

## Response

Every response, success or error, uses the same `ApiResponse` wrapper:

```json
{ "success": true, "message": "Passport details extracted.", "data": { … }, "errors": null }
```

```json
{ "success": false, "message": "Unsupported file type '.txt'. …", "data": null, "errors": ["Unsupported file type '.txt'. …"] }
```

| Status | When |
|---|---|
| 200 | Extracted. Result is in `data` |
| 400 | No file, wrong file type, empty file or not an image |
| 413 | File larger than 20 MB |
| 500 | Unexpected error (details in the server log, not sent to the client) |

`data` on success:

```json
{
  "engine": "PaddleOcr",
  "fileName": "tax-invoice.png",
  "fileFormat": "Image",
  "pageCount": 1,
  "documentType": "TaxInvoice",
  "fields": {
    "invoiceNumber": "INV-2026-1187",
    "invoiceDate": "2026-12-14",
    "dueDate": "2027-01-13",
    "supplierName": "Al Noor Trading LLC",
    "supplierTrn": "100234567800003",
    "customerName": "Desert Rose Contracting LLC",
    "customerTrn": "100987654300003",
    "purchaseOrderNumber": "PO-5521",
    "currency": "AED",
    "subtotal": "12500.00",
    "vatRate": "5",
    "vatAmount": "625.00",
    "totalAmount": "13125.00",
    "paymentTerms": "30 days",
    "bankName": "Example National Bank",
    "iban": "AE070331234567890123456",
    "phoneNumber": "+97141234567",
    "email": "accounts@alnoor-trading.example",
    "amountsVerified": "true"
  },
  "additionalFields": {},
  "missingFields": [],
  "mrzValidation": null,
  "averageConfidence": 0.9861,
  "rawText": "…full text…",
  "lines": [ { "text": "…", "confidence": 0.99, "box": { "x": 26, "y": 32, "width": 451, "height": 37 } } ],
  "elapsedMilliseconds": 1840
}
```

- `fields`: standard keys only, in catalog order, and only the ones that were found. All values are strings.
- `additionalFields`: "Label: Value" pairs whose label isn't in the catalog, e.g. `{ "cashier": "Maria" }`
- `missingFields`: keys this document type normally has that weren't found (e.g. `["customerName"]`)
- `mrzValidation`: only for passports and ID cards; otherwise `null`

`GET /api/catalog` returns every document type (with the keys each one normally has) and every key (with its kind, meaning and labels).

## Architecture

Clean architecture. Dependencies point inwards only.

```
DoBis.OCR.API            Controllers, ApiResponse, exception middleware, startup, CORS
   │
DoBis.OCR.Infrastructure PaddleOcrEngine, document readers, image pre-processing
   │
DoBis.OCR.Application    DocumentOcrService, Catalog (keys + document types), MrzParser,
                         FieldExtractor, DocumentClassifier, FieldResolver, IOcrEngine
   │
DoBis.OCR.Domain         Result models and enums (no dependencies)
```

- The OCR engine sits behind `IOcrEngine`, so it can be swapped without touching the parsers or the API.
- All the parsing (MRZ, check digits, labels, classification) lives in Application and is plain C#. It can be unit tested without any OCR library.
- Pipeline: OCR → MRZ (if present) → find labels and patterns → classify the document type → resolve one value per key → checks.
- To support new wording or a new document, add labels in `Catalog/FieldCatalog.cs` or a type in `Catalog/DocumentTypeCatalog.cs`. No other code changes are needed.
- The OCR model loads once at startup and is reused for every request.

## Security

`POST /api/paddle-ocr/extract` is protected:

- **Key:** send the header `X-OCR-KEY` with the value of `OcrApiKey` (appsettings.json, or the `OcrApiKey` environment variable on the server). A missing or wrong key gets HTTP 401. An empty `OcrApiKey` turns access off.
- **Rate limit:** at most 20 calls per minute per client IP (`CF-Connecting-IP`, then `X-Forwarded-For`, then the connection IP). More get HTTP 429 with `Retry-After: 60`.
- `GET /health` and `GET /api/catalog` stay open (no document data).
- The web app sends the key from `VITE_OCR_API_KEY` in `web/.env`. Anything in a browser app can be read by its users, so the rate limit is what protects the server.

## Configuration (`appsettings.json`)

| Setting | Default | Meaning |
|---|---|---|
| `OcrApiKey` | (random key) | Value the `X-OCR-KEY` header must have. Override on the server with the `OcrApiKey` environment variable |
| `Cors:AllowedOrigins` | `localhost:5173`, `localhost:3000` | Front-end origins allowed to call the API |
| `PaddleOcr:Model` | `EnglishV5` | Also `ArabicV5`, `ChineseV5`, `LatinV5`, `KoreanV5`, … |
| `PaddleOcr:ConsumerCount` | `1` | Number of images PaddleOCR processes at the same time |

## Notes and limits

- The MRZ parser fixes one or two misread characters using the check digits.
- Invoice line items (the item table) are not extracted as rows yet. Only header and total fields are. The full text is still in `rawText` and `lines`.
- Arabic labels are matched only when the OCR model reads Arabic (`ArabicV5`). The default model is English.
- Tested on generated sample documents (tax invoice, receipt, tenancy contract, trade licence, salary certificate, Emirates ID, passports in `samples/`), not yet on a large set of real phone photos.
- Windows x64 native libraries are included. Linux deployment needs the Linux runtime packages for PaddleInference and OpenCvSharp.

## Third-party components

- [Sdcb.PaddleOCR](https://github.com/sdcb/PaddleSharp): Apache-2.0
- [Scalar](https://github.com/scalar/scalar) API test UI
