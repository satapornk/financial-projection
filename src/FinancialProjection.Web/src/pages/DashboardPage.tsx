import { useState } from 'react';
import RatioCards from '../components/RatioCards/RatioCards';
import { TrendChart } from '../components/Charts/TrendChart';
import { NetWorthChart } from '../components/Charts/NetWorthChart';
import { useDashboardTrend } from '../hooks/useDashboardTrend';

const currentYear = new Date().getFullYear();

// Year options: current year back 5 years + "All"
const YEAR_OPTIONS: Array<number | 'all'> = [
  ...Array.from({ length: 6 }, (_, i) => currentYear - i),
  'all',
];

export function DashboardPage() {
  const [filter, setFilter] = useState<number | 'all'>(currentYear);

  const { data, isLoading, error } = useDashboardTrend(filter);

  const ratioYear = filter === 'all' ? currentYear : filter;

  return (
    <div className="dashboard-page">
      <div className="page-header">
        <h1 className="page-title">Dashboard</h1>
        <p className="page-subtitle">ภาพรวมการเงินของคุณ</p>
      </div>

      {/* Year filter */}
      <div className="dashboard-controls">
        <label htmlFor="dashboard-year-filter" className="filter-label">
          แสดงข้อมูลปี:
        </label>
        <select
          id="dashboard-year-filter"
          className="year-select"
          value={filter === 'all' ? 'all' : String(filter)}
          onChange={(e) =>
            setFilter(e.target.value === 'all' ? 'all' : Number(e.target.value))
          }
        >
          {YEAR_OPTIONS.map((opt) => (
            <option key={opt} value={String(opt)}>
              {opt === 'all' ? 'ทุกปี' : opt}
            </option>
          ))}
        </select>
      </div>

      {/* Row 1: Ratio Cards (latest month of selected year) */}
      <section className="dashboard-section">
        <RatioCards year={ratioYear} />
      </section>

      {/* Row 2: Main trend chart */}
      <section className="dashboard-section dashboard-card">
        <h2 className="section-title">
          {filter === 'all' ? 'แนวโน้มรายปี' : `แนวโน้มรายเดือน ปี ${filter}`}
        </h2>
        {isLoading && <p className="status-msg">กำลังโหลด...</p>}
        {error    && <p className="status-msg error">{error}</p>}
        {!isLoading && !error && data && (
          <TrendChart
            data={data}
            title={filter === 'all' ? 'Income / Expenses / Assets / Debts (รายปี)' : undefined}
          />
        )}
      </section>

      {/* Row 3: Net Worth progression */}
      <section className="dashboard-section dashboard-card">
        <h2 className="section-title">Net Worth</h2>
        {!isLoading && !error && data && <NetWorthChart data={data} />}
      </section>
    </div>
  );
}
