using MediatR;

public record TaskDeletedEvent(int Id) : INotification;