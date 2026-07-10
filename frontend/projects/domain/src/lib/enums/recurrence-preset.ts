/**
 * Recurrence authoring presets offered when creating a gathering (L2-014), per
 * the frozen contract. `WeeklyOn` pairs with a `byDay`; `Custom` pairs with a
 * validated RFC 5545 `rrule`.
 */
export enum RecurrencePreset {
  Weekdays = 'Weekdays',
  MonWedFri = 'MonWedFri',
  WeeklyOn = 'WeeklyOn',
  Custom = 'Custom',
}
