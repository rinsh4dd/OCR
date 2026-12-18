import { useState } from 'react';
import { ENGINES } from '../api/ocrApi';
import type { EngineState, OcrEngine } from '../types/ocr';
import { DOCUMENT_TYPE_LABELS, formatDuration, formatPercent, toLabel } from '../utils/format';
import { FieldsTable } from './FieldsTable';
import { MrzStatus } from './MrzStatus';

type Tab = 'details' | 'text' | 'json';

export function ResultCard({ engine, state }: { engine: OcrEngine; state: EngineState }) {
  const [tab, setTab] = useState<Tab>('details');
  const [copied, setCopied] = useState(false);

  return (
    <section className="panel" aria-busy={state.status === 'loading'}>
      <header className="panel-head">
        <h2 className="font-semibold">{ENGINES[engine].label}</h2>
        {state.status === 'success' && (
          <p className="text-xs text-gray-600">
            <span className="font-semibold text-gray-900">{DOCUMENT_TYPE_LABELS[state.result.documentType]}</span>
            {' · '}{state.result.fileFormat}
            {state.result.pageCount > 1 && ` · ${state.result.pageCount} pages`}
            {' · '}{formatPercent(state.result.averageConfidence)} confidence
            {' · '}{formatDuration(state.result.elapsedMilliseconds)}
          </p>
        )}
      </header>

      {state.status === 'idle' && (
        <div style={{ padding: '32px 16px', textAlign: 'center', color: '#94a3b8' }}>
          <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="currentColor"
            strokeWidth="1.3" style={{ margin: '0 auto 8px', display: 'block', opacity: .5 }}>
            <rect x="3" y="3" width="18" height="18" rx="2"/>
            <path d="M7 8h10M7 12h6"/>
          </svg>
          <p style={{ fontSize: 13 }}>Select a file or sample, then click Extract.</p>
        </div>
      )}

      {state.status === 'loading' && (
        <div style={{ padding: '36px 16px', textAlign: 'center' }} role="status">
          <div className="spinner" style={{ margin: '0 auto 10px' }} />
          <p style={{ fontSize: 13, color: '#64748b' }}>Processing document…</p>
        </div>
      )}

      {state.status === 'error' && (
        <div className="m-4 rounded border border-red-200 bg-red-50 px-3 py-2 text-red-800" role="alert">
          <p className="font-medium">{state.message}</p>
          {state.errors.length > 0 && !(state.errors.length === 1 && state.errors[0] === state.message) && (
            <ul className="mt-1 list-disc pl-5">{state.errors.map((e) => <li key={e}>{e}</li>)}</ul>
          )}
        </div>
      )}

      {state.status === 'success' && (
        <>
          <nav className="flex border-b border-gray-200 px-2" role="tablist">
            {(['details', 'text', 'json'] as const).map((t) => (
              <button
                key={t}
                type="button"
                role="tab"
                aria-selected={tab === t}
                onClick={() => setTab(t)}
                className="tab-btn"
              >
                {t === 'details' ? 'Details' : t === 'text' ? `Text (${state.result.lines.length})` : 'JSON'}
              </button>
            ))}
          </nav>

          {tab === 'details' && (
            <div className="p-4">
              {state.result.mrzValidation && <MrzStatus validation={state.result.mrzValidation} />}
              <FieldsTable fields={state.result.fields} />

              {state.result.missingFields.length > 0 && (
                <p className="mt-3 border-t border-gray-200 pt-3 text-gray-600">
                  <span className="font-medium text-gray-800">Not found: </span>
                  {state.result.missingFields.map(toLabel).join(', ')}
                </p>
              )}

              {Object.keys(state.result.additionalFields).length > 0 && (
                <div className="mt-3 border-t border-gray-200 pt-3">
                  <p className="label mb-1">Other fields</p>
                  <FieldsTable fields={state.result.additionalFields} />
                </div>
              )}
            </div>
          )}

          {tab === 'text' && (
            <table className="w-full font-mono text-xs">
              <tbody>
                {state.result.lines.map((line, i) => (
                  <tr key={i} className="border-b border-gray-100">
                    {state.result.pageCount > 1 && <td className="w-8 px-3 py-1 text-gray-400">{line.page}</td>}
                    <td className="px-3 py-1 break-all">{line.text}</td>
                    <td className={`w-12 px-3 py-1 text-right ${line.confidence < 0.6 ? 'text-red-700' : 'text-gray-500'}`}>
                      {formatPercent(line.confidence)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}

          {tab === 'json' && (
            <div className="p-4">
              <button
                type="button"
                onClick={async () => {
                  await navigator.clipboard.writeText(JSON.stringify(state.result, null, 2));
                  setCopied(true);
                  setTimeout(() => setCopied(false), 1500);
                }}
                className="mb-2 rounded border border-gray-300 bg-white px-2.5 py-1 text-xs hover:bg-gray-50"
              >
                {copied ? 'Copied' : 'Copy JSON'}
              </button>
              <pre className="max-h-[28rem] overflow-auto rounded border border-gray-200 bg-gray-50 p-3 font-mono text-xs">
                {JSON.stringify(state.result, null, 2)}
              </pre>
            </div>
          )}
        </>
      )}
    </section>
  );
}
