using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Connections;

public class ConnectionValidator(InvocationContext invocationContext)
    : BaseInvocable(invocationContext), IConnectionValidator
{
    public async ValueTask<ConnectionValidationResponse> ValidateConnection(
        IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProviders,
        CancellationToken cancellationToken)
    {
        try
        {
            var client = new LinearClient(authenticationCredentialsProviders);
            await client.ExecuteGraphQl<UserDto>(GraphQlOperations.GetViewer);

            return new() { IsValid = true, Message = "Success" };
        }
        catch (PluginMisconfigurationException ex)
        {
            InvocationContext.Logger?.LogError($"[LinearConnectionValidator] Linear rejected the API key: {ex.Message}", []);

            return new() { IsValid = false, Message = ex.Message };
        }
        catch (Exception ex)
        {
            InvocationContext.Logger?.LogWarning($"[LinearConnectionValidator] Could not verify the API key: {ex.Message}", []);

            return new() { IsValid = true, Message = ex.Message };
        }
    }
}
