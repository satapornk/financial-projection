type CardVariant = 'green' | 'rose' | 'blue' | 'amber' | 'orange' | 'indigo' | 'teal'

interface Props {
  label: string;
  value: number | null;
  asPercent?: boolean;
  colorSign?: boolean;
  variant?: CardVariant;
}

function fmt(value: number, asPercent: boolean): string {
  if (asPercent) return `${(value * 100).toFixed(2)}%`;
  return value.toLocaleString('th-TH', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

export default function RatioCard({ label, value, asPercent = false, colorSign = false, variant }: Props) {
  const display = value === null ? '—' : fmt(value, asPercent);

  const variantClass = variant ? ` ratio-card--${variant}` : '';
  let valueClass = '';
  if (colorSign && value !== null) {
    valueClass = value >= 0 ? ' ratio-card-value--positive' : ' ratio-card-value--negative';
  }

  return (
    <div className={`ratio-card${variantClass}`}>
      <span className="ratio-card-label">{label}</span>
      <span className={`ratio-card-value${valueClass}`}>{display}</span>
    </div>
  );
}
