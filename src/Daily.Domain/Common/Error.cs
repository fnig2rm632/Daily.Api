namespace Daily.Domain.Common;

public record Error(string Message, ErrorType ErrorType)
{
    public static Error None => new(string.Empty, ErrorType.None);

    private static Error Validation(string message = "Invalid data format") => new(message, ErrorType.Validation);
    private static Error NotFound(string message = "Resource not found") => new(message, ErrorType.NotFound);
    private static Error BusinessRule(string message = "Broken business rule") => new(message, ErrorType.BusinessRule);
    private static Error Conflict(string message = "Conflict data") => new(message, ErrorType.Conflict);
    private static Error Internal(string message = "Something went wrong") => new(message, ErrorType.Internal);
    private static Error Unavailable(string message = "Service Unavailable") => new(message, ErrorType.Unavailable);
    private static Error Timeout(string message = "Gateway Timeout") => new(message, ErrorType.Timeout);
    private static Error Unauthorized(string message = "Unauthorized") => new(message, ErrorType.Unauthorized);

    public static class User
    {
        public static Error EmptyId => Validation("User cannot have empty id");
        public static Error EmptyLogin => Validation("User cannot have empty login");
        public static Error LoginTooLong(int maxLength) => Validation($"Login cannot exceed {maxLength} characters");
        public static Error EmptyPassword => Validation("User cannot have empty password");
        public static Error PasswordTooLong(int maxLength) => Validation($"Password cannot exceed {maxLength} characters");
        public static Error LoginExists => Conflict("User with this login already exists");
        public static Error InvalidCredentials => Unauthorized("Invalid login or password");
        public static Error UserNotFound => NotFound("User not found");
    }

    public static class TaskType
    {
        public static Error EmptyId => Validation("Task type cannot have empty id");
        public static Error EmptyTitle => Validation("Task type cannot have empty title");
        public static Error TitleTooLong(int maxLength) => Validation($"Task type title cannot exceed {maxLength} characters");
        public static Error TitleExists => Conflict("Task type with this title already exists");
        public static Error InUse => Conflict("Task type is used by tasks");
        public static Error TaskTypeNotFound => NotFound("Task type not found");
    }

    public static class Task
    {
        public static Error EmptyId => Validation("Task cannot have empty id");
        public static Error EmptyTaskTypeId => Validation("Task cannot have empty task type id");
        public static Error EmptyPerformerId => Validation("Task cannot have empty performer id");
        public static Error EmptyCreatorId => Validation("Task cannot have empty creator id");
        public static Error PriorityOutOfRange => Validation("Task priority must be between 1 and 5");
        public static Error ComplexityOutOfRange => Validation("Task complexity must be between 1 and 5");
        public static Error DescriptionTooLong(int maxLength) => Validation($"Task description cannot exceed {maxLength} characters");
        public static Error CannotStart => BusinessRule("Task can be started only from new status");
        public static Error CannotComplete => BusinessRule("Task can be completed only from in-progress status");
        public static Error AlreadyCompleted => Conflict("Task is already completed");
        public static Error CannotFreeze => BusinessRule("Completed task cannot be frozen");
        public static Error CannotUnfreeze => BusinessRule("Only frozen task can be unfrozen");
        public static Error EmptyCompletedById => Validation("Task cannot be completed without performer id");
        public static Error CompletedAtInFuture => Validation("Completion date cannot be in future");
        public static Error TaskNotFound => NotFound("Task not found");
    }

    public static class Schedule
    {
        public static Error EmptyUserId => Validation("Schedule cannot have empty user id");
        public static Error WeekendTooShort => Validation("Weekend length must be at least 1 day");
        public static Error JobDayNegative => Validation("Work phase length cannot be negative");
        public static Error ScheduleNotFound => NotFound("Schedule not found");
        public static Error EmptyDate => Validation("Exception date is required");
        public static Error EmptyKind => Validation("Exception kind is required");
        public static Error InvalidKind(string kind) => Validation($"Unknown exception kind: {kind}");
        public static Error ExceptionExists => Conflict("Schedule exception for this date already exists");
        public static Error ExceptionNotFound => NotFound("Schedule exception not found");
        public static Error NoteTooLong(int maxLength) => Validation($"Exception note cannot exceed {maxLength} characters");
    }

