namespace Daily.Api.Contracts.Schedule;

public record AddExceptionRequest(DateOnly Date, string Kind, string? Note);
