import { useState, useEffect, useRef } from 'react'
import type { GridRow, FinancialSubCategory } from '../../types'

function fmt(n: number) {
  return n.toLocaleString('th-TH', { minimumFractionDigits: 0, maximumFractionDigits: 2 })
}

interface Props {
  row: GridRow
  month: number
  subCategories: FinancialSubCategory[]
  onUpdate: (lineItemId: number, month: number, amount: number, note?: string) => void
  onDelete: (lineItemId: number, name: string) => void
  onEdit: (lineItemId: number, name: string, subCategoryId: number | null) => Promise<void>
}

export function MonthItemRow({ row, month, subCategories, onUpdate, onDelete, onEdit }: Props) {
  const entry = row.entries.find((e) => e.month === month)

  // Amount state
  const [displayValue, setDisplayValue] = useState(() => {
    const a = entry?.amount ?? 0
    return a === 0 ? '' : fmt(a)
  })
  const [saving, setSaving] = useState(false)
  const amountFocusedRef = useRef(false)

  // Note state
  const [noteValue, setNoteValue] = useState(entry?.note ?? '')
  const [noteExpanded, setNoteExpanded] = useState(!!entry?.note)
  const noteFocusedRef = useRef(false)
  const noteInputRef = useRef<HTMLInputElement>(null)

  // Edit mode state
  const [editMode, setEditMode] = useState(false)
  const [editName, setEditName] = useState(row.name)
  const [editSubCatId, setEditSubCatId] = useState<number | null>(row.subCategoryId)
  const [editSaving, setEditSaving] = useState(false)

  useEffect(() => {
    if (amountFocusedRef.current) return
    const a = entry?.amount ?? 0
    setDisplayValue(a === 0 ? '' : fmt(a))
  }, [entry?.amount])

  useEffect(() => {
    if (noteFocusedRef.current) return
    setNoteValue(entry?.note ?? '')
    if (entry?.note) setNoteExpanded(true)
  }, [entry?.note])

  // ── Amount handlers ──────────────────────────────────────
  function handleAmountFocus(e: React.FocusEvent<HTMLInputElement>) {
    amountFocusedRef.current = true
    const a = entry?.amount ?? 0
    setDisplayValue(a === 0 ? '' : String(a))
    const input = e.target
    requestAnimationFrame(() => input.select())
  }

  async function handleAmountBlur(e: React.FocusEvent<HTMLInputElement>) {
    amountFocusedRef.current = false
    const raw = e.target.value.replace(/,/g, '')
    const parsed = parseFloat(raw)
    const newAmount = isNaN(parsed) || parsed < 0 ? 0 : Math.round(parsed * 100) / 100
    setDisplayValue(newAmount === 0 ? '' : fmt(newAmount))
    if (newAmount === (entry?.amount ?? 0)) return
    setSaving(true)
    try {
      await onUpdate(row.lineItemId, month, newAmount, entry?.note)
    } finally {
      setSaving(false)
    }
  }

  function handleAmountKeyDown(e: React.KeyboardEvent<HTMLInputElement>) {
    if (e.key === 'Enter') (e.target as HTMLInputElement).blur()
  }

  // ── Note handlers ─────────────────────────────────────────
  function toggleNote() {
    if (noteExpanded) {
      if (!noteValue.trim()) setNoteExpanded(false)
    } else {
      setNoteExpanded(true)
      requestAnimationFrame(() => noteInputRef.current?.focus())
    }
  }

  async function handleNoteBlur() {
    noteFocusedRef.current = false
    const newNote = noteValue.trim() || undefined
    const existingNote = entry?.note || undefined
    if (newNote === existingNote) return
    await onUpdate(row.lineItemId, month, entry?.amount ?? 0, newNote)
    if (!newNote) setNoteExpanded(false)
  }

  function handleNoteKeyDown(e: React.KeyboardEvent<HTMLInputElement>) {
    if (e.key === 'Enter' || e.key === 'Escape') (e.target as HTMLInputElement).blur()
  }

  // ── Edit mode handlers ────────────────────────────────────
  function startEdit() {
    setEditName(row.name)
    setEditSubCatId(row.subCategoryId)
    setEditMode(true)
  }

  function cancelEdit() {
    setEditMode(false)
  }

  async function saveEdit() {
    const name = editName.trim()
    if (!name) return
    setEditSaving(true)
    try {
      await onEdit(row.lineItemId, name, editSubCatId)
      setEditMode(false)
    } finally {
      setEditSaving(false)
    }
  }

  function handleEditKeyDown(e: React.KeyboardEvent) {
    if (e.key === 'Enter') saveEdit()
    if (e.key === 'Escape') cancelEdit()
  }

  const subcatOptions = subCategories
  const hasNote = !!(entry?.note)

  // ── Edit mode render ──────────────────────────────────────
  if (editMode) {
    return (
      <div className="month-item-wrap">
        <div className="month-item-row month-item-row--editing">
          <span className="month-item-dot" data-subcat={row.subCategory ?? 'other'} />
          <input
            className="month-item-edit-name"
            type="text"
            value={editName}
            onChange={(e) => setEditName(e.target.value)}
            onKeyDown={handleEditKeyDown}
            autoFocus
            disabled={editSaving}
            maxLength={100}
            aria-label="ชื่อรายการ"
          />
          {subcatOptions.length > 0 && (
            <select
              className="month-item-edit-subcat"
              value={editSubCatId ?? ''}
              onChange={(e) => setEditSubCatId(e.target.value ? Number(e.target.value) : null)}
              disabled={editSaving}
              aria-label="หมวดย่อย"
            >
              {subcatOptions.map((sc) => (
                <option key={sc.id} value={sc.id}>{sc.name}</option>
              ))}
            </select>
          )}
          <button
            type="button"
            className="month-item-action month-item-action--save"
            onClick={saveEdit}
            disabled={editSaving || !editName.trim()}
            aria-label="บันทึก"
          >✓</button>
          <button
            type="button"
            className="month-item-action month-item-action--cancel"
            onClick={cancelEdit}
            disabled={editSaving}
            aria-label="ยกเลิก"
          >✕</button>
        </div>
      </div>
    )
  }

  // ── Normal render ─────────────────────────────────────────
  return (
    <div className="month-item-wrap">
      <div className="month-item-row">
        <span className="month-item-dot" data-subcat={row.subCategory ?? 'other'} />
        <span className="month-item-name">{row.name}</span>
        <input
          type="text"
          inputMode="decimal"
          className={`month-item-input${saving ? ' saving' : ''}`}
          value={displayValue}
          placeholder="0"
          onChange={(e) => setDisplayValue(e.target.value)}
          onFocus={handleAmountFocus}
          onBlur={handleAmountBlur}
          onKeyDown={handleAmountKeyDown}
          disabled={saving}
          aria-label={row.name}
        />
        <button
          type="button"
          className="month-item-note-btn"
          data-has-note={hasNote ? 'true' : 'false'}
          onClick={toggleNote}
          aria-label={hasNote ? `แก้ไขหมายเหตุ: ${entry?.note}` : 'เพิ่มหมายเหตุ'}
        >
          <svg width="14" height="14" viewBox="0 0 14 14" fill="none" stroke="currentColor" strokeWidth="1.5">
            <rect x="2" y="1.5" width="10" height="11" rx="1.5"/>
            <line x1="4.5" y1="5" x2="9.5" y2="5"/>
            <line x1="4.5" y1="7.5" x2="7.5" y2="7.5"/>
          </svg>
        </button>
        <button
          type="button"
          className="month-item-edit-btn"
          onClick={startEdit}
          aria-label={`แก้ไข ${row.name}`}
        >✎</button>
        {!row.isDefault && (
          <button
            type="button"
            className="month-item-delete"
            onClick={() => onDelete(row.lineItemId, row.name)}
            aria-label={`ลบ ${row.name}`}
          >✕</button>
        )}
        {row.isDefault && <span className="month-item-spacer" />}
      </div>

      {noteExpanded && (
        <div className="month-item-note-row">
          <input
            ref={noteInputRef}
            className="month-item-note-input"
            type="text"
            value={noteValue}
            placeholder="หมายเหตุ..."
            maxLength={500}
            onChange={(e) => setNoteValue(e.target.value)}
            onFocus={() => { noteFocusedRef.current = true }}
            onBlur={handleNoteBlur}
            onKeyDown={handleNoteKeyDown}
          />
        </div>
      )}
    </div>
  )
}
