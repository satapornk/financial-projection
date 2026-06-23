import { useCallback, useMemo } from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { fetchEntries, upsertEntry } from '../api/entries';
import type { GridRow, Tab } from '../types';

interface UseEntriesResult {
  rows: GridRow[];
  isLoading: boolean;
  error: string | null;
  updateEntry: (lineItemId: number, month: number, amount: number, note?: string) => Promise<void>;
  refresh: () => void;
}

export function useEntries(year: number, tab: Tab): UseEntriesResult {
  const queryClient = useQueryClient();
  const queryKey = useMemo(() => ['entries', year, tab] as const, [year, tab]);
  const query = useQuery({
    queryKey,
    queryFn: () => fetchEntries(year, tab),
    staleTime: 10_000,
  });

  const updateEntry = useCallback(async (lineItemId: number, month: number, amount: number, note?: string) => {
    queryClient.setQueryData<GridRow[]>(queryKey, (prev = []) =>
      prev.map((row) =>
        row.lineItemId === lineItemId
          ? {
              ...row,
              entries: row.entries.map((e) =>
                e.month === month ? { ...e, amount, note } : e
              ),
            }
          : row
      )
    );
    await upsertEntry(lineItemId, month, amount, note);
  }, [queryClient, queryKey]);

  const refresh = useCallback(() => {
    void queryClient.invalidateQueries({ queryKey });
  }, [queryClient, queryKey]);

  return {
    rows: query.data ?? [],
    isLoading: query.isLoading,
    error: query.isError ? 'ไม่สามารถโหลดข้อมูลได้' : null,
    updateEntry,
    refresh,
  };
}
