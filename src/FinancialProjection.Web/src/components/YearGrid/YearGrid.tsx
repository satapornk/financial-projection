import { Fragment } from 'react';
import { GridCell } from './GridCell';
import { SubTotalRow } from './SubTotalRow';
import { formatCurrency } from '../../utils/formatCurrency';
import type { GridRow } from '../../types';

const MONTH_LABELS = [
  'ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.',
  'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.',
];

function columnAmounts(rows: GridRow[]): number[] {
  return Array.from({ length: 12 }, (_, i) =>
    rows.reduce((sum, row) => sum + (row.entries[i]?.amount ?? 0), 0)
  );
}

interface YearGridProps {
  rows: GridRow[];
  onUpdateEntry: (lineItemId: number, month: number, amount: number) => Promise<void>;
  onDeleteItem?: (lineItemId: number, name: string) => void;
}

export function YearGrid({ rows, onUpdateEntry, onDeleteItem }: YearGridProps) {
  // Collect distinct subCategory keys in original order
  const seen = new Set<string>();
  const groupKeys: string[] = [];
  for (const row of rows) {
    const key = row.subCategory ?? '_none';
    if (!seen.has(key)) { seen.add(key); groupKeys.push(key); }
  }

  const groups: Record<string, GridRow[]> = {};
  for (const key of groupKeys) groups[key] = [];
  for (const row of rows) groups[row.subCategory ?? '_none'].push(row);

  const grandAmounts = columnAmounts(rows);

  return (
    <div className="year-grid-wrapper">
      <table className="year-grid">
        <thead>
          <tr>
            <th className="grid-col-name">รายการ</th>
            {MONTH_LABELS.map((m) => (
              <th key={m} className="grid-col-month">{m}</th>
            ))}
            <th className="grid-col-total">รวม</th>
            {onDeleteItem && <th className="grid-col-action" />}
          </tr>
        </thead>
        <tbody>
          {groupKeys.map((groupKey) => {
            const groupRows = groups[groupKey];
            const subLabel = groupKey === '_none' ? '' : groupKey;
            const subAmounts = columnAmounts(groupRows);
            const colSpan = 14 + (onDeleteItem ? 1 : 0);

            return (
              <Fragment key={groupKey}>
                {subLabel && (
                  <tr className="subcat-header-row">
                    <td colSpan={colSpan}>{subLabel}</td>
                  </tr>
                )}

                {groupRows.map((row) => {
                  const rowTotal = row.entries.reduce((sum, e) => sum + e.amount, 0);
                  return (
                    <tr key={row.lineItemId} className="data-row">
                      <td className="grid-cell-name">{row.name}</td>
                      {row.entries.map((entry) => (
                        <GridCell
                          key={`${row.lineItemId}-${entry.month}`}
                          value={entry.amount}
                          onSave={(amount) => onUpdateEntry(row.lineItemId, entry.month, amount)}
                        />
                      ))}
                      <td className="grid-cell-total">
                        {rowTotal !== 0 ? formatCurrency(rowTotal) : ''}
                      </td>
                      {onDeleteItem && (
                        <td className="grid-cell-action">
                          {!row.isDefault && (
                            <button
                              type="button"
                              className="line-item-delete"
                              aria-label={`ลบ ${row.name}`}
                              onClick={() => onDeleteItem(row.lineItemId, row.name)}
                            >
                              ✕
                            </button>
                          )}
                        </td>
                      )}
                    </tr>
                  );
                })}

                {subLabel && (
                  <SubTotalRow
                    label={`รวม ${subLabel}`}
                    amounts={subAmounts}
                  />
                )}
              </Fragment>
            );
          })}

          <SubTotalRow
            label="รวมทั้งหมด"
            amounts={grandAmounts}
            isGrandTotal
          />
        </tbody>
      </table>
    </div>
  );
}
