import client from './client';
import type { ProjectionSettings, ScenarioData, GoalData } from '../types';

export async function fetchProjectionSettings(): Promise<ProjectionSettings | null> {
  const { data } = await client.get<ProjectionSettings | null>('/v1/projection/settings');
  return data;
}

export async function saveProjectionSettings(settings: ProjectionSettings): Promise<void> {
  await client.put('/v1/projection/settings', settings);
}

export async function fetchScenario(): Promise<ScenarioData> {
  const { data } = await client.get<ScenarioData>('/v1/projection/scenario');
  return data;
}

export async function fetchGoal(): Promise<GoalData> {
  const { data } = await client.get<GoalData>('/v1/projection/goal');
  return data;
}
