using MediatR;

public record UserCreatedEvent(int id , string Name, int? Age) : INotification;