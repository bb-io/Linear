namespace Apps.Linear.Constants;

public static class GraphQlOperations
{
    public const string GetIssue = $$"""
        query($id: String!) {
            result: issue(id: $id) { {{GraphQlFields.Issue}} }
        }
        """;

    public const string UpdateIssue = $$"""
        mutation($id: String!, $input: IssueUpdateInput!) {
            result: issueUpdate(id: $id, input: $input) { success issue { {{GraphQlFields.Issue}} } }
        }
        """;
}
