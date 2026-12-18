import { formatValue, toLabel } from '../utils/format';

export function FieldsTable({ fields }: { fields: Record<string, string> }) {
  const entries = Object.entries(fields);

  if (entries.length === 0) {
    return <p className="py-3 text-gray-500">No labelled fields found. See the Text tab for everything that was read.</p>;
  }

  return (
    <table className="w-full">
      <tbody>
        {entries.map(([key, value]) => {
          // Red only when something is wrong: an expired document or totals that don't add up.
          const bad = (key === 'isExpired' && value === 'true') || (key === 'amountsVerified' && value === 'false');
          return (
            <tr key={key} className="border-b border-gray-100 last:border-0">
              <th scope="row" className="w-2/5 py-1.5 pr-3 text-left align-top font-normal text-gray-600">{toLabel(key)}</th>
              <td className={`py-1.5 break-words ${bad ? 'font-medium text-red-700' : ''}`}>{formatValue(value) || '-'}</td>
            </tr>
          );
        })}
      </tbody>
    </table>
  );
}
