import client from './client';
import type { FinancialCategory, FinancialSubCategory, LineItemTemplate, Tab } from '../types';

export async function fetchFinancialCategories(): Promise<FinancialCategory[]> {
  const { data } = await client.get<FinancialCategory[]>('/v1/financial-structure/categories');
  return data;
}

export async function fetchFinancialSubCategories(categoryCode?: Tab): Promise<FinancialSubCategory[]> {
  const { data } = await client.get<FinancialSubCategory[]>('/v1/financial-structure/subcategories', {
    params: categoryCode ? { categoryCode } : undefined,
  });
  return data;
}

export async function createFinancialSubCategory(
  categoryCode: Tab,
  name: string,
  year: number,
): Promise<FinancialSubCategory> {
  const { data } = await client.post<FinancialSubCategory>('/v1/financial-structure/subcategories', {
    categoryCode,
    name,
    year,
  });
  return data;
}

export async function updateFinancialSubCategory(
  id: number,
  name: string,
  year: number,
): Promise<FinancialSubCategory> {
  const { data } = await client.put<FinancialSubCategory>(`/v1/financial-structure/subcategories/${id}`, {
    name,
    year,
  });
  return data;
}

export async function deleteFinancialSubCategory(id: number, year: number): Promise<void> {
  await client.delete(`/v1/financial-structure/subcategories/${id}`, { params: { year } });
}

export async function fetchLineItemTemplates(categoryCode?: Tab): Promise<LineItemTemplate[]> {
  const { data } = await client.get<LineItemTemplate[]>('/v1/financial-structure/template-items', {
    params: categoryCode ? { categoryCode } : undefined,
  });
  return data;
}

export async function createLineItemTemplate(
  categoryCode: Tab,
  subCategoryId: number | null,
  name: string,
  year: number,
): Promise<LineItemTemplate> {
  const { data } = await client.post<LineItemTemplate>('/v1/financial-structure/template-items', {
    categoryCode,
    subCategoryId,
    name,
    year,
  });
  return data;
}

export async function updateLineItemTemplate(
  id: number,
  name: string,
  subCategoryId: number | null,
  year: number,
): Promise<LineItemTemplate> {
  const { data } = await client.put<LineItemTemplate>(`/v1/financial-structure/template-items/${id}`, {
    name,
    subCategoryId,
    year,
  });
  return data;
}

export async function deleteLineItemTemplate(id: number, year: number): Promise<void> {
  await client.delete(`/v1/financial-structure/template-items/${id}`, { params: { year } });
}

export async function toggleLineItemTemplate(id: number, enabled: boolean, year: number): Promise<void> {
  await client.post(`/v1/financial-structure/template-items/${id}/toggle`, { enabled, year });
}

export async function syncFinancialStructureYear(year: number): Promise<{ added: number }> {
  const { data } = await client.post<{ added: number }>('/v1/financial-structure/sync-year', null, {
    params: { year },
  });
  return data;
}
