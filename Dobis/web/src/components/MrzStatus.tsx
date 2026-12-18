import type { MrzValidation } from '../types/ocr';
import { toLabel } from '../utils/format';

export function MrzStatus({ validation }: { validation: MrzValidation }) {
  const ok = validation.isValid;
  return (
    <div className={`mb-3 rounded border px-3 py-2 ${ok ? 'border-green-200 bg-green-50' : 'border-amber-200 bg-amber-50'}`}>
      <p className={ok ? 'text-green-800' : 'text-amber-800'}>
        <span className="font-semibold">{ok ? 'MRZ verified.' : 'MRZ check failed.'}</span>{' '}
        {ok ? 'All check digits match.' : `Check: ${validation.failedChecks.map(toLabel).join(', ')}.`}
      </p>
      <pre className="mt-1.5 overflow-x-auto font-mono text-xs text-gray-700">{validation.mrzLines.join('\n')}</pre>
    </div>
  );
}
