import { useState, useEffect } from 'react';
import type { ProjectionSettings } from '../../types';

/* eslint-disable react-hooks/set-state-in-effect */

interface Props {
  initial: ProjectionSettings | null;
  startingNetWorth: number;
  isCalculating: boolean;
  onSubmit: (settings: ProjectionSettings) => void;
}

function toPercent(v: number | null): string {
  if (v === null) return '';
  return String(+(v * 100).toFixed(4));
}

function fromPercent(s: string): number | null {
  const n = parseFloat(s);
  return isNaN(n) ? null : n / 100;
}

function toNum(v: number | null): string {
  return v === null ? '' : String(v);
}

function fromNum(s: string): number | null {
  const n = parseFloat(s);
  return isNaN(n) ? null : n;
}

export function ProjectionForm({ initial, startingNetWorth, isCalculating, onSubmit }: Props) {
  const [returnRate, setReturnRate] = useState('');
  const [inflation, setInflation] = useState('');
  const [monthlySavings, setMonthlySavings] = useState('');
  const [salaryGrowth, setSalaryGrowth] = useState('');
  const [oneTime, setOneTime] = useState('');
  const [years, setYears] = useState('10');
  const [goalAmount, setGoalAmount] = useState('');
  const [goalYears, setGoalYears] = useState('');
  const [validationError, setValidationError] = useState<string | null>(null);

  useEffect(() => {
    if (!initial) return;
    setReturnRate(toPercent(initial.annualReturnRate));
    setInflation(toPercent(initial.inflationRate));
    setMonthlySavings(toNum(initial.monthlySavings));
    setSalaryGrowth(toPercent(initial.annualSalaryGrowth));
    setOneTime(toNum(initial.oneTimeExpensePerYear));
    setYears(String(initial.projectionYears));
    setGoalAmount(toNum(initial.goalTargetAmount));
    setGoalYears(toNum(initial.goalTargetYears));
  }, [initial]);

  function validate(): string | null {
    const yr = parseInt(years, 10);
    if (isNaN(yr) || yr < 1 || yr > 10) return 'จำนวนปี Projection ต้องอยู่ระหว่าง 1–10';

    const rr = fromPercent(returnRate);
    if (rr !== null && rr < 0) return 'Annual Return Rate ต้องไม่ติดลบ';

    const inf = fromPercent(inflation);
    if (inf !== null && inf < 0) return 'Inflation Rate ต้องไม่ติดลบ';

    const ms = fromNum(monthlySavings);
    if (ms !== null && ms < 0) return 'Monthly Savings ต้องไม่ติดลบ';

    const gy = fromNum(goalYears);
    if (gy !== null && (gy < 1 || gy > 100)) return 'Target Years ต้องอยู่ระหว่าง 1–100';

    return null;
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    const err = validate();
    if (err) { setValidationError(err); return; }
    setValidationError(null);

    onSubmit({
      annualReturnRate:      fromPercent(returnRate),
      inflationRate:         fromPercent(inflation),
      monthlySavings:        fromNum(monthlySavings),
      annualSalaryGrowth:    fromPercent(salaryGrowth),
      oneTimeExpensePerYear: fromNum(oneTime),
      projectionYears:       parseInt(years, 10),
      goalTargetAmount:      fromNum(goalAmount),
      goalTargetYears:       fromNum(goalYears),
    });
  }

  return (
    <form className="projection-form" onSubmit={handleSubmit}>
      <div className="form-section">
        <h3 className="form-section-title">ข้อมูลเริ่มต้น</h3>
        <div className="form-field">
          <label className="form-label">Net Worth เริ่มต้น (บาท)</label>
          <input
            type="text"
            className="form-input form-input-readonly"
            value={startingNetWorth.toLocaleString('th-TH', { minimumFractionDigits: 2 })}
            readOnly
            aria-readonly="true"
          />
          <span className="form-hint">ดึงจากข้อมูลจริงล่าสุดของคุณ</span>
        </div>
      </div>

      <div className="form-section">
        <h3 className="form-section-title">Scenario Inputs</h3>
        <div className="form-grid">
          <div className="form-field">
            <label htmlFor="returnRate" className="form-label">Annual Return Rate (%)</label>
            <input
              id="returnRate"
              type="number"
              step="0.01"
              min="0"
              className="form-input"
              value={returnRate}
              onChange={(e) => setReturnRate(e.target.value)}
              placeholder="เช่น 7"
            />
          </div>
          <div className="form-field">
            <label htmlFor="inflation" className="form-label">Inflation Rate (%)</label>
            <input
              id="inflation"
              type="number"
              step="0.01"
              min="0"
              className="form-input"
              value={inflation}
              onChange={(e) => setInflation(e.target.value)}
              placeholder="เช่น 3"
            />
          </div>
          <div className="form-field">
            <label htmlFor="monthlySavings" className="form-label">Monthly Savings (฿)</label>
            <input
              id="monthlySavings"
              type="number"
              step="100"
              min="0"
              className="form-input"
              value={monthlySavings}
              onChange={(e) => setMonthlySavings(e.target.value)}
              placeholder="เช่น 10000"
            />
          </div>
          <div className="form-field">
            <label htmlFor="salaryGrowth" className="form-label">Annual Salary Growth (%)</label>
            <input
              id="salaryGrowth"
              type="number"
              step="0.01"
              min="0"
              className="form-input"
              value={salaryGrowth}
              onChange={(e) => setSalaryGrowth(e.target.value)}
              placeholder="เช่น 5"
            />
          </div>
          <div className="form-field">
            <label htmlFor="oneTime" className="form-label">One-time Expenses/Year (฿)</label>
            <input
              id="oneTime"
              type="number"
              step="1000"
              min="0"
              className="form-input"
              value={oneTime}
              onChange={(e) => setOneTime(e.target.value)}
              placeholder="ไม่บังคับ"
            />
          </div>
          <div className="form-field">
            <label htmlFor="years" className="form-label">Projection Years (1–10)</label>
            <input
              id="years"
              type="number"
              step="1"
              min="1"
              max="10"
              className="form-input"
              value={years}
              onChange={(e) => setYears(e.target.value)}
              required
            />
          </div>
        </div>
      </div>

      <div className="form-section">
        <h3 className="form-section-title">Goal-based Planning</h3>
        <div className="form-grid">
          <div className="form-field">
            <label htmlFor="goalAmount" className="form-label">Target Amount (฿)</label>
            <input
              id="goalAmount"
              type="number"
              step="10000"
              min="0"
              className="form-input"
              value={goalAmount}
              onChange={(e) => setGoalAmount(e.target.value)}
              placeholder="เช่น 10000000"
            />
          </div>
          <div className="form-field">
            <label htmlFor="goalYears" className="form-label">Target Years from Now</label>
            <input
              id="goalYears"
              type="number"
              step="1"
              min="1"
              max="100"
              className="form-input"
              value={goalYears}
              onChange={(e) => setGoalYears(e.target.value)}
              placeholder="เช่น 20"
            />
          </div>
        </div>
      </div>

      {validationError && (
        <p className="form-error">{validationError}</p>
      )}

      <button
        type="submit"
        className="btn btn-primary"
        disabled={isCalculating}
      >
        {isCalculating ? 'กำลังคำนวณ...' : 'คำนวณ'}
      </button>
    </form>
  );
}
