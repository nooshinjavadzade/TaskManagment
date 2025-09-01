using MediatR;

public record UserNameUpdatedEvent(int id, string NewName) : INotification;