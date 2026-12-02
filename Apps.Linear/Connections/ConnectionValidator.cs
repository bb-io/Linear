using Apps.Linear.Api;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Connections;

public class ConnectionValidator(InvocationContext invocationContext)
    : BaseInvocable(invocationContext), IConnectionValidator
{
    private const string ViewerQuery = "query { result: viewer { id name email } }";

    public async ValueTask<ConnectionValidationResponse> ValidateConnection(
        IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProviders,
        CancellationToken cancellationToken)
    {
        try
        {
            var client = new LinearClient(authenticationCredentialsProviders);
            await client.ExecuteGraphQl<UserDto>(ViewerQuery);

            return new()
            {
                IsValid = true,
                Message = "Success"
            };
        }
        catch (Exception ex)
        {
            InvocationContext.Logger?.LogError($"[LinearConnectionValidator] Connection validation failed: {ex.Message}", []);

            return new()
            {
                IsValid = false,
                Message = ex.Message
            };
        }
    }
}
