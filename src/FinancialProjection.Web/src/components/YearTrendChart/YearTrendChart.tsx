import { useState } from 'react'
import ReactApexChart from 'react-apexcharts'
import type { ApexOptions } from 'apexcharts'

type ChartSeries = { name: string; data: number[] }[]
import type { GridRow, Tab } from '../../types'
import { useLocale } from '../../stores/useLocale'
import type { TranslationKey } from '../../i18n/translations'

const MONTHS = [1,2,3,4,5,6,7,8,9,10,11,12]

const SUBCAT_COLORS: Record<string, string> = {
  Fixed:      '#0d9488',
  Variable:   '#f59e0b',
  Investment: '#6366f1',
  Saving:     '#14b8a6',
}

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

function monthTotal(rows: GridRow[], month: number, subcatKey: string | 'all') {
  return rows
    .filter((r) => subcatKey === 'all' || rowGroupKey(r) === subcatKey)
    .reduce((sum, r) => {
      const e = r.entries.find((e) => e.month === month)
      return sum + (e?.amount ?? 0)
    }, 0)
}

function rowGroupKey(row: GridRow) {
  return row.subCategoryId === null ? `legacy:${row.subCategory ?? '_null'}` : `id:${row.subCategoryId}`
}

function rowGroupLabel(row: GridRow, tab: Tab, t: (key: TranslationKey) => string) {
  if (row.subCategoryName) return row.subCategoryName
  if (!row.subCategory) return t(`tab.${tab.toLowerCase()}` as TranslationKey)
  return t(subcatKey(row.subCategory, tab))
}

interface Props {
  rows: GridRow[]
  tab: Tab
}

export function YearTrendChart({ rows, tab }: Props) {
  const { t } = useLocale()
  const [selectedSubcat, setSelectedSubcat] = useState<string>('all')

  const subcats = Array.from(
    rows.reduce((map, row) => {
      const key = rowGroupKey(row)
      if (!map.has(key)) {
        map.set(key, {
          key,
          label: rowGroupLabel(row, tab, t),
          colorKey: row.subCategory ?? key,
        })
      }
      return map
    }, new Map<string, { key: string; label: string; colorKey: string }>())
      .values()
  ).filter((g) => g.key !== 'legacy:_null')
  const hasSubcats = subcats.length > 0
  const activeSubcat = selectedSubcat !== 'all' && subcats.some((sc) => sc.key === selectedSubcat)
    ? selectedSubcat
    : 'all'

  const monthLabels = MONTHS.map((m) => t(`month.s.${m}` as TranslationKey))

  let series: ChartSeries
  let stacked = false
  let colors: string[]

  if (hasSubcats && activeSubcat === 'all') {
    stacked = true
    series = subcats.map((sc) => ({
      name: sc.label,
      data: MONTHS.map((m) => monthTotal(rows, m, sc.key)),
    }))
    colors = subcats.map((sc) => SUBCAT_COLORS[sc.colorKey] ?? '#94a3b8')
  } else {
    const selected = subcats.find((sc) => sc.key === activeSubcat)
    series = [{
      name: hasSubcats && activeSubcat !== 'all'
        ? selected?.label ?? t(`tab.${tab.toLowerCase()}` as TranslationKey)
        : t(`tab.${tab.toLowerCase()}` as TranslationKey),
      data: MONTHS.map((m) => monthTotal(rows, m, hasSubcats ? (activeSubcat === 'all' ? 'all' : activeSubcat) : 'all')),
    }]
    colors = hasSubcats && activeSubcat !== 'all'
      ? [SUBCAT_COLORS[selected?.colorKey ?? activeSubcat] ?? '#0d9488']
      : ['#0d9488']
  }

  const options: ApexOptions = {
    chart: {
      type: 'bar',
      stacked,
      toolbar: { show: false },
      zoom: { enabled: false },
      fontFamily: '"Noto Sans Thai", system-ui, sans-serif',
    },
    plotOptions: {
      bar: { borderRadius: 4, columnWidth: '60%' },
    },
    xaxis: {
      categories: monthLabels,
      labels: { style: { fontSize: '12px', colors: '#8896b0' } },
      axisBorder: { show: false },
      axisTicks: { show: false },
    },
    yaxis: {
      labels: {
        style: { fontSize: '11px', colors: ['#8896b0'] },
        formatter: (v) => {
          if (v >= 1_000_000) return `${(v/1_000_000).toFixed(1)}M`
          if (v >= 1_000) return `${(v/1_000).toFixed(0)}K`
          return String(v)
        },
      },
    },
    tooltip: {
      y: { formatter: (v) => `฿${v.toLocaleString('th-TH', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}` },
    },
    legend: { position: 'bottom', fontSize: '12px' },
    colors,
    grid: {
      borderColor: '#d1ece8',
      strokeDashArray: 4,
      xaxis: { lines: { show: false } },
    },
    dataLabels: { enabled: false },
    noData: { text: t('label.noData'), style: { color: '#8896b0' } },
  }

  return (
    <div className="year-trend-card">
      <div className="year-trend-header">
        <span className="year-trend-title">{t('label.trendTitle')}</span>
        {hasSubcats && (
          <div className="subcat-filter" role="group">
            <button
              type="button"
              className={`subcat-filter-btn${activeSubcat === 'all' ? ' active' : ''}`}
              onClick={() => setSelectedSubcat('all')}
            >
              {t('subcat.all')}
            </button>
            {subcats.map((sc) => (
              <button
                key={sc.key}
                type="button"
                className={`subcat-filter-btn${activeSubcat === sc.key ? ' active' : ''}`}
                onClick={() => setSelectedSubcat(sc.key)}
              >
                {sc.label}
              </button>
            ))}
          </div>
        )}
      </div>
      <ReactApexChart
        type="bar"
        series={series}
        options={options}
        height={260}
      />
    </div>
  )
}
