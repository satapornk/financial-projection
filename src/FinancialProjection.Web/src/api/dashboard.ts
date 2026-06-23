import client from './client';
import type { Ratios, TrendData } from '../types';

export async function fetchRatios(year: number, month?: number): Promise<Ratios> {
  const params: Record<string, number> = { year };
  if (month !== undefined) params.month = month;
  const { data } = await client.get<Ratios>('/v1/dashboard/ratios', { params });
  return data;
}

export async function fetchYearTrend(year: number): Promise<TrendData> {
  const { data } = await client.get<TrendData>('/v1/dashboard/trend', { params: { year } });
  return data;
}

export async function fetchAllTimeTrend(): Promise<TrendData> {
  const { data } = await client.get<TrendData>('/v1/dashboard/trend/all');
  return data;
}
