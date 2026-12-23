namespace Apps.Linear.Constants;

public static class GraphQlOperations
{
    public const string CheckProjectIssueStatuses = """
        query($projectId: String!, $statusIds: [ID!]!) {
            result: project(id: $projectId) {
                existingIssues: issues(first: 1) { nodes { id } }
                blockingIssues: issues(first: 1, filter: { state: { id: { nin: $statusIds } } }) { nodes { id } }
            }
        }
        """;

    public const string CreateProject = $$"""
        mutation($input: ProjectCreateInput!) {
            result: projectCreate(input: $input) { success project { {{GraphQlFields.Project}} } }
        }
        """;

    public const string CreateProjectLink = """
        mutation($input: EntityExternalLinkCreateInput!) {
            result: entityExternalLinkCreate(input: $input) {
                success entityExternalLink { id label url }
            }
        }
        """;

    public const string GetViewer = """
        query {
            result: viewer { id name email }
        }
        """;

    public const string GetIssue = $$"""
        query($id: String!) {
            result: issue(id: $id) { {{GraphQlFields.Issue}} }
        }
        """;

    public const string SearchIssues = $$"""
        query($filter: IssueFilter, $first: Int, $after: String) {
            result: issues(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Issue}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string SearchIssueReferences = """
        query($filter: IssueFilter, $first: Int, $after: String) {
            result: issues(filter: $filter, first: $first, after: $after, orderBy: updatedAt) {
                nodes { id identifier title }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string CreateIssue = $$"""
        mutation($input: IssueCreateInput!) {
            result: issueCreate(input: $input) { success issue { {{GraphQlFields.Issue}} } }
        }
        """;

    public const string UpdateIssue = $$"""
        mutation($id: String!, $input: IssueUpdateInput!) {
            result: issueUpdate(id: $id, input: $input) { success issue { {{GraphQlFields.Issue}} } }
        }
        """;

    public const string GetComment = $$"""
        query($id: String!) {
            result: comment(id: $id) { {{GraphQlFields.Comment}} }
        }
        """;

    public const string SearchComments = $$"""
        query($filter: CommentFilter, $first: Int, $after: String) {
            result: comments(filter: $filter, first: $first, after: $after, orderBy: createdAt) {
                nodes { {{GraphQlFields.Comment}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string CreateComment = $$"""
        mutation($input: CommentCreateInput!) {
            result: commentCreate(input: $input) { success comment { {{GraphQlFields.Comment}} } }
        }
        """;

    public const string UpdateComment = $$"""
        mutation($id: String!, $input: CommentUpdateInput!) {
            result: commentUpdate(id: $id, input: $input) { success comment { {{GraphQlFields.Comment}} } }
        }
        """;

    public const string DeleteComment = """
        mutation($id: String!) {
            result: commentDelete(id: $id) { success }
        }
        """;

    public const string CreateAttachment = $$"""
        mutation($input: AttachmentCreateInput!) {
            result: attachmentCreate(input: $input) { success attachment { {{GraphQlFields.Attachment}} } }
        }
        """;

    public const string SearchIssueAttachments = $$"""
        query($id: String!, $filter: AttachmentFilter, $first: Int, $after: String) {
            result: issue(id: $id) {
                connection: attachments(filter: $filter, first: $first, after: $after) {
                    nodes { {{GraphQlFields.Attachment}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string PrepareFileUpload = """
        mutation($contentType: String!, $filename: String!, $size: Int!) {
            result: fileUpload(contentType: $contentType, filename: $filename, size: $size) {
                success
                uploadFile { uploadUrl assetUrl headers { key value } }
            }
        }
        """;

    public const string CreateIssueRelation = $$"""
        mutation($input: IssueRelationCreateInput!) {
            result: issueRelationCreate(input: $input) {
                success
                issueRelation {
                    id
                    type
                    issue { {{GraphQlFields.RelatedIssue}} }
                    relatedIssue { {{GraphQlFields.RelatedIssue}} }
                }
            }
        }
        """;

    public const string SearchOutgoingIssueRelations = $$"""
        query($id: String!, $first: Int, $after: String) {
            result: issue(id: $id) {
                connection: relations(first: $first, after: $after) {
                    nodes { id type relatedIssue { {{GraphQlFields.RelatedIssue}} } }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string SearchIncomingIssueRelations = $$"""
        query($id: String!, $first: Int, $after: String) {
            result: issue(id: $id) {
                connection: inverseRelations(first: $first, after: $after) {
                    nodes { id type issue { {{GraphQlFields.RelatedIssue}} } }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string GetCycle = $$"""
        query($id: String!) {
            result: cycle(id: $id) { {{GraphQlFields.Cycle}} }
        }
        """;

    public const string SearchCycles = $$"""
        query($filter: CycleFilter, $first: Int, $after: String) {
            result: cycles(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Cycle}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string GetProject = $$"""
        query($id: String!) {
            result: project(id: $id) { {{GraphQlFields.Project}} }
        }
        """;

    public const string GetProjectHealth = """
        query($id: String!) {
            result: project(id: $id) { id health }
        }
        """;

    public const string CreateProjectUpdate = $$"""
        mutation($input: ProjectUpdateCreateInput!) {
            result: projectUpdateCreate(input: $input) {
                success
                projectUpdate { {{GraphQlFields.ProjectUpdate}} }
            }
        }
        """;

    public const string UpdateProjectUpdate = $$"""
        mutation($id: String!, $input: ProjectUpdateUpdateInput!) {
            result: projectUpdateUpdate(id: $id, input: $input) {
                success
                projectUpdate { {{GraphQlFields.ProjectUpdate}} }
            }
        }
        """;

    public const string SearchProjectUpdates = $$"""
    query($filter: ProjectUpdateFilter, $first: Int, $after: String) {
        result: projectUpdates(
            filter: $filter,
            first: $first,
            after: $after,
            orderBy: createdAt
        ) {
            nodes { {{GraphQlFields.ProjectUpdate}} }
            pageInfo { hasNextPage endCursor }
        }
    }
    """;

    public const string SearchProjects = $$"""
        query($filter: ProjectFilter, $first: Int, $after: String) {
            result: projects(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Project}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string SearchProjectReferences = """
        query($filter: ProjectFilter, $first: Int, $after: String) {
            result: projects(filter: $filter, first: $first, after: $after, orderBy: updatedAt) {
                nodes { id name }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string UpdateProject = $$"""
        mutation($id: String!, $input: ProjectUpdateInput!) {
            result: projectUpdate(id: $id, input: $input) { success project { {{GraphQlFields.Project}} } }
        }
        """;

    public const string AddProjectLabel = """
        mutation($id: String!, $labelId: String!) {
            result: projectAddLabel(id: $id, labelId: $labelId) { success }
        }
        """;

    public const string GetProjectLabelForAssignment = """
        query($id: String!) {
            result: projectLabel(id: $id) { id name isGroup parent { id name groupType } }
        }
        """;

    public const string SearchAssignedProjectLabelsForAssignment = """
        query($id: String!, $first: Int, $after: String) {
            result: project(id: $id) {
                connection: labels(first: $first, after: $after) {
                    nodes { id name isGroup parent { id name groupType } }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string SearchProjectStatuses = """
        query($first: Int, $after: String) {
            result: projectStatuses(first: $first, after: $after) {
                nodes { id name type }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string SearchProjectLabels = """
        query($filter: ProjectLabelFilter, $first: Int, $after: String) {
            result: projectLabels(filter: $filter, first: $first, after: $after) {
                nodes { id name }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string GetProjectLabel = $$"""
        query($id: String!) {
            result: projectLabel(id: $id) { {{GraphQlFields.ProjectLabel}} }
        }
        """;

    public const string SearchAssignedProjectLabels = $$"""
        query($id: String!, $filter: ProjectLabelFilter, $first: Int, $after: String) {
            result: project(id: $id) {
                connection: labels(filter: $filter, first: $first, after: $after) {
                    nodes { {{GraphQlFields.ProjectLabel}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string SearchProjectLabelChildren = $$"""
        query($id: String!, $first: Int, $after: String) {
            result: projectLabel(id: $id) {
                connection: children(first: $first, after: $after) {
                    nodes { {{GraphQlFields.ProjectLabel}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string GetUser = $$"""
        query($id: String!) {
            result: user(id: $id) { {{GraphQlFields.User}} }
        }
        """;

    public const string SearchUsers = $$"""
        query($filter: UserFilter, $includeDisabled: Boolean, $first: Int, $after: String) {
            result: users(filter: $filter, includeDisabled: $includeDisabled, first: $first, after: $after) {
                nodes { {{GraphQlFields.User}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string SearchTeamMembers = $$"""
        query($teamId: String!, $filter: UserFilter, $includeDisabled: Boolean, $first: Int, $after: String) {
            result: team(id: $teamId) {
                connection: members(filter: $filter, includeDisabled: $includeDisabled, first: $first, after: $after) {
                    nodes { {{GraphQlFields.User}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string SearchTeams = """
        query($filter: TeamFilter, $first: Int, $after: String) {
            result: teams(filter: $filter, first: $first, after: $after) {
                nodes { id key name }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string GetWorkflowState = """
        query($id: String!) {
            result: workflowState(id: $id) { id name }
        }
        """;

    public const string SearchWorkflowStates = """
        query($filter: WorkflowStateFilter, $first: Int, $after: String) {
            result: workflowStates(filter: $filter, first: $first, after: $after) {
                nodes { id name team { id key name } }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string SearchLabels = $$"""
        query($filter: IssueLabelFilter, $first: Int, $after: String) {
            result: issueLabels(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Label}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public const string SearchIssueLabels = $$"""
        query($id: String!, $filter: IssueLabelFilter, $first: Int, $after: String) {
            result: issue(id: $id) {
                connection: labels(filter: $filter, first: $first, after: $after) {
                    nodes { {{GraphQlFields.Label}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    public const string CreateWebhook = """
        mutation($input: WebhookCreateInput!) {
            result: webhookCreate(input: $input) { success webhook { id url enabled } }
        }
        """;

    public const string DeleteWebhook = """
        mutation($id: String!) {
            result: webhookDelete(id: $id) { success }
        }
        """;

    public const string SearchWebhooks = """
        query($first: Int, $after: String) {
            result: webhooks(first: $first, after: $after) {
                nodes { id url enabled }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;
}
