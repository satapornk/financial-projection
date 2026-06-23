import { useState } from 'react'
import type { GridRow, Tab, FinancialSubCategory } from '../../types'
import { MonthItemRow } from './MonthItemRow'
import { useLocale } from '../../stores/useLocale'
import type { TranslationKey } from '../../i18n/translations'

const SUBCAT_KEY: Record<string, TranslationKey> = {
  Fixed:      'subcat.fixed',
  Variable:   'subcat.variable',
  Investment: 'subcat.investment',
  Saving:     'subcat.saving',
}

function subcatKey(subcat: string, tab: Tab): TranslationKey {
  if (tab === 'Income') {
    if (subcat === 'Fixed') return 'income.subcat.fixed'
    if (subcat === 'Variable') return 'income.subcat.variable'
  }
  return SUBCAT_KEY[subcat]
}

function fmt(n: number) {
  return n.toLocaleString('th-TH', { minimumFractionDigits: 0, maximumFractionDigits: 2 })
}

interface Props {
  rows: GridRow[]
  month: number
  tab: Tab
  subCategories: FinancialSubCategory[]
  onUpdateEntry: (lineItemId: number, month: number, amount: number, note?: string) => Promise<void>
  onDeleteItem: (lineItemId: number, name: string) => void
  onEditItem: (lineItemId: number, name: string, subCategoryId: number | null) => Promise<void>
}

export function MonthView({ rows, month, tab, subCategories, onUpdateEntry, onDeleteItem, onEditItem }: Props) {
  const { t } = useLocale()
  const [collapsed, setCollapsed] = useState<Set<string>>(new Set())

  function toggleGroup(key: string) {
    setCollapsed(prev => {
      const next = new Set(prev)
      if (next.has(key)) {
        next.delete(key)
      } else {
        next.add(key)
      }
      return next
    })
  }

  const monthTotal = rows.reduce((sum, row) => {
    const e = row.entries.find((e) => e.month === month)
    return sum + (e?.amount ?? 0)
  }, 0)

  const knownGroups = subCategories
    .map((subcat) => ({
      key: String(subcat.id),
      label: subcat.name,
      items: rows.filter((r) => r.subCategoryId === subcat.id),
    }))
    .filter((g) => g.items.length > 0)

  const unlinkedRows = rows.filter((r) => r.subCategoryId === null)
  const legacyGroups = Array.from(new Set(unlinkedRows.map((r) => r.subCategory ?? '_null')))
    .map((legacy) => {
      const legacyValue = legacy === '_null' ? null : legacy
      const tabKey = `tab.${tab.toLowerCase()}` as TranslationKey
      return {
        key: legacy,
        label: legacyValue ? t(subcatKey(legacyValue, tab)) : t(tabKey),
        items: unlinkedRows.filter((r) => r.subCategory === legacyValue),
      }
    })

  const groups = [...knownGroups, ...legacyGroups]

  if (rows.length === 0) {
    return (
      <div className="month-view">
        <p className="status-msg">{t('label.noData')}</p>
      </div>
    )
  }

  return (
    <div className="month-view">
      {groups.map(({ key, label, items }) => {
        const groupTotal = items.reduce((sum, row) => {
          const e = row.entries.find((e) => e.month === month)
          return sum + (e?.amount ?? 0)
        }, 0)

        const isCollapsed = collapsed.has(key)

        return (
          <div key={key} className={`month-view-group${isCollapsed ? ' collapsed' : ''}`}>
            <div
              className="month-view-group-header"
              role="button"
              tabIndex={0}
              aria-expanded={!isCollapsed ? 'true' : 'false'}
              onClick={() => toggleGroup(key)}
              onKeyDown={(e) => e.key === 'Enter' || e.key === ' ' ? toggleGroup(key) : undefined}
            >
              <span className="month-view-group-label">{label}</span>
              <span className="month-view-group-header-right">
                <span className="month-view-group-total num">{fmt(groupTotal)}</span>
                <svg
                  className={`month-view-chevron${isCollapsed ? ' collapsed' : ''}`}
                  width="14" height="14" viewBox="0 0 14 14"
                  fill="none" stroke="currentColor" strokeWidth="2"
                >
                  <polyline points="3,5 7,9 11,5" />
                </svg>
              </span>
            </div>
            {!isCollapsed && items.map((row) => (
              <MonthItemRow
                key={row.lineItemId}
                row={row}
                month={month}
                subCategories={subCategories}
                onUpdate={onUpdateEntry}
                onDelete={onDeleteItem}
                onEdit={onEditItem}
              />
            ))}
          </div>
        )
      })}

      <div className="month-view-total">
        <span className="month-view-total-label">{t('label.monthTotal')}</span>
        <span className="month-view-total-value num">{fmt(monthTotal)}</span>
      </div>
    </div>
  )
}
