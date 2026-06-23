import { useQuery } from '@tanstack/react-query';
import { fetchRatios } from '../api/dashboard';

export function useRatios(year: number, month?: number) {
  return useQuery({
    queryKey: ['ratios', year, month],
    queryFn: () => fetchRatios(year, month),
    staleTime: 30_000,
  });
}
