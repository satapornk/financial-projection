import { useQuery } from '@tanstack/react-query';
import { fetchYearTrend, fetchAllTimeTrend } from '../api/dashboard';

export function useDashboardTrend(year: number | 'all') {
  const query = useQuery({
    queryKey: ['dashboard-trend', year],
    queryFn: () => year === 'all' ? fetchAllTimeTrend() : fetchYearTrend(year),
    staleTime: 30_000,
  });

  return {
    data: query.data ?? null,
    isLoading: query.isLoading,
    error: query.isError ? 'โหลดข้อมูลไม่สำเร็จ' : null,
  };
}
