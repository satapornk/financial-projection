import RatioCard from './RatioCard';
import { useRatios } from '../../hooks/useRatios';

interface Props {
  year: number;
  month?: number;
}

const CARDS = [
  { key: 'netWorth',            label: 'Net Worth',              asPercent: false, colorSign: true,  variant: 'green'  },
  { key: 'survivalRatio',       label: 'Survival Ratio',         asPercent: true,  colorSign: false, variant: 'blue'   },
  { key: 'debtToAsset',         label: 'Debt-to-Asset',          asPercent: true,  colorSign: false, variant: 'rose'   },
  { key: 'fixedExpenseRatio',   label: 'Fixed Expense Ratio',    asPercent: true,  colorSign: false, variant: 'amber'  },
  { key: 'variableExpenseRatio',label: 'Variable Expense Ratio', asPercent: true,  colorSign: false, variant: 'orange' },
  { key: 'investmentRatio',     label: 'Investment Ratio',       asPercent: true,  colorSign: false, variant: 'indigo' },
  { key: 'savingsRatio',        label: 'Savings Ratio',          asPercent: true,  colorSign: false, variant: 'teal'   },
] as const;

export default function RatioCards({ year, month }: Props) {
  const { data, isLoading } = useRatios(year, month);
  const extraRatios = data?.extraExpenseRatios ?? [];

  if (isLoading) {
    return (
      <div className="grid grid-cols-2 sm:grid-cols-4 lg:grid-cols-7 gap-3">
        {CARDS.map(c => (
          <div key={c.key} className="bg-gray-100 rounded-lg border border-gray-200 p-4 animate-pulse h-[72px]" />
        ))}
      </div>
    );
  }

  return (
    <div className="grid grid-cols-2 sm:grid-cols-4 lg:grid-cols-7 gap-3">
      {CARDS.map(c => (
        <RatioCard
          key={c.key}
          label={c.label}
          value={data ? (data[c.key] as number | null) : null}
          asPercent={c.asPercent}
          colorSign={c.colorSign}
          variant={c.variant as 'green' | 'rose' | 'blue' | 'amber' | 'orange' | 'indigo' | 'teal'}
        />
      ))}
      {extraRatios.map((ratio) => (
        <RatioCard
          key={`extra-${ratio.subCategoryId}`}
          label={`${ratio.name} / Assets`}
          value={ratio.ratio}
          asPercent
          colorSign={false}
          variant="teal"
        />
      ))}
    </div>
  );
}
