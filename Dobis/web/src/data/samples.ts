export interface Sample {
  file: string;
  title: string;
  group: 'Personal' | 'Business' | 'Other formats';
}

// Fictional sample documents served from /public/samples (generated, marked "SAMPLE").
export const SAMPLES: Sample[] = [
  { file: 'passport.png', title: 'Passport', group: 'Personal' },
  { file: 'emirates-id.png', title: 'Emirates ID', group: 'Personal' },
  { file: 'residence-visa.png', title: 'Residence visa', group: 'Personal' },
  { file: 'driving-licence.png', title: 'Driving licence', group: 'Personal' },
  { file: 'vehicle-registration.png', title: 'Vehicle registration', group: 'Personal' },
  { file: 'salary-certificate.png', title: 'Salary certificate', group: 'Personal' },
  { file: 'labour-contract.png', title: 'Employment contract', group: 'Personal' },
  { file: 'tenancy-contract.png', title: 'Tenancy contract', group: 'Personal' },
  { file: 'utility-bill.png', title: 'Utility bill', group: 'Personal' },
  { file: 'bank-statement.png', title: 'Bank statement', group: 'Personal' },

  { file: 'trade-license.png', title: 'Trade licence', group: 'Business' },
  { file: 'vat-certificate.png', title: 'VAT certificate', group: 'Business' },
  { file: 'tax-invoice.png', title: 'Tax invoice', group: 'Business' },
  { file: 'credit-note.png', title: 'Credit note', group: 'Business' },
  { file: 'receipt.png', title: 'Receipt', group: 'Business' },
  { file: 'quotation.png', title: 'Quotation', group: 'Business' },
  { file: 'purchase-order.png', title: 'Purchase order', group: 'Business' },
  { file: 'delivery-note.png', title: 'Delivery note', group: 'Business' },

  { file: 'text-invoice.pdf', title: 'Invoice (text PDF)', group: 'Other formats' },
  { file: 'scanned-2-pages.pdf', title: 'Scanned PDF, 2 pages', group: 'Other formats' },
  { file: 'tax-invoice.docx', title: 'Invoice (Word)', group: 'Other formats' },
  { file: 'salary.xlsx', title: 'Salary sheet (Excel)', group: 'Other formats' },
];

const MIME: Record<string, string> = {
  png: 'image/png',
  pdf: 'application/pdf',
  docx: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
  xlsx: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
};

export async function loadSample(name: string): Promise<File> {
  const res = await fetch(`/samples/${name}`);
  const ext = name.split('.').pop()!;
  return new File([await res.blob()], name, { type: MIME[ext] ?? 'application/octet-stream' });
}
