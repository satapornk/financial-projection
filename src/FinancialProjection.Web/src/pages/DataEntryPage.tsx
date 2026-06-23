import { useEffect, useState, useRef } from 'react';
import { useSearchParams } from 'react-router-dom';
import RatioCards from '../components/RatioCards/RatioCards';
import { CopyToNextYearDialog } from '../components/CopyToNextYearDialog';
import { MonthSelector } from '../components/MonthSelector';
import { MonthView } from '../components/MonthView/MonthView';
import { YearTrendChart } from '../components/YearTrendChart/YearTrendChart';
import { useEntries } from '../hooks/useEntries';
import { createLineItem, deleteLineItem, updateLineItemWithSubCategoryId } from '../api/lineItems';
import { useFinancialSubCategories } from '../hooks/useFinancialStructure';
import { useLocale } from '../stores/useLocale';
import type { Tab, FinancialSubCategory } from '../types';

const TABS: Tab[] = ['Income', 'Expenses', 'Assets', 'Debts'];

export function DataEntryPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const { t } = useLocale();
  const currentYear  = new Date().getFullYear();
  const currentMonth = new Date().getMonth() + 1;
  const year      = Number(searchParams.get('year') ?? currentYear);
  const activeTab = (searchParams.get('tab') as Tab) ?? 'Income';

  const [activeMonth, setActiveMonth]           = useState(currentMonth);
  const [newName, setNewName]                   = useState('');
  const [newSubCatId, setNewSubCatId]           = useState<number | null>(null);
  const [adding, setAdding]                     = useState(false);
  const [addError, setAddError]                 = useState<string | null>(null);
  const [showCopyDialog, setShowCopyDialog]     = useState(false);
  const inputRef = useRef<HTMLInputElement>(null);

  const { rows, isLoading, error, updateEntry, refresh } = useEntries(year, activeTab);
  const { data: subCategories = [] } = useFinancialSubCategories(activeTab);

  useEffect(() => {
    const first = subCategories[0]?.id ?? null;
    setNewSubCatId((current) =>
      current !== null && subCategories.some((sc) => sc.id === current) ? current : first
    );
  }, [subCategories]);

  function setYear(y: number) {
    setSearchParams({ year: String(y), tab: activeTab });
  }

  function setTab(tab: Tab) {
    setSearchParams({ year: String(year), tab });
    setNewSubCatId(null);
  }

  async function handleAdd(e: React.FormEvent) {
    e.preventDefault();
    const name = newName.trim();
    if (!name) return;

    setAdding(true);
    setAddError(null);
    try {
      await createLineItem({ name, tab: activeTab, subCategory: null, subCategoryId: newSubCatId, year });
      setNewName('');
      refresh();
    } catch {
      setAddError(t('msg.addError'));
    } finally {
      setAdding(false);
    }
  }

  async function handleDelete(lineItemId: number, name: string) {
    if (!window.confirm(t('msg.deleteConfirm', { name }))) return;
    await deleteLineItem(lineItemId);
    refresh();
  }

  async function handleEdit(lineItemId: number, name: string, subCategoryId: number | null) {
    await updateLineItemWithSubCategoryId(lineItemId, name, subCategoryId);
    refresh();
  }

  function LoadingSkeleton() {
    return (
      <div className="grid-skeleton">
        {[1, 2, 3, 4, 5].map((i) => (
          <div key={i} className="skeleton-row skeleton-row--lg" />
        ))}
      </div>
    );
  }

  const tabLabels: Record<Tab, string> = {
    Income:   t('tab.income'),
    Expenses: t('tab.expenses'),
    Assets:   t('tab.assets'),
    Debts:    t('tab.debts'),
  };

  return (
    <div className="data-entry-page">
      <div className="page-header">
        <h1 className="page-title">{t('page.dataentry')}</h1>
        <button
          type="button"
          className="copy-year-btn"
          onClick={() => setShowCopyDialog(true)}
          title={`${t('action.copyYear')} ${year + 1}`}
          aria-label={`${t('action.copyYear')} ${year + 1}`}
        >
          <svg width="16" height="16" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.5">
            <rect x="5" y="1" width="9" height="11" rx="1.5" />
            <path d="M2 4v10a1 1 0 0 0 1 1h9" />
          </svg>
          {year + 1}
        </button>
      </div>

      {/* Month Selector */}
      <MonthSelector year={year} month={activeMonth} onChange={(y, m) => { setYear(y); setActiveMonth(m); }} />

      {/* Financial Ratio Cards */}
      <div className="mb-4">
        <RatioCards year={year} month={activeMonth} />
      </div>

      {/* Tabs */}
      <div className="tab-bar" role="tablist">
        {TABS.map((tab) => (
          <button
            key={tab}
            type="button"
            role="tab"
            data-tab={tab}
            aria-selected={tab === activeTab ? 'true' : 'false'}
            className={`tab-btn${tab === activeTab ? ' active' : ''}`}
            onClick={() => setTab(tab)}
          >
            {tabLabels[tab]}
          </button>
        ))}
      </div>

      {/* Month Content */}
      <div className="data-entry-content">
        {isLoading && rows.length === 0 && <LoadingSkeleton />}
        {error     && <p className="status-msg error">{error}</p>}

        {!error && (rows.length > 0 || !isLoading) && (
          <>
            <MonthView
              rows={rows}
              month={activeMonth}
              tab={activeTab}
              subCategories={subCategories}
              onUpdateEntry={updateEntry}
              onDeleteItem={handleDelete}
              onEditItem={handleEdit}
            />

            {/* Add item form */}
            <form className="add-item-form" onSubmit={handleAdd}>
              {subCategories.length > 0 && (
                <select
                  className="add-item-subcat"
                  aria-label={t('label.subcategory')}
                  value={newSubCatId ?? ''}
                  onChange={(e) => setNewSubCatId(e.target.value ? Number(e.target.value) : null)}
                  disabled={adding}
                >
                  {subCategories.map((sc: FinancialSubCategory) => (
                    <option key={sc.id} value={sc.id}>
                      {sc.name}
                    </option>
                  ))}
                </select>
              )}
              <input
                ref={inputRef}
                className="add-item-input"
                type="text"
                placeholder={t('label.newItem')}
                value={newName}
                onChange={(e) => setNewName(e.target.value)}
                disabled={adding}
              />
              <button type="submit" className="btn-primary" disabled={adding || !newName.trim()}>
                {t('action.add')}
              </button>
            </form>
            {addError && <p className="status-msg error">{addError}</p>}

            {/* Year trend chart */}
            <YearTrendChart rows={rows} tab={activeTab} />
          </>
        )}
      </div>

      {showCopyDialog && (
        <CopyToNextYearDialog
          fromYear={year}
          toYear={year + 1}
          onSuccess={refresh}
          onClose={() => setShowCopyDialog(false)}
        />
      )}
    </div>
  );
}
