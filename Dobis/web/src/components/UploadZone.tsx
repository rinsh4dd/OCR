import { useRef, useState } from 'react';
import { ALLOWED_EXTENSIONS } from '../api/ocrApi';

interface UploadZoneProps {
  disabled?: boolean;
  onFileSelected: (file: File) => void;
}

export function UploadZone({ disabled, onFileSelected }: UploadZoneProps) {
  const inputRef = useRef<HTMLInputElement>(null);
  const [dragging, setDragging] = useState(false);

  const pick = (files: FileList | null) => {
    if (!disabled && files && files.length > 0) onFileSelected(files[0]);
  };

  return (
    <div
      role="button"
      tabIndex={0}
      aria-disabled={disabled}
      onClick={() => !disabled && inputRef.current?.click()}
      onKeyDown={(e) => (e.key === 'Enter' || e.key === ' ') && !disabled && inputRef.current?.click()}
      onDragOver={(e) => { e.preventDefault(); setDragging(true); }}
      onDragLeave={() => setDragging(false)}
      onDrop={(e) => { e.preventDefault(); setDragging(false); pick(e.dataTransfer.files); }}
      style={{
        border: `2px dashed ${dragging ? '#2563eb' : '#cbd5e1'}`,
        borderRadius: 8,
        padding: '20px 12px',
        textAlign: 'center',
        cursor: disabled ? 'not-allowed' : 'pointer',
        background: dragging ? '#eff6ff' : '#fafafa',
        opacity: disabled ? 0.6 : 1,
        transition: 'border-color .15s, background .15s',
      }}
    >
      <div style={{ marginBottom: 8 }}>
        <svg width="28" height="28" viewBox="0 0 24 24" fill="none"
          stroke={dragging ? '#2563eb' : '#94a3b8'}
          strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round"
          style={{ margin: '0 auto', display: 'block' }}>
          <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/>
          <polyline points="17 8 12 3 7 8"/>
          <line x1="12" y1="3" x2="12" y2="15"/>
        </svg>
      </div>
      <p style={{ fontWeight: 600, fontSize: 13, color: '#334155', marginBottom: 2 }}>
        Drop file or <span style={{ color: '#2563eb' }}>browse</span>
      </p>
      <p style={{ fontSize: 11, color: '#94a3b8' }}>PDF · Images · Word · Excel · Text · max 20 MB</p>
      <input
        ref={inputRef}
        type="file"
        hidden
        accept={ALLOWED_EXTENSIONS.join(',')}
        onChange={(e) => { pick(e.target.files); e.target.value = ''; }}
      />
    </div>
  );
}
