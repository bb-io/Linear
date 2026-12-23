namespace Apps.Linear.Constants;

public static class GraphQlFields
{
        public const string ProjectUpdate = """
        id
        body
        url
        health
        isDiffHidden
        createdAt
        updatedAt
        project { id name }
        user { id name }
        """;

    public const string ProjectLabel = """
        id
        name
        description
        color
        isGroup
        createdAt
        updatedAt
        """;

    public const string Issue = """
        id
        identifier
        url
        title
        description
        priority
        priorityLabel
        dueDate
        estimate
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
        documentContent { issue { id identifier title } }
        user { id name email }
        """;

    public const string Label = """
        id
        name
        team { id key name }
        parent { id name }
        """;

    public const string Attachment = """
        id
        title
        subtitle
        url
        sourceType
        createdAt
        updatedAt
        issue { id identifier title }
        creator { id name email }
        """;

    public const string RelatedIssue = """
        id
        identifier
        title
        url
        state { id name }
        """;

    public const string Cycle = """
        id
        number
        name
        description
        startsAt
        endsAt
        completedAt
        isActive
        isPast
        isFuture
        progress
        team { id key name }
        """;

    public const string Project = """
        id
        name
        description
        url
        status { id name type }
        labels(first: 20) { nodes { id name } }
        teams(first: 20) { nodes { id key name } }
        lead { id name email }
        members(first: 50) { nodes { id name email } }
        startDate
        targetDate
        createdAt
        updatedAt
        """;

    public const string User = """
        id
        name
        displayName
        email
        active
        admin
        createdAt
        """;
}
