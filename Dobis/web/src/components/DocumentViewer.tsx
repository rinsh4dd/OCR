import { useEffect, useMemo } from 'react';
import { formatFileSize } from '../utils/format';

/** Shows the selected file: images and PDFs inline; other formats get a short note and a download link. */
export function DocumentViewer({ file }: { file: File | null }) {
  const url = useMemo(() => (file ? URL.createObjectURL(file) : null), [file]);
  useEffect(() => () => {
    if (url) URL.revokeObjectURL(url);
  }, [url]);

  const ext = file ? file.name.slice(file.name.lastIndexOf('.') + 1).toLowerCase() : '';
  const isImage = !!file && /^image\/(jpeg|png|gif|webp|bmp|avif)$/.test(file.type);
  const isPdf = ext === 'pdf';

  return (
    <section className="panel flex flex-col">
      <header className="panel-head">
        <h2 className="truncate font-semibold text-gray-800" style={{ fontSize: 13 }} title={file?.name}>
          {file ? file.name : 'Preview'}
        </h2>
        {file && url && (
          <div className="flex items-center gap-3" style={{ fontSize: 12 }}>
            <span className="text-gray-400">{formatFileSize(file.size)}</span>
            <a href={url} target="_blank" rel="noreferrer" download={isImage || isPdf ? undefined : file.name}
              style={{ color: '#2563eb', textDecoration: 'none', fontWeight: 500 }}
              onMouseEnter={(e) => ((e.target as HTMLElement).style.textDecoration = 'underline')}
              onMouseLeave={(e) => ((e.target as HTMLElement).style.textDecoration = 'none')}>
              {isImage || isPdf ? 'Open in new tab ↗' : 'Download'}
            </a>
          </div>
        )}
      </header>

      <div className="flex min-h-[420px] flex-1 items-start justify-center bg-gray-50 p-3">
        {!file && (
          <div className="self-center text-center" style={{ color: '#94a3b8' }}>
            <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="currentColor"
              strokeWidth="1" style={{ margin: '0 auto 8px', display: 'block', opacity: .4 }}>
              <rect x="3" y="3" width="18" height="18" rx="2"/>
              <path d="M7 7h10M7 11h8M7 15h5"/>
            </svg>
            <p style={{ fontSize: 13 }}>Upload a file or choose a sample</p>
          </div>
        )}

        {file && url && isImage && (
          <img src={url} alt={file.name} className="max-h-[75vh] w-full rounded border border-gray-200 bg-white object-contain" />
        )}

        {file && url && isPdf && <iframe src={url} title={file.name} className="h-[75vh] w-full rounded border border-gray-200 bg-white" />}

        {file && !isImage && !isPdf && (
          <div className="self-center text-center text-gray-600">
            <p className="font-medium text-gray-800">{ext.toUpperCase()} file</p>
            <p className="mt-1">The browser can't preview this format. After extraction, the full text is in the Text tab.</p>
          </div>
        )}
      </div>
    </section>
  );
}
