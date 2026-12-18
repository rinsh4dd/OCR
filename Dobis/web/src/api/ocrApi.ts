import type { ApiResponse, DocumentExtractionResult, OcrEngine } from '../types/ocr';

export const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? 'https://ocr.rinshad.site').replace(/\/$/, '');

export const ENGINES: Record<OcrEngine, { label: string; path: string; description: string }> = {
  PaddleOcr: {
    label: 'PaddleOCR',
    path: '/api/paddle-ocr/extract',
    description: 'More accurate, best for passports and photos',
  },
  Tesseract: {
    label: 'Tesseract',
    path: '/api/tesseract-ocr/extract',
    description: 'Faster, best for clean scans',
  },
};

// Same limits as the API, checked before uploading.
export const MAX_FILE_SIZE_BYTES = 20 * 1024 * 1024;
export const ALLOWED_EXTENSIONS = [
  '.pdf',
  '.jpg', '.jpeg', '.jfif', '.png', '.bmp', '.webp', '.gif', '.tif', '.tiff', '.heic', '.heif', '.avif',
  '.docx', '.xlsx',
  '.txt', '.csv', '.tsv', '.html', '.htm', '.json', '.xml', '.md',
];

export class ApiError extends Error {
  readonly errors: string[];
  readonly status?: number;

  constructor(message: string, errors: string[] = [], status?: number) {
    super(message);
    this.name = 'ApiError';
    this.errors = errors;
    this.status = status;
  }
}

/** Returns an error message if the file can't be sent, otherwise null. */
export function validateFile(file: File): string | null {
  const extension = file.name.slice(file.name.lastIndexOf('.')).toLowerCase();
  if (!ALLOWED_EXTENSIONS.includes(extension)) {
    return `Unsupported file type "${extension}". Allowed: ${ALLOWED_EXTENSIONS.join(', ')}`;
  }
  if (file.size === 0) return 'The file is empty.';
  if (file.size > MAX_FILE_SIZE_BYTES) return 'File is too large. Max size is 20 MB.';
  return null;
}

/** Uploads a document to one engine and returns the extracted details. Throws ApiError on failure. */
export async function extractDocument(
  engine: OcrEngine,
  file: File,
  signal?: AbortSignal,
): Promise<{ result: DocumentExtractionResult; message: string }> {
  const form = new FormData();
  form.append('file', file);

  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${ENGINES[engine].path}`, { method: 'POST', body: form, signal });
  } catch (err) {
    if (err instanceof DOMException && err.name === 'AbortError') throw err;
    throw new ApiError(`Cannot reach the API at ${API_BASE_URL}. Is it running?`);
  }

  let body: ApiResponse<DocumentExtractionResult>;
  try {
    body = await response.json();
  } catch {
    throw new ApiError(`Unexpected response from the API (HTTP ${response.status}).`, [], response.status);
  }

  if (!response.ok || !body.success || !body.data) {
    throw new ApiError(body.message || `Request failed (HTTP ${response.status}).`, body.errors ?? [], response.status);
  }

  return { result: body.data, message: body.message };
}
