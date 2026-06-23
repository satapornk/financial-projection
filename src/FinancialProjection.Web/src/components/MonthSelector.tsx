import { useLocale } from '../stores/useLocale'
import type { TranslationKey } from '../i18n/translations'

interface Props {
  year: number
  month: number
  onChange: (year: number, month: number) => void
}

export function MonthSelector({ year, month, onChange }: Props) {
  const { t } = useLocale()

  function prev() {
    if (month === 1) onChange(year - 1, 12)
    else onChange(year, month - 1)
  }

  function next() {
    if (month === 12) onChange(year + 1, 1)
    else onChange(year, month + 1)
  }

  const monthKey = `month.${month}` as TranslationKey

  return (
    <div className="month-selector">
      <button type="button" className="month-nav-btn" onClick={prev} aria-label="Previous month">
        ‹
      </button>
      <span className="month-label">
        {t(monthKey)} {year}
      </span>
      <button type="button" className="month-nav-btn" onClick={next} aria-label="Next month">
        ›
      </button>
    </div>
  )
}
