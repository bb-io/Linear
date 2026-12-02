namespace Apps.Linear.Constants;

public static class GraphQlFields
{
    public const string Issue = """
        id
        identifier
        url
        title
        description
        priority
        priorityLabel
        dueDate
        createdAt
        updatedAt
        team { id key name }
        state { id name }
        labels(first: 50) { nodes { id name } }
        parent { id identifier title }
        project { id name }
        cycle { id number name }
        assignee { id name email }
        creator { id name email }
        """;

    public const string Comment = """
        id
        body
        createdAt
        updatedAt
        issue { id identifier title }
        user { id name email }
        """;
}
