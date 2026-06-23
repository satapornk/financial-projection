import { useQuery } from '@tanstack/react-query';
import {
  fetchFinancialCategories,
  fetchFinancialSubCategories,
  fetchLineItemTemplates,
} from '../api/financialStructure';
import type { Tab } from '../types';

export function useFinancialCategories() {
  return useQuery({
    queryKey: ['financial-structure', 'categories'],
    queryFn: fetchFinancialCategories,
    staleTime: 60_000,
  });
}

export function useFinancialSubCategories(categoryCode?: Tab) {
  return useQuery({
    queryKey: ['financial-structure', 'subcategories', categoryCode ?? 'all'],
    queryFn: () => fetchFinancialSubCategories(categoryCode),
    staleTime: 30_000,
  });
}

export function useLineItemTemplates(categoryCode?: Tab) {
  return useQuery({
    queryKey: ['financial-structure', 'templates', categoryCode ?? 'all'],
    queryFn: () => fetchLineItemTemplates(categoryCode),
    staleTime: 30_000,
  });
}
