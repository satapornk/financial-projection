import { useCallback, useMemo } from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { fetchLineItems, createLineItem, deleteLineItem } from '../api/lineItems';
import type { LineItem, Tab, SubCategory } from '../types';

interface UseLineItemsResult {
  items: LineItem[];
  isLoading: boolean;
  error: string | null;
  addItem: (name: string, subCategory: SubCategory | null) => Promise<void>;
  removeItem: (id: number) => Promise<void>;
  refresh: () => void;
}

export function useLineItems(year: number, tab: Tab): UseLineItemsResult {
  const queryClient = useQueryClient();
  const queryKey = useMemo(() => ['line-items', year, tab] as const, [year, tab]);
  const query = useQuery({
    queryKey,
    queryFn: () => fetchLineItems(year, tab),
    staleTime: 10_000,
  });

  const addItem = useCallback(async (name: string, subCategory: SubCategory | null) => {
    const item = await createLineItem({ name, tab, subCategory, year });
    queryClient.setQueryData<LineItem[]>(queryKey, (prev = []) => [...prev, item]);
  }, [queryClient, queryKey, year, tab]);

  const removeItem = useCallback(async (id: number) => {
    await deleteLineItem(id);
    queryClient.setQueryData<LineItem[]>(queryKey, (prev = []) => prev.filter((i) => i.id !== id));
  }, [queryClient, queryKey]);

  const refresh = useCallback(() => {
    void queryClient.invalidateQueries({ queryKey });
  }, [queryClient, queryKey]);

  return {
    items: query.data ?? [],
    isLoading: query.isLoading,
    error: query.isError ? 'Failed to load items.' : null,
    addItem,
    removeItem,
    refresh,
  };
}
