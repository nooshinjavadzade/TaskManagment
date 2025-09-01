using MediatR;

public record UserDeletedEvent(int id) : INotification;