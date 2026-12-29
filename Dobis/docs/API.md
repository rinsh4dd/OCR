# DoBis OCR: API guide

How to call the DoBis OCR API: send a document, get its details back as JSON.
The engine is PaddleOCR (PP-OCRv5). For the list of field names it returns, see [DOCUMENT_KEYS.md](DOCUMENT_KEYS.md).

## Endpoints

| Method | Path | Key needed | What it does |
|---|---|---|---|
| `POST` | `/api/paddle-ocr/extract` | Yes | Reads a document and returns its details |
| `GET` | `/api/catalog` | No | All document types and field names the API knows |
| `GET` | `/health` | No | Server status (`{"status":"ok","engines":["PaddleOcr"]}`) |

Local address: `http://localhost:5133`. Test UI in the browser: `/scalar`.

## Security

**API key.** Every call to `/api/paddle-ocr/extract` needs this header:

```
X-OCR-KEY: <your OCR key>
```

The value must equal the server's `OcrApiKey` setting. A missing or wrong key gets HTTP 401.

**Rate limit.** At most **20 calls per minute** from one IP address. The 21st call in the same minute gets HTTP 429 with `Retry-After: 60`. Calls with a wrong key count too.

The client IP is taken from `CF-Connecting-IP` (Cloudflare), then `X-Forwarded-For`, then the connection.

## Sending a document

`multipart/form-data` with one file in the field **`file`**.

**curl**

```bash
curl -X POST "http://localhost:5133/api/paddle-ocr/extract" \
  -H "X-OCR-KEY: <your OCR key>" \
  -F "file=@passport.png"
```

**JavaScript (browser)**

```js
const form = new FormData();
form.append("file", file);                       // a File from an <input type="file"> or drag and drop

const response = await fetch("http://localhost:5133/api/paddle-ocr/extract", {
  method: "POST",
  headers: { "X-OCR-KEY": "<your OCR key>" },
  body: form
});
const body = await response.json();
if (body.success) console.log(body.data.documentType, body.data.fields);
else console.error(body.message);
```

**C#**

```csharp
using var http = new HttpClient();
http.DefaultRequestHeaders.Add("X-OCR-KEY", "<your OCR key>");

using var form = new MultipartFormDataContent();
form.Add(new StreamContent(File.OpenRead("passport.png")), "file", "passport.png");

var response = await http.PostAsync("http://localhost:5133/api/paddle-ocr/extract", form);
var json = await response.Content.ReadAsStringAsync();
```

### Files it accepts

| Kind | Extensions |
|---|---|
| Images | `.jpg` `.jpeg` `.jfif` `.png` `.bmp` `.webp` `.gif` `.tif` `.tiff` `.heic` `.heif` `.avif` |
| PDF | `.pdf` (text PDFs are read directly, scanned pages go through OCR) |
| Office | `.docx` `.xlsx` |
| Text | `.txt` `.csv` `.tsv` `.html` `.htm` `.json` `.xml` `.md` |

Limits: **20 MB** per file, **20 pages** per PDF.

## Response

Every response, success or error, has the same shape:

```json
{
  "success": true,
  "message": "Passport details extracted.",
  "data": { ... },
  "errors": null
}
```

`data` on success (example: a passport):

```json
{
  "engine": "PaddleOcr",
  "fileName": "passport.png",
  "fileFormat": "Image",
  "pageCount": 1,
  "documentType": "Passport",
  "fields": {
    "passportNumber": "A1234567",
    "surname": "PLACEHOLDER",
    "givenNames": "ASHOK KUMAR",
    "fullName": "ASHOK KUMAR PLACEHOLDER",
    "nationality": "IND",
    "dateOfBirth": "1980-01-01",
    "sex": "M",
    "expiryDate": "2034-12-31",
    "issuingCountry": "IND",
    "isExpired": "false"
  },
  "additionalFields": {},
  "missingFields": ["placeOfBirth", "issueDate", "placeOfIssue"],
  "mrzValidation": {
    "format": "TD3",
    "mrzLines": ["PPINDPLACEHOLDER<<ASHOK<KUMAR<<<<<<<<<<<<<<<", "A1234567<6IND8001014M3412318123456789012<<26"],
    "isValid": true,
    "failedChecks": []
  },
  "averageConfidence": 0.9333,
  "rawText": "...",
  "lines": [ { "text": "REPUBLIC OF INDIA", "confidence": 0.99, "box": { "x": 1300, "y": 50, "width": 720, "height": 70 }, "page": 1 } ],
  "elapsedMilliseconds": 5501
}
```

| Field | Meaning |
|---|---|
| `documentType` | `Passport`, `EmiratesId`, `TaxInvoice`, … (21 types, or `Generic`). See [DOCUMENT_KEYS.md](DOCUMENT_KEYS.md) |
| `fields` | The details found, under standard names. Only found fields are included |
| `additionalFields` | "Label: value" pairs whose label is not a standard name |
| `missingFields` | Standard fields this document type usually has but that were not found |
| `mrzValidation` | Passport / ID machine-readable zone and its check-digit result, or `null` |
| `averageConfidence` | How clearly the text was read, `0` to `1` |
| `lines` | Every text line with its confidence and position (`box`, in pixels of the page image) |
| `fileFormat` | `Image`, `Image (multi-page)`, `PDF (text)`, `PDF (scanned)`, `PDF (text + scanned)`, `Word`, `Word (with images)`, `Excel` or `Text` |

Value formats: dates `yyyy-MM-dd`, amounts `12500.00` (no currency, no commas), percent `5`.
`isExpired` and `amountsVerified` are checks the API adds (`"true"` / `"false"`).

## Errors

| HTTP | When | `message` |
|---|---|---|
| 400 | No file, empty file, unsupported type, unreadable file | The reason, e.g. "The uploaded file is empty." |
| 401 | `X-OCR-KEY` missing or wrong | "Unauthorized: missing or wrong X-OCR-KEY header." |
| 413 | File over 20 MB | "File is too large." (or "File is too large. Max size is 20 MB.") |
| 429 | More than 20 calls in a minute from the same IP | "Too many requests. Wait a minute and try again." |
| 500 | Unexpected server error | "Something went wrong while processing the document." (details are in the server log) |

## Server settings

In `src/DoBis.OCR.API/appsettings.json`, or as environment variables on the server (environment variables win):

| Setting | Meaning |
|---|---|
| `OcrApiKey` | The value `X-OCR-KEY` must have. Set your own secret on the server; an empty value turns the API off |
| `PaddleOcr:Model` | OCR model: `EnglishV5` (default), `ArabicV5`, `LatinV5`, … |
| `PaddleOcr:ConsumerCount` | How many images are read at the same time (default `1`) |

The web app (`web/`) needs the same key at build time: `VITE_OCR_API_KEY` in `web/.env`, next to `VITE_API_BASE_URL`.
Anything inside a browser app can be read by its users, so the rate limit is what protects the server.
