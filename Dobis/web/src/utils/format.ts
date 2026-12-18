import type { DocumentType } from '../types/ocr';

/** "dateOfBirth" -> "Date of birth" */
export function toLabel(key: string): string {
  const words = key
    .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
    .replace(/([A-Z])([A-Z][a-z])/g, '$1 $2')
    .toLowerCase();
  const sentence = words.charAt(0).toUpperCase() + words.slice(1);
  return sentence.replace(/\b(trn|vat|iban|id|uid|po|vin|swift|mrz|dob)\b/gi, (w) => w.toUpperCase());
}

/** "true"/"false" -> "Yes"/"No"; other values unchanged. */
export function formatValue(value: string | undefined): string | undefined {
  if (value === 'true') return 'Yes';
  if (value === 'false') return 'No';
  return value;
}

export function formatPercent(value: number): string {
  return `${Math.round(value * 100)}%`;
}

export function formatDuration(ms: number): string {
  return ms < 1000 ? `${ms} ms` : `${(ms / 1000).toFixed(1)} s`;
}

export function formatFileSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
  return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
}

export const DOCUMENT_TYPE_LABELS: Record<DocumentType, string> = {
  Generic: 'Document',
  Passport: 'Passport',
  EmiratesId: 'Emirates ID',
  IdCard: 'ID card',
  ResidenceVisa: 'Residence visa',
  DrivingLicense: 'Driving licence',
  VehicleRegistration: 'Vehicle registration',
  SalaryCertificate: 'Salary certificate',
  LabourContract: 'Labour contract',
  TenancyContract: 'Tenancy contract',
  UtilityBill: 'Utility bill',
  BankStatement: 'Bank statement',
  TradeLicense: 'Trade licence',
  VatCertificate: 'VAT certificate',
  TaxInvoice: 'Tax invoice',
  Invoice: 'Invoice',
  CreditNote: 'Credit note',
  Receipt: 'Receipt',
  Quotation: 'Quotation',
  PurchaseOrder: 'Purchase order',
  DeliveryNote: 'Delivery note',
};
