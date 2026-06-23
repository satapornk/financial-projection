import { useState, useCallback } from 'react';
import type { ProjectionSettings, ScenarioData, GoalData } from '../types';
import {
  fetchProjectionSettings,
  saveProjectionSettings,
  fetchScenario,
  fetchGoal,
} from '../api/projection';

interface UseProjectionReturn {
  settings: ProjectionSettings | null;
  scenario: ScenarioData | null;
  goal: GoalData | null;
  isLoadingSettings: boolean;
  isCalculating: boolean;
  error: string | null;
  loadSettings: () => Promise<void>;
  calculate: (settings: ProjectionSettings) => Promise<void>;
}

export function useProjection(): UseProjectionReturn {
  const [settings, setSettings] = useState<ProjectionSettings | null>(null);
  const [scenario, setScenario] = useState<ScenarioData | null>(null);
  const [goal, setGoal] = useState<GoalData | null>(null);
  const [isLoadingSettings, setIsLoadingSettings] = useState(false);
  const [isCalculating, setIsCalculating] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadSettings = useCallback(async () => {
    setIsLoadingSettings(true);
    setError(null);
    try {
      const saved = await fetchProjectionSettings();
      setSettings(saved ?? {
        annualReturnRate: null,
        inflationRate: null,
        monthlySavings: null,
        annualSalaryGrowth: null,
        oneTimeExpensePerYear: null,
        projectionYears: 10,
        goalTargetAmount: null,
        goalTargetYears: null,
      });
    } catch {
      setError('โหลดข้อมูลไม่สำเร็จ');
    } finally {
      setIsLoadingSettings(false);
    }
  }, []);

  const calculate = useCallback(async (newSettings: ProjectionSettings) => {
    setIsCalculating(true);
    setError(null);
    try {
      await saveProjectionSettings(newSettings);
      setSettings(newSettings);
      const [scenarioData, goalData] = await Promise.all([fetchScenario(), fetchGoal()]);
      setScenario(scenarioData);
      setGoal(goalData);
    } catch {
      setError('คำนวณไม่สำเร็จ กรุณาลองอีกครั้ง');
    } finally {
      setIsCalculating(false);
    }
  }, []);

  return { settings, scenario, goal, isLoadingSettings, isCalculating, error, loadSettings, calculate };
}
