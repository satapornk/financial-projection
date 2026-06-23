import type { GoalData } from '../../types';

interface Props {
  data: GoalData;
}

export function GoalCard({ data }: Props) {
  const { requiredMonthlySavings } = data;

  const formatted =
    requiredMonthlySavings === null
      ? '—'
      : `฿${requiredMonthlySavings.toLocaleString('th-TH', { minimumFractionDigits: 2 })}`;

  const isNegative = requiredMonthlySavings !== null && requiredMonthlySavings < 0;

  return (
    <div className="goal-card dashboard-card">
      <h3 className="goal-card-title">Goal Planning</h3>
      <p className="goal-card-subtitle">ต้องออมต่อเดือนเพื่อบรรลุเป้าหมาย</p>
      <p className={`goal-card-value ${isNegative ? 'goal-card-value--achieved' : ''}`}>
        {isNegative ? 'บรรลุเป้าหมายแล้ว 🎉' : formatted}
      </p>
      {requiredMonthlySavings === null && (
        <p className="goal-card-hint">กรอก Target Amount และ Target Years เพื่อดูผลลัพธ์</p>
      )}
    </div>
  );
}
