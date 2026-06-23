import client from './client';
import type { LineItem, Tab, CreateLineItemRequest } from '../types';

export type CopyMode = 'replace' | 'merge';

export interface CopyToYearResult {
  copied?: number;
  hasConflicts?: boolean;
  message?: string;
  count?: number;
}

export async function fetchLineItems(year: number, tab: Tab): Promise<LineItem[]> {
  const { data } = await client.get<LineItem[]>('/v1/lineitems', { params: { year, tab } });
  return data;
}

export async function createLineItem(request: CreateLineItemRequest): Promise<LineItem> {
  const { data } = await client.post<LineItem>('/v1/lineitems', request);
  return data;
}

export async function updateLineItem(id: number, name: string, subCategory: string | null): Promise<LineItem> {
  const { data } = await client.put<LineItem>(`/v1/lineitems/${id}`, { name, subCategory });
  return data;
}

export async function updateLineItemWithSubCategoryId(
  id: number,
  name: string,
  subCategoryId: number | null,
): Promise<LineItem> {
  const { data } = await client.put<LineItem>(`/v1/lineitems/${id}`, { name, subCategoryId });
  return data;
}

export async function deleteLineItem(id: number): Promise<void> {
  await client.delete(`/v1/lineitems/${id}`);
}

export async function copyToYear(
  fromYear: number,
  toYear: number,
  mode?: CopyMode,
): Promise<CopyToYearResult> {
  try {
    const { data } = await client.post<CopyToYearResult>('/v1/lineitems/copy-to-year', {
      fromYear,
      toYear,
      mode: mode ?? null,
    });
    return data;
  } catch (err: unknown) {
    // 409 Conflict means destination has items — return the conflict payload
    if (
      err &&
      typeof err === 'object' &&
      'response' in err &&
      (err as { response?: { status?: number; data?: CopyToYearResult } }).response?.status === 409
    ) {
      return (err as { response: { data: CopyToYearResult } }).response.data;
    }
    throw err;
  }
}
