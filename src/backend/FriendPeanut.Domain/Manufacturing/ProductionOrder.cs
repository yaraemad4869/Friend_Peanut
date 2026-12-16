namespace FriendPeanut.Domain.Manufacturing;

public enum ProductionOrderStatus { Running, Completed, Cancelled }

public sealed class ProductionOrder
{
    public Guid Id { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public Guid FactoryId { get; private set; }
    public Guid RunDefinitionId { get; private set; }
    public Guid? ExternalCustomerId { get; private set; }
    public ProductionOrderStatus Status { get; private set; }
    public decimal TotalInputMass { get; private set; }
    public decimal TotalOutputMass { get; private set; }
    public decimal DifferenceMass { get; private set; }
    public long Version { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private ProductionOrder() { }

    public ProductionOrder(Guid id, string number, Guid factoryId, Guid runDefinitionId, Guid? externalCustomerId)
    {
        if (id == Guid.Empty) throw new ArgumentException("Order ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Order number is required.", nameof(number));
        if (factoryId == Guid.Empty) throw new ArgumentException("Factory ID is required.", nameof(factoryId));
        if (runDefinitionId == Guid.Empty) throw new ArgumentException("Run definition ID is required.", nameof(runDefinitionId));

        Id = id;
        Number = number;
        FactoryId = factoryId;
        RunDefinitionId = runDefinitionId;
        ExternalCustomerId = externalCustomerId;
        Status = ProductionOrderStatus.Running;
        CreatedAtUtc = DateTime.UtcNow;
        Version = 1;
    }

    public void Complete(decimal totalInput, decimal totalOutput)
    {
        if (Status != ProductionOrderStatus.Running)
            throw new InvalidOperationException("Only running orders can be completed.");
        if (totalInput < 0 || totalOutput < 0)
            throw new ArgumentException("Masses cannot be negative.");
        if (totalOutput > totalInput)
            throw new InvalidOperationException("Outputs cannot exceed inputs (MFG-06).");

        TotalInputMass = Math.Round(totalInput, 3, MidpointRounding.AwayFromZero);
        TotalOutputMass = Math.Round(totalOutput, 3, MidpointRounding.AwayFromZero);
        DifferenceMass = Math.Round(totalInput - totalOutput, 3, MidpointRounding.AwayFromZero);
        Status = ProductionOrderStatus.Completed;
        Version++;
    }

    public void Cancel()
    {
        if (Status != ProductionOrderStatus.Running)
            throw new InvalidOperationException("Only running orders can be cancelled.");
        Status = ProductionOrderStatus.Cancelled;
        Version++;
    }
}