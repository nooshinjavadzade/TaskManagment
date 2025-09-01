using MediatR;

public record TaskCreatedEvent(int Id, string Title, string? Description, bool IsCompleted) : INotification;