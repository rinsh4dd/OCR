import type { DocumentExtractionResult } from '../types/ocr';
import { DOCUMENT_TYPE_LABELS, formatDuration, formatPercent, formatValue, toLabel } from '../utils/format';

const normalize = (v: string | undefined) => (v ?? '').trim().toUpperCase();

/** Field-by-field comparison of both engines. */
export function ComparisonTable({ paddle, tesseract }: { paddle: DocumentExtractionResult; tesseract: DocumentExtractionResult }) {
  const keys = [...new Set([...Object.keys(paddle.fields), ...Object.keys(tesseract.fields)])];
  const matches = keys.filter((k) => normalize(paddle.fields[k]) === normalize(tesseract.fields[k])).length;

  const meta: [string, string, string][] = [
    ['Document type', DOCUMENT_TYPE_LABELS[paddle.documentType], DOCUMENT_TYPE_LABELS[tesseract.documentType]],
    ['Confidence / time', `${formatPercent(paddle.averageConfidence)} / ${formatDuration(paddle.elapsedMilliseconds)}`, `${formatPercent(tesseract.averageConfidence)} / ${formatDuration(tesseract.elapsedMilliseconds)}`],
  ];

  return (
    <section className="panel">
      <header className="panel-head">
        <h2 className="font-semibold">Comparison</h2>
        <span className="text-gray-600">{matches} of {keys.length} fields match</span>
      </header>
      <div className="overflow-x-auto">
        <table className="w-full">
          <thead className="bg-gray-50 text-left text-xs text-gray-600">
            <tr>
              <th className="px-4 py-2 font-semibold">Field</th>
              <th className="px-4 py-2 font-semibold">PaddleOCR</th>
              <th className="px-4 py-2 font-semibold">Tesseract</th>
              <th className="px-4 py-2 font-semibold">Result</th>
            </tr>
          </thead>
          <tbody>
            {meta.map(([label, a, b]) => (
              <tr key={label} className="border-t border-gray-100 text-gray-600">
                <td className="px-4 py-1.5">{label}</td>
                <td className="px-4 py-1.5">{a}</td>
                <td className="px-4 py-1.5">{b}</td>
                <td />
              </tr>
            ))}
            {keys.map((key) => {
              const same = normalize(paddle.fields[key]) === normalize(tesseract.fields[key]);
              return (
                <tr key={key} className={`border-t border-gray-100 ${same ? '' : 'bg-amber-50'}`}>
                  <td className="px-4 py-1.5 text-gray-600">{toLabel(key)}</td>
                  <td className="px-4 py-1.5">{formatValue(paddle.fields[key]) ?? '-'}</td>
                  <td className="px-4 py-1.5">{formatValue(tesseract.fields[key]) ?? '-'}</td>
                  <td className={`px-4 py-1.5 ${same ? 'text-gray-500' : 'font-medium text-amber-800'}`}>{same ? 'Same' : 'Different'}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>
    </section>
  );
}
