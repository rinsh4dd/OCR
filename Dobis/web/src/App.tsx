import { useRef, useState } from 'react';
import { API_BASE_URL, ApiError, ENGINES, extractDocument, validateFile } from './api/ocrApi';
import { DocumentViewer } from './components/DocumentViewer';
import { ResultCard } from './components/ResultCard';
import { SampleGallery } from './components/SampleGallery';
import { loadSample } from './data/samples';
import { UploadZone } from './components/UploadZone';
import type { EngineState } from './types/ocr';

const IDLE: EngineState = { status: 'idle' };

export default function App() {
  const [file, setFile] = useState<File | null>(null);
  const [fileError, setFileError] = useState<string | null>(null);
  const [result, setResult] = useState<EngineState>(IDLE);
  const [activeSample, setActiveSample] = useState<string>();
  const abortRef = useRef<AbortController | null>(null);

  const loading = result.status === 'loading';

  const selectFile = (selected: File) => {
    const error = validateFile(selected);
    setFileError(error);
    setFile(error ? null : selected);
    setActiveSample(undefined);
    setResult(IDLE);
  };

  const clearFile = () => {
    abortRef.current?.abort();
    setFile(null);
    setFileError(null);
    setActiveSample(undefined);
    setResult(IDLE);
  };

  const run = async (target: File | null = file) => {
    if (!target) return;
    abortRef.current?.abort();
    const controller = new AbortController();
    abortRef.current = controller;

    setResult({ status: 'loading' });
    try {
      const { result: extracted, message } = await extractDocument('PaddleOcr', target, controller.signal);
      setResult({ status: 'success', result: extracted, message });
    } catch (err) {
      if (controller.signal.aborted) return;
      setResult(
        err instanceof ApiError
          ? { status: 'error', message: err.message, errors: err.errors }
          : { status: 'error', message: 'Something went wrong.', errors: [] },
      );
    }
  };

  const pickSample = async (name: string) => {
    const sample = await loadSample(name);
    setFile(sample);
    setFileError(null);
    setActiveSample(name);
    void run(sample);
  };

  return (
    <div className="min-h-screen">
      {/* Header */}
      <header style={{ background: 'white', borderBottom: '1px solid #e2e8f0' }}>
        <div className="mx-auto flex max-w-[1600px] items-center justify-between px-5 py-3">
          <div className="flex items-center gap-3">
            {/* Logo mark */}
            <div style={{
              width: 32, height: 32, borderRadius: 8,
              background: '#2563eb',
              display: 'flex', alignItems: 'center', justifyContent: 'center',
              color: 'white', fontWeight: 700, fontSize: 15, letterSpacing: '-0.5px',
              flexShrink: 0,
            }}>D</div>
            <div>
              <span className="font-semibold text-gray-900" style={{ fontSize: 15 }}>DoBis OCR</span>
              <span className="ml-2 hidden text-gray-400 sm:inline" style={{ fontSize: 13 }}>Document data extraction</span>
            </div>
          </div>
          <div className="flex items-center gap-3">
            <span className="hidden text-xs text-gray-400 sm:inline">API: {API_BASE_URL}</span>
            <span style={{
              fontSize: 11, fontWeight: 600, background: '#f0fdf4',
              color: '#16a34a', border: '1px solid #bbf7d0',
              borderRadius: 20, padding: '2px 8px',
            }}>UAE</span>
          </div>
        </div>
      </header>

      {/* Toolbar */}
      <div style={{ background: 'white', borderBottom: '1px solid #e2e8f0' }}>
        <div className="mx-auto flex max-w-[1600px] flex-wrap items-center gap-x-6 gap-y-2 px-5 py-2.5">
          <span className="text-sm text-gray-600"><span className="label mr-2">Engine</span>{ENGINES.PaddleOcr.label}</span>
          <div className="ml-auto flex items-center gap-3">
            {fileError && (
              <span className="flex items-center gap-1.5 rounded-md bg-red-50 px-3 py-1 text-xs text-red-700" role="alert">
                <svg width="12" height="12" viewBox="0 0 12 12" fill="currentColor"><circle cx="6" cy="6" r="6" opacity=".2"/><path d="M6 3.5v3M6 8h.01" stroke="currentColor" strokeWidth="1.2" strokeLinecap="round" fill="none"/></svg>
                {fileError}
              </span>
            )}
            {file && (
              <button type="button" onClick={clearFile} disabled={loading}
                className="text-xs text-gray-500 hover:text-gray-800 disabled:opacity-40">
                Clear
              </button>
            )}
            <button
              type="button"
              disabled={!file || loading}
              onClick={() => run()}
              style={{
                background: (!file || loading) ? '#94a3b8' : '#2563eb',
                color: 'white', borderRadius: 7, padding: '6px 20px',
                fontSize: 13, fontWeight: 600, cursor: (!file || loading) ? 'not-allowed' : 'pointer',
                display: 'flex', alignItems: 'center', gap: 8,
                transition: 'background .15s',
                border: 'none',
              }}
            >
              {loading && <span className="spinner" style={{ width: 14, height: 14 }} />}
              {loading ? 'Extracting…' : 'Extract'}
            </button>
          </div>
        </div>
      </div>

      {/* Main 3-column grid */}
      <main className="mx-auto grid max-w-[1600px] items-start gap-4 px-5 py-4
        lg:grid-cols-[260px_minmax(0,1fr)] xl:grid-cols-[260px_minmax(0,1fr)_minmax(0,1fr)]">

        {/* Col 1: Files */}
        <aside className="panel p-3 lg:row-span-2 xl:row-span-1">
          <UploadZone disabled={loading} onFileSelected={selectFile} />
          <div className="mt-4">
            <SampleGallery disabled={loading} active={activeSample} onPick={pickSample} />
          </div>
        </aside>

        {/* Col 2: Document preview */}
        <DocumentViewer file={file} />

        {/* Col 3: Results */}
        <div className="min-w-0 space-y-4">
          <ResultCard engine="PaddleOcr" state={result} />
        </div>
      </main>
    </div>
  );
}
