export interface User {
  id: string;
  email: string;
  displayName: string | null;
}

export type Tab = 'Income' | 'Expenses' | 'Assets' | 'Debts';
export type SubCategory = string;

export interface FinancialCategory {
  id: number;
  code: Tab;
  name: string;
  sortOrder: number;
  isSystem: boolean;
}

export interface FinancialSubCategory {
  id: number;
  categoryId: number;
  categoryCode: Tab;
  code: string;
  name: string;
  sortOrder: number;
  isSystem: boolean;
}

export interface LineItemTemplate {
  id: number;
  categoryId: number;
  categoryCode: Tab;
  subCategoryId: number | null;
  subCategoryName: string | null;
  name: string;
  sortOrder: number;
  isSystem: boolean;
  isEnabled: boolean;
}

export interface LineItem {
  id: number;
  tab: Tab;
  subCategory: SubCategory | null;
  subCategoryId: number | null;
  subCategoryName: string | null;
  templateItemId: number | null;
  name: string;
  sortOrder: number;
  isDefault: boolean;
}

export interface CreateLineItemRequest {
  name: string;
  tab: Tab;
  subCategory: SubCategory | null;
  subCategoryId?: number | null;
  year: number;
}

export interface MonthAmount {
  month: number;   // 1–12
  amount: number;
  note?: string;
}

export interface GridRow {
  lineItemId: number;
  name: string;
  subCategory: string | null;
  subCategoryId: number | null;
  subCategoryName: string | null;
  templateItemId: number | null;
  isDefault: boolean;
  entries: MonthAmount[]; // 12 items, index 0 = Jan
}

export interface TrendSeries {
  name: string;
  data: number[];
}

export interface TrendData {
  labels: string[];
  series: TrendSeries[];
}

export interface ProjectionSettings {
  annualReturnRate: number | null;
  inflationRate: number | null;
  monthlySavings: number | null;
  annualSalaryGrowth: number | null;
  oneTimeExpensePerYear: number | null;
  projectionYears: number;
  goalTargetAmount: number | null;
  goalTargetYears: number | null;
}

export interface ScenarioData {
  labels: string[];
  nominal: number[];
  real: number[];
  startingNetWorth: number;
}

export interface GoalData {
  requiredMonthlySavings: number | null;
  startingNetWorth: number;
}

export interface Ratios {
  netWorth: number;
  survivalRatio: number | null;
  debtToAsset: number | null;
  fixedExpenseRatio: number | null;
  variableExpenseRatio: number | null;
  investmentRatio: number | null;
  savingsRatio: number | null;
  year: number;
  month: number | null;
  extraExpenseRatios: ExpenseSubCategoryRatio[];
}

export interface ExpenseSubCategoryRatio {
  subCategoryId: number;
  name: string;
  amount: number;
  ratio: number | null;
}