    public static class EventType
    {
        public static Error EmptyId => Validation("Event type cannot have empty id");
        public static Error EmptyTitle => Validation("Event type cannot have empty title");
        public static Error TitleTooLong(int maxLength) => Validation($"Event type title cannot exceed {maxLength} characters");
        public static Error EmptySymbol => Validation("Event type cannot have empty symbol");
        public static Error SymbolTooLong(int maxLength) => Validation($"Event type symbol cannot exceed {maxLength} characters");
        public static Error TitleExists => Conflict("Event type with this title already exists");
        public static Error InUse => Conflict("Event type is used by events");
        public static Error EventTypeNotFound => NotFound("Event type not found");
    }

    public static class Event
    {
        public static Error EmptyId => Validation("Event cannot have empty id");
        public static Error EmptyEventTypeId => Validation("Event cannot have empty event type id");
        public static Error EmptyUserId => Validation("Event cannot have empty user id");
        public static Error EmptyStartDate => Validation("Event start date is required");
        public static Error IntervalOutOfRange => Validation("Repeat interval must be between 1 and 60");
        public static Error EndBeforeStart => Validation("End date cannot be before start date");
        public static Error TitleTooLong(int maxLength) => Validation($"Event title cannot exceed {maxLength} characters");
        public static Error NoteTooLong(int maxLength) => Validation($"Event note cannot exceed {maxLength} characters");
        public static Error AmountOutOfRange => Validation("Event amount must be greater than zero");
        public static Error ExpenseBindingInvalid => Validation("Amount and expense type must be filled together");
        public static Error EventNotFound => NotFound("Event not found");
    }

    public static class Common
    {
        public static Error InvalidPage => Validation("Page must be greater than zero");
        public static Error InvalidPageSize(int maxPageSize) => Validation($"Page size must be between 1 and {maxPageSize}");
        public static Error InvalidStatus(string status) => Validation($"Unknown status: {status}");
        public static Error InvalidDateRange => Validation("Start date cannot be greater than end date");
        public static Error PeriodTooLong(int maxDays) => Validation($"Period cannot exceed {maxDays} days");
    }

    public static class Finance
    {
        public static Error EmptyTypeId => Validation("Finance entry cannot have empty type id");
        public static Error EmptyUserId => Validation("Finance entry cannot have empty user id");
        public static Error EmptyDate => Validation("Finance entry date is required");
        public static Error CostNotPositive => Validation("Cost must be greater than zero");
        public static Error DescriptionTooLong(int maxLength) => Validation($"Description cannot exceed {maxLength} characters");
        public static Error EmptyTitle => Validation("Type title cannot be empty");
        public static Error TitleTooLong(int maxLength) => Validation($"Type title cannot exceed {maxLength} characters");
        public static Error TitleExists => Conflict("Type with this title already exists");
        public static Error InUse => Conflict("Type is used by entries");
        public static Error TypeNotFound => NotFound("Finance type not found");
        public static Error EntryNotFound => NotFound("Finance entry not found");
        public static Error InvalidGroupBy(string groupBy) => Validation($"Unknown grouping: {groupBy}");
        public static Error InvalidKind(string kind) => Validation($"Unknown finance kind: {kind}");
        public static Error AmountNegative => Validation("Amount cannot be negative");
        public static Error PayDayNotFound => NotFound("Pay day not found");
    }

    public static class Stats
    {
        public static Error InvalidGroupBy(string groupBy) => Validation($"Unknown grouping: {groupBy}");
    }

    public static class Database
    {
        public static Error ConnectionFailed => Unavailable("Connection to server failed");
        public static Error TimeoutGateway => Timeout("Timeout connection to server");
        public static Error InternalServer => Internal("Internal Server Error");
        public static Error NoCompleted => NotFound("The action could not be completed.");
        public static Error Duplicate => Conflict("Record already exists");
    }
}

public enum ErrorType
{
    None = 000,
    Validation = 400,
    Unauthorized = 401,
    NotFound = 404,
    BusinessRule = 422,
    Conflict = 409,
    Unavailable = 503,
    Internal = 500,
    Timeout = 504
}
