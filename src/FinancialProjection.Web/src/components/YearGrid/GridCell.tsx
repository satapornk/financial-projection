import { useState, useEffect } from 'react';

interface GridCellProps {
  value: number;
  onSave: (value: number) => Promise<void>;
}

export function GridCell({ value, onSave }: GridCellProps) {
  const [input, setInput] = useState(value === 0 ? '' : String(value));
  const [saving, setSaving] = useState(false);

  // Sync display when value is reset externally (e.g. year/tab change → full re-mount via key)
  useEffect(() => {
    setInput(value === 0 ? '' : String(value));
  }, [value]);

  async function handleBlur() {
    const parsed = parseFloat(input);
    const newValue = isNaN(parsed) ? 0 : Math.round(parsed * 100) / 100;
    if (newValue === value) return;
    setSaving(true);
    try {
      await onSave(newValue);
    } finally {
      setSaving(false);
    }
  }

  return (
    <td className={`grid-cell${saving ? ' saving' : ''}`}>
      <input
        type="number"
        className="grid-cell-input"
        value={input}
        onChange={(e) => setInput(e.target.value)}
        onFocus={(e) => e.target.select()}
        onBlur={handleBlur}
        onKeyDown={(e) => e.key === 'Enter' && e.currentTarget.blur()}
        min={0}
        step={0.01}
        placeholder="0"
      />
    </td>
  );
}
