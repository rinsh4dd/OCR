import { SAMPLES } from '../data/samples';

interface SampleGalleryProps {
  disabled?: boolean;
  active?: string;
  onPick: (file: string) => void;
}

const GROUPS = ['Personal', 'Business', 'Other formats'] as const;

const EXT_COLOR: Record<string, { bg: string; color: string }> = {
  pdf:  { bg: '#fef2f2', color: '#dc2626' },
  png:  { bg: '#eff6ff', color: '#2563eb' },
  jpg:  { bg: '#eff6ff', color: '#2563eb' },
  jpeg: { bg: '#eff6ff', color: '#2563eb' },
  docx: { bg: '#eff6ff', color: '#1d4ed8' },
  xlsx: { bg: '#f0fdf4', color: '#16a34a' },
};

export function SampleGallery({ disabled, active, onPick }: SampleGalleryProps) {
  return (
    <div>
      <p className="label mb-2">Sample documents</p>
      <div className="space-y-3">
        {GROUPS.map((group) => (
          <div key={group}>
            <p style={{ fontSize: 11, color: '#94a3b8', fontWeight: 600, textTransform: 'uppercase', letterSpacing: '.04em', marginBottom: 4 }}>{group}</p>
            <ul style={{ borderRadius: 6, border: '1px solid #e2e8f0', overflow: 'hidden' }}>
              {SAMPLES.filter((s) => s.group === group).map((s) => {
                const ext = s.file.split('.').pop()!.toLowerCase();
                const badge = EXT_COLOR[ext] ?? { bg: '#f1f5f9', color: '#475569' };
                const isActive = active === s.file;
                return (
                  <li key={s.file} style={{ borderBottom: '1px solid #f1f5f9' }}>
                    <button
                      type="button"
                      disabled={disabled}
                      onClick={() => onPick(s.file)}
                      style={{
                        display: 'flex', width: '100%', alignItems: 'center',
                        justifyContent: 'space-between', gap: 8,
                        padding: '6px 10px', textAlign: 'left',
                        background: isActive ? '#eff6ff' : 'white',
                        cursor: disabled ? 'not-allowed' : 'pointer',
                        opacity: disabled ? 0.6 : 1,
                        transition: 'background .1s',
                      }}
                      onMouseEnter={(e) => { if (!isActive && !disabled) (e.currentTarget as HTMLButtonElement).style.background = '#f8fafc'; }}
                      onMouseLeave={(e) => { (e.currentTarget as HTMLButtonElement).style.background = isActive ? '#eff6ff' : 'white'; }}
                    >
                      <span style={{
                        fontSize: 12.5, color: isActive ? '#2563eb' : '#334155',
                        fontWeight: isActive ? 600 : 400, overflow: 'hidden',
                        textOverflow: 'ellipsis', whiteSpace: 'nowrap',
                      }}>{s.title}</span>
                      <span style={{
                        fontSize: 10, fontWeight: 700, padding: '1px 5px',
                        borderRadius: 4, flexShrink: 0,
                        background: badge.bg, color: badge.color,
                      }}>{ext.toUpperCase()}</span>
                    </button>
                  </li>
                );
              })}
            </ul>
          </div>
        ))}
      </div>
    </div>
  );
}
