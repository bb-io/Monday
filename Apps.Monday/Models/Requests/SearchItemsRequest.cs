using Blackbird.Applications.Sdk.Common;

namespace Apps.Monday.Models.Requests;

public class SearchItemsRequest
{
    [Display("Item name contains")]
    public string? ItemNameContains { get; set; }

    [Display("Status")]
    public string? Status { get; set; }
}
