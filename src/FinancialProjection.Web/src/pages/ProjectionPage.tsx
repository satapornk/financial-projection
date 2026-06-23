import { useEffect } from 'react';
import ReactApexChart from 'react-apexcharts';
import type { ApexOptions } from 'apexcharts';
import { useProjection } from '../hooks/useProjection';
import { ProjectionForm } from '../components/ProjectionForm/ProjectionForm';
import { GoalCard } from '../components/ProjectionForm/GoalCard';
import type { ProjectionSettings } from '../types';

export function ProjectionPage() {
  const { settings, scenario, goal, isLoadingSettings, isCalculating, error, loadSettings, calculate } =
    useProjection();

  useEffect(() => {
    loadSettings();
  }, [loadSettings]);

  const startingNetWorth = scenario?.startingNetWorth ?? goal?.startingNetWorth ?? 0;

  const chartSeries = scenario
    ? [
        { name: 'Nominal Net Worth', data: scenario.nominal.map(Number) },
        { name: 'Real (Inflation-Adjusted)', data: scenario.real.map(Number) },
      ]
    : [];

  const chartOptions: ApexOptions = {
    chart:  { type: 'line', toolbar: { show: false }, zoom: { enabled: false } },
    xaxis:  { categories: scenario?.labels ?? [] },
    yaxis:  { labels: { formatter: (v) => `฿${v.toLocaleString('th-TH')}` } },
    stroke: { curve: 'smooth', width: 2 },
    legend: { position: 'bottom' },
    tooltip: {
      y: { formatter: (v) => `฿${v.toLocaleString('th-TH', { minimumFractionDigits: 2 })}` },
    },
    colors: ['#3b82f6', '#f97316'],
    noData: { text: 'กด "คำนวณ" เพื่อดูผลลัพธ์' },
  };

  return (
    <div className="projection-page">
      <div className="page-header">
        <h1 className="page-title">Financial Projection</h1>
        <p className="page-subtitle">ฉายภาพการเงินในอนาคต</p>
      </div>

      {/* Settings form */}
      <section className="dashboard-section dashboard-card">
        <h2 className="section-title">ตั้งค่า Assumptions</h2>
        {isLoadingSettings ? (
          <p className="status-msg">กำลังโหลด...</p>
        ) : (
          <ProjectionForm
            initial={settings}
            startingNetWorth={startingNetWorth}
            isCalculating={isCalculating}
            onSubmit={(s: ProjectionSettings) => calculate(s)}
          />
        )}
        {error && <p className="status-msg error">{error}</p>}
      </section>

      {/* Scenario chart */}
      <section className="dashboard-section dashboard-card">
        <h2 className="section-title">Net Worth Projection (Nominal vs Real)</h2>
        <ReactApexChart
          type="line"
          series={chartSeries}
          options={chartOptions}
          height={320}
        />
      </section>

      {/* Goal card */}
      <section className="dashboard-section">
        {goal ? (
          <GoalCard data={goal} />
        ) : (
          <div className="goal-card dashboard-card">
            <h3 className="goal-card-title">Goal Planning</h3>
            <p className="goal-card-hint">กด "คำนวณ" เพื่อดูผลการวางแผนเป้าหมาย</p>
          </div>
        )}
      </section>
    </div>
  );
}
