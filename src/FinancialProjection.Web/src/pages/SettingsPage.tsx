import { useState } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import {
  createFinancialSubCategory,
  createLineItemTemplate,
  deleteFinancialSubCategory,
  deleteLineItemTemplate,
  syncFinancialStructureYear,
  toggleLineItemTemplate,
  updateFinancialSubCategory,
  updateLineItemTemplate,
} from '../api/financialStructure';
import {
  useFinancialCategories,
  useFinancialSubCategories,
  useLineItemTemplates,
} from '../hooks/useFinancialStructure';
import type { FinancialSubCategory, LineItemTemplate, Tab } from '../types';

const TABS: Tab[] = ['Income', 'Expenses', 'Assets', 'Debts'];

function currentYear() {
  return new Date().getFullYear();
}

interface SubCategoryRowProps {
  item: FinancialSubCategory;
  year: number;
  onChanged: () => Promise<void>;
  onMessage: (message: string) => void;
}

function SubCategoryRow({ item, year, onChanged, onMessage }: SubCategoryRowProps) {
  const [name, setName] = useState(item.name);
  const [saving, setSaving] = useState(false);

  async function save() {
    if (!name.trim() || name.trim() === item.name) return;
    setSaving(true);
    try {
      await updateFinancialSubCategory(item.id, name.trim(), year);
      onMessage('Sub-category updated for selected year.');
      await onChanged();
    } finally {
      setSaving(false);
    }
  }

  async function remove() {
    if (!window.confirm(`Delete "${item.name}"?`)) return;
    setSaving(true);
    try {
      await deleteFinancialSubCategory(item.id, year);
      onMessage('Sub-category deleted.');
      await onChanged();
    } catch {
      onMessage('Cannot delete a sub-category that is still used.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="settings-row">
      <span className={`settings-scope ${item.isSystem ? 'system' : 'user'}`}>
        {item.isSystem ? 'System' : 'User'}
      </span>
      <input
        className="settings-input"
        value={name}
        onChange={(e) => setName(e.target.value)}
        disabled={item.isSystem || saving}
        maxLength={100}
      />
      {!item.isSystem && (
        <div className="settings-row-actions">
          <button type="button" className="btn-secondary" onClick={save} disabled={saving || !name.trim()}>
            Save
          </button>
          <button type="button" className="btn-danger" onClick={remove} disabled={saving}>
            Delete
          </button>
        </div>
      )}
    </div>
  );
}

interface TemplateRowProps {
  item: LineItemTemplate;
  subCategories: FinancialSubCategory[];
  year: number;
  onChanged: () => Promise<void>;
  onMessage: (message: string) => void;
}

function TemplateRow({ item, subCategories, year, onChanged, onMessage }: TemplateRowProps) {
  const [name, setName] = useState(item.name);
  const [subCategoryId, setSubCategoryId] = useState<number | null>(item.subCategoryId);
  const [saving, setSaving] = useState(false);

  async function save() {
    if (!name.trim()) return;
    setSaving(true);
    try {
      await updateLineItemTemplate(item.id, name.trim(), subCategoryId, year);
      onMessage('Template item updated for selected year.');
      await onChanged();
    } finally {
      setSaving(false);
    }
  }

  async function remove() {
    if (!window.confirm(`Delete "${item.name}"?`)) return;
    setSaving(true);
    try {
      await deleteLineItemTemplate(item.id, year);
      onMessage('Template item deleted.');
      await onChanged();
    } catch {
      onMessage('Cannot delete a template item that is still used.');
    } finally {
      setSaving(false);
    }
  }

  async function toggle(enabled: boolean) {
    setSaving(true);
    try {
      await toggleLineItemTemplate(item.id, enabled, year);
      onMessage(enabled ? 'System item enabled for selected year.' : 'System item disabled where unused.');
      await onChanged();
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className={`settings-row${!item.isEnabled ? ' muted' : ''}`}>
      <span className={`settings-scope ${item.isSystem ? 'system' : 'user'}`}>
        {item.isSystem ? 'System' : 'User'}
      </span>
      <input
        className="settings-input"
        value={name}
        onChange={(e) => setName(e.target.value)}
        disabled={item.isSystem || saving}
        maxLength={100}
      />
      <select
        className="settings-select"
        value={subCategoryId ?? ''}
        onChange={(e) => setSubCategoryId(e.target.value ? Number(e.target.value) : null)}
        disabled={item.isSystem || saving}
      >
        <option value="">No sub-category</option>
        {subCategories.map((sc) => (
          <option key={sc.id} value={sc.id}>{sc.name}</option>
        ))}
      </select>
      {item.isSystem ? (
        <label className="settings-toggle">
          <input
            type="checkbox"
            checked={item.isEnabled}
            onChange={(e) => toggle(e.target.checked)}
            disabled={saving}
          />
          Enabled
        </label>
      ) : (
        <div className="settings-row-actions">
          <button type="button" className="btn-secondary" onClick={save} disabled={saving || !name.trim()}>
            Save
          </button>
          <button type="button" className="btn-danger" onClick={remove} disabled={saving}>
            Delete
          </button>
        </div>
      )}
    </div>
  );
}

export function SettingsPage() {
  const queryClient = useQueryClient();
  const [year, setYear] = useState(currentYear());
  const [activeTab, setActiveTab] = useState<Tab>('Income');
  const [newSubCategory, setNewSubCategory] = useState('');
  const [newTemplateName, setNewTemplateName] = useState('');
  const [newTemplateSubCategoryId, setNewTemplateSubCategoryId] = useState<number | null>(null);
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState<string | null>(null);

  const { data: categories = [] } = useFinancialCategories();
  const { data: subCategories = [] } = useFinancialSubCategories(activeTab);
  const { data: templates = [] } = useLineItemTemplates(activeTab);

  async function refreshStructure() {
    await queryClient.invalidateQueries({ queryKey: ['financial-structure'] });
  }

  async function addSubCategory(e: React.FormEvent) {
    e.preventDefault();
    if (!newSubCategory.trim()) return;
    setBusy(true);
    try {
      await createFinancialSubCategory(activeTab, newSubCategory.trim(), year);
      setNewSubCategory('');
      setMessage('Sub-category added.');
      await refreshStructure();
    } finally {
      setBusy(false);
    }
  }

  async function addTemplate(e: React.FormEvent) {
    e.preventDefault();
    if (!newTemplateName.trim()) return;
    setBusy(true);
    try {
      await createLineItemTemplate(activeTab, newTemplateSubCategoryId, newTemplateName.trim(), year);
      setNewTemplateName('');
      setMessage('Template item added and synced to selected year.');
      await refreshStructure();
    } finally {
      setBusy(false);
    }
  }

  async function syncYear() {
    setBusy(true);
    try {
      const result = await syncFinancialStructureYear(year);
      setMessage(`Synced selected year. Added ${result.added} item(s).`);
      await refreshStructure();
    } finally {
      setBusy(false);
    }
  }

  const selectedCategory = categories.find((c) => c.code === activeTab);

  return (
    <div className="settings-page">
      <div className="page-header">
        <div>
          <h1 className="page-title">Settings</h1>
          <p className="page-subtitle">Financial Structure</p>
        </div>
        <div className="settings-year-control">
          <label htmlFor="settings-year">Year</label>
          <input
            id="settings-year"
            className="settings-year-input"
            type="number"
            min={1900}
            max={2100}
            value={year}
            onChange={(e) => setYear(Number(e.target.value))}
          />
          <button type="button" className="btn-secondary" onClick={syncYear} disabled={busy}>
            Sync Year
          </button>
        </div>
      </div>

      {message && <p className="status-msg">{message}</p>}

      <div className="tab-bar" role="tablist">
        {TABS.map((tab) => (
          <button
            key={tab}
            type="button"
            role="tab"
            data-tab={tab}
            aria-selected={tab === activeTab ? 'true' : 'false'}
            className={`tab-btn${tab === activeTab ? ' active' : ''}`}
            onClick={() => {
              setActiveTab(tab);
              setNewTemplateSubCategoryId(null);
            }}
          >
            {tab}
          </button>
        ))}
      </div>

      <section className="settings-panel">
        <div className="settings-panel-header">
          <div>
            <h2>Category</h2>
            <p>{selectedCategory?.name ?? activeTab} is a system category and cannot be edited.</p>
          </div>
          <span className="settings-scope system">System</span>
        </div>
      </section>

      <section className="settings-panel">
        <div className="settings-panel-header">
          <div>
            <h2>Sub-Category</h2>
            <p>Custom sub-categories can be used by Data Entry in the selected year.</p>
          </div>
        </div>

        <div className="settings-list">
          {subCategories.map((item) => (
            <SubCategoryRow
              key={item.id}
              item={item}
              year={year}
              onChanged={refreshStructure}
              onMessage={setMessage}
            />
          ))}
        </div>

        <form className="settings-form" onSubmit={addSubCategory}>
          <input
            className="settings-input"
            value={newSubCategory}
            onChange={(e) => setNewSubCategory(e.target.value)}
            placeholder="New sub-category"
            maxLength={100}
            disabled={busy}
          />
          <button type="submit" className="btn-primary" disabled={busy || !newSubCategory.trim()}>
            Add Sub-Category
          </button>
        </form>
      </section>

      <section className="settings-panel">
        <div className="settings-panel-header">
          <div>
            <h2>Template Items</h2>
            <p>Adding or renaming user items syncs linked line items in the selected year.</p>
          </div>
        </div>

        <div className="settings-list">
          {templates.map((item) => (
            <TemplateRow
              key={item.id}
              item={item}
              subCategories={subCategories}
              year={year}
              onChanged={refreshStructure}
              onMessage={setMessage}
            />
          ))}
        </div>

        <form className="settings-form" onSubmit={addTemplate}>
          <input
            className="settings-input"
            value={newTemplateName}
            onChange={(e) => setNewTemplateName(e.target.value)}
            placeholder="New template item"
            maxLength={100}
            disabled={busy}
          />
          <select
            className="settings-select"
            value={newTemplateSubCategoryId ?? ''}
            onChange={(e) => setNewTemplateSubCategoryId(e.target.value ? Number(e.target.value) : null)}
            disabled={busy}
          >
            <option value="">No sub-category</option>
            {subCategories.map((sc) => (
              <option key={sc.id} value={sc.id}>{sc.name}</option>
            ))}
          </select>
          <button type="submit" className="btn-primary" disabled={busy || !newTemplateName.trim()}>
            Add Template Item
          </button>
        </form>
      </section>
    </div>
  );
}
