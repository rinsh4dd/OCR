import { ENGINES } from '../api/ocrApi';
import type { OcrEngine } from '../types/ocr';

export type EngineMode = OcrEngine | 'Both';

const OPTIONS: { value: EngineMode; label: string }[] = [
  { value: 'PaddleOcr', label: ENGINES.PaddleOcr.label },
  { value: 'Tesseract', label: ENGINES.Tesseract.label },
  { value: 'Both', label: 'Compare both' },
];

interface EngineSelectorProps {
  value: EngineMode;
  disabled?: boolean;
  onChange: (mode: EngineMode) => void;
}

/** Inline radio group for the toolbar. */
export function EngineSelector({ value, disabled, onChange }: EngineSelectorProps) {
  return (
    <fieldset disabled={disabled} className="flex flex-wrap items-center gap-x-4 gap-y-1">
      <legend className="label float-left mr-1">Engine</legend>
      {OPTIONS.map((o) => (
        <label key={o.value} className="flex cursor-pointer items-center gap-1.5">
          <input
            type="radio"
            name="engine"
            value={o.value}
            checked={value === o.value}
            onChange={() => onChange(o.value)}
            className="accent-brand"
          />
          {o.label}
        </label>
      ))}
    </fieldset>
  );
}
