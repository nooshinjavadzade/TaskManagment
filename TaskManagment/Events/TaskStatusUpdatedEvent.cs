using MediatR;

public record TaskStatusUpdatedEvent(int id, bool IsCompleted) : INotification;