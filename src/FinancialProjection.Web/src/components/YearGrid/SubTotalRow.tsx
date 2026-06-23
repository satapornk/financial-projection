import { formatCurrency } from '../../utils/formatCurrency';

interface SubTotalRowProps {
  label: string;
  amounts: number[]; // 12 values, one per month
  isGrandTotal?: boolean;
}

export function SubTotalRow({ label, amounts, isGrandTotal = false }: SubTotalRowProps) {
  const total = amounts.reduce((sum, a) => sum + a, 0);

  return (
    <tr className={`subtotal-row${isGrandTotal ? ' grand-total' : ''}`}>
      <td className="subtotal-label">{label}</td>
      {amounts.map((amount, idx) => (
        <td key={idx} className="subtotal-cell">
          {amount !== 0 ? formatCurrency(amount) : ''}
        </td>
      ))}
      <td className="subtotal-cell total-col">{total !== 0 ? formatCurrency(total) : ''}</td>
    </tr>
  );
}
