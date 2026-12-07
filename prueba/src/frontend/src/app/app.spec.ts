import { calendarDate, instant } from './display';
import { describe, it, expect } from 'vitest';
describe('Policy date display', () => {
  it('shows audit instants on the previous local date in Bogota', () => { expect(instant('2026-12-08T00:30:00Z', 'America/Bogota')).toBe('7 Dec 2026, 19:30'); });
  it('keeps coverage dates independent of the viewer time zone', () => { expect(calendarDate('2026-12-08')).toBe('8 Dec 2026'); });
  it('uses daylight saving transitions in Madrid', () => {
    expect(instant('2026-03-29T00:30:00Z', 'Europe/Madrid')).toBe('29 Mar 2026, 01:30');
    expect(instant('2026-03-29T01:30:00Z', 'Europe/Madrid')).toBe('29 Mar 2026, 03:30');
  });
});
