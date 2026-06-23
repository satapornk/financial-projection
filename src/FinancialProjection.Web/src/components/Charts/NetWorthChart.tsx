import ReactApexChart from 'react-apexcharts';
import type { ApexOptions } from 'apexcharts';
import type { TrendData } from '../../types';

interface Props {
  data: TrendData;
}

/** Derives net worth (Assets − Debts) progression from trend data. */
export function NetWorthChart({ data }: Props) {
  const assetsSeries  = data.series.find((s) => s.name === 'Assets')?.data  ?? [];
  const debtsSeries   = data.series.find((s) => s.name === 'Debts')?.data   ?? [];

  const netWorthData = assetsSeries.map((a, i) => a - (debtsSeries[i] ?? 0));

  const series = [{ name: 'Net Worth', data: netWorthData }];

  const options: ApexOptions = {
    chart:  { type: 'area', toolbar: { show: false }, zoom: { enabled: false } },
    title:  { text: 'Net Worth Progression', style: { fontSize: '14px' } },
    xaxis:  { categories: data.labels },
    yaxis:  { labels: { formatter: (v) => v.toLocaleString('th-TH') } },
    stroke: { curve: 'smooth', width: 2 },
    fill:   { type: 'gradient', gradient: { opacityFrom: 0.4, opacityTo: 0.05 } },
    tooltip: {
      y: { formatter: (v) => `฿${v.toLocaleString('th-TH', { minimumFractionDigits: 2 })}` },
    },
    colors: ['#22c55e'],
    noData: { text: 'ไม่มีข้อมูล' },
  };

  return (
    <ReactApexChart
      type="area"
      series={series}
      options={options}
      height={250}
    />
  );
}
