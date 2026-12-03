using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class SearchCommentsRequest
{
    [Display("Text contains", Description = "Only return comments that contain this text, ignoring capitalization.")]
    public string? TextContains { get; set; }

    [Display("Author ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? AuthorId { get; set; }

    [Display("Created after")]
    public DateTime? CreatedAfter { get; set; }

    [Display("Created before")]
    public DateTime? CreatedBefore { get; set; }

    [Display("Sort order", Description = "Order of the comments by creation date. Newest first by default.")]
    [StaticDataSource(typeof(CommentSortOrderDataHandler))]
    public string? SortOrder { get; set; }

    [Display("Limit", Description = "The maximum number of comments to return. Set it to 1 with newest first to get the latest matching comment.")]
    public int? Limit { get; set; }
}
