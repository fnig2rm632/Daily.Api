namespace Daily.Api.Contracts.Schedule;

public record SetScheduleRequest(DateOnly StartDate, short WeekendDay, short JobDay);
