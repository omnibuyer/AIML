namespace Helpdesk.Core.Exceptions;

/// <summary>The ticket was changed by someone else after it was loaded.</summary>
public class ConcurrencyConflictException(Exception innerException)
    : Exception("The ticket was changed by someone else.", innerException);
