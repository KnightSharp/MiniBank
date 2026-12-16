using MiniBank.Domain.Exceptions;

namespace MiniBank.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; private set; }
    public string ActorId { get; private set; } = null!;
    public string Action { get; private set; } = null!;
    public string EntityName { get; private set; } = null!;
    public string EntityId { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(string actorId, string action, string entityName, string entityId)
    {
        if (string.IsNullOrWhiteSpace(actorId)
            || string.IsNullOrWhiteSpace(action)
            || string.IsNullOrWhiteSpace(entityName)
            || string.IsNullOrWhiteSpace(entityId))
        {
            throw new InvalidAuditLogException("Les informations de l'entrée d'audit sont obligatoires.");
        }

        return new AuditLog
        {
            Id = Guid.NewGuid(),
            ActorId = actorId.Trim(),
            Action = action.Trim(),
            EntityName = entityName.Trim(),
            EntityId = entityId.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
}
