import ReactApexChart from 'react-apexcharts';
import type { ApexOptions } from 'apexcharts';
import type { TrendData } from '../../types';

interface Props {
  data: TrendData;
  title?: string;
}

export function TrendChart({ data, title }: Props) {
  const series = data.series.map((s) => ({
    name: s.name,
    data: s.data,
  }));

  const options: ApexOptions = {
    chart:  { type: 'line', toolbar: { show: false }, zoom: { enabled: false } },
    title:  { text: title, style: { fontSize: '14px' } },
    xaxis:  { categories: data.labels },
    yaxis:  { labels: { formatter: (v) => v.toLocaleString('th-TH') } },
    stroke: { curve: 'smooth', width: 2 },
    legend: { position: 'bottom' },
    tooltip: {
      y: { formatter: (v) => `฿${v.toLocaleString('th-TH', { minimumFractionDigits: 2 })}` },
    },
    colors: ['#22c55e', '#ef4444', '#3b82f6', '#f97316'],
    noData: { text: 'ไม่มีข้อมูล' },
  };

  return (
    <ReactApexChart
      type="line"
      series={series}
      options={options}
      height={300}
    />
  );
}
