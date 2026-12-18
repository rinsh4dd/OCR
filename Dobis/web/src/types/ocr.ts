// Mirrors the DoBis OCR API response models.

export type OcrEngine = 'PaddleOcr' | 'Tesseract';

export type DocumentType =
  | 'Generic'
  | 'Passport'
  | 'EmiratesId'
  | 'IdCard'
  | 'ResidenceVisa'
  | 'DrivingLicense'
  | 'VehicleRegistration'
  | 'SalaryCertificate'
  | 'LabourContract'
  | 'TenancyContract'
  | 'UtilityBill'
  | 'BankStatement'
  | 'TradeLicense'
  | 'VatCertificate'
  | 'TaxInvoice'
  | 'Invoice'
  | 'CreditNote'
  | 'Receipt'
  | 'Quotation'
  | 'PurchaseOrder'
  | 'DeliveryNote';

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T | null;
  errors: string[] | null;
}

export interface BoundingBox {
  x: number;
  y: number;
  width: number;
  height: number;
}

export interface OcrTextBlock {
  text: string;
  confidence: number;
  box: BoundingBox;
  page: number;
}

export interface MrzValidation {
  format: 'TD3' | 'TD1';
  mrzLines: string[];
  isValid: boolean;
  failedChecks: string[];
}

export interface DocumentExtractionResult {
  engine: OcrEngine;
  fileName: string;
  /** e.g. "PDF (text)", "PDF (scanned)", "Image", "Word", "Excel", "Text" */
  fileFormat: string;
  pageCount: number;
  documentType: DocumentType;
  /** Standard keys from the catalog (GET /api/catalog). */
  fields: Record<string, string>;
  /** "Label: Value" pairs whose label is not in the catalog. */
  additionalFields: Record<string, string>;
  /** Keys this document type normally has that were not found. */
  missingFields: string[];
  mrzValidation: MrzValidation | null;
  averageConfidence: number;
  rawText: string;
  lines: OcrTextBlock[];
  elapsedMilliseconds: number;
}

/** UI state of one engine's request. */
export type EngineState =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'success'; result: DocumentExtractionResult; message: string }
  | { status: 'error'; message: string; errors: string[] };
