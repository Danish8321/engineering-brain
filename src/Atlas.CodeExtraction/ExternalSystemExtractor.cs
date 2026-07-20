namespace Atlas.CodeExtraction;

public static class ExternalSystemExtractor
{
    private static readonly IReadOnlyDictionary<string, string> KnownPackages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["StackExchange.Redis"] = "Redis",
        ["RabbitMQ.Client"] = "RabbitMQ",
        ["Stripe.net"] = "Stripe",
        ["Keycloak.AuthServices.Authentication"] = "Keycloak",
        ["Azure.Messaging.ServiceBus"] = "Azure Service Bus",
        ["Twilio"] = "Twilio",
        ["SendGrid"] = "SendGrid",
        ["Microsoft.Azure.Cosmos"] = "Cosmos DB",
    };

    public static IReadOnlyList<ExternalSystemReference> Extract(IEnumerable<string> packageReferences)
    {
        var results = new List<ExternalSystemReference>();

        foreach (var packageName in packageReferences)
        {
            if (KnownPackages.TryGetValue(packageName, out var externalSystemName))
            {
                results.Add(new ExternalSystemReference(packageName, externalSystemName));
            }
        }

        return results;
    }
}
