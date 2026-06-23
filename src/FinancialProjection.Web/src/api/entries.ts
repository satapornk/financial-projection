import client from './client';
import type { GridRow, Tab } from '../types';

export async function fetchEntries(year: number, tab: Tab): Promise<GridRow[]> {
  const { data } = await client.get<GridRow[]>('/v1/entries', { params: { year, tab } });
  return data;
}

export async function upsertEntry(lineItemId: number, month: number, amount: number, note?: string): Promise<void> {
  await client.put(`/v1/entries/${lineItemId}/${month}`, { amount, note });
}
