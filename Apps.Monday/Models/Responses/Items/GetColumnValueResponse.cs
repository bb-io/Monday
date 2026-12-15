using Apps.Monday.Models.Requests;
using Apps.Monday.Models.Responses.Boards;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Monday.Models.Responses.Items;

public class GetColumnValueResponse
{
    [Display("Column ID")]
    public string Id { get; set; } = string.Empty;

    [Display("Column title")]
    public string Title { get; set; } = string.Empty;

    [Display("Column type")]
    public string Type { get; set; } = string.Empty;

    [Display("Text value")]
    public string? Text { get; set; }

    [Display("Raw value")]
    public string? Value { get; set; }

    internal static GetColumnValueResponse FromQuery(ColumnValueQueryResponse? data, GetColumnValueRequest input)
    {
        var item = data?.Items?.FirstOrDefault();
        if (item == null)
            throw new PluginApplicationException($"Unable to find an item with the specified ID ({input.ItemId})");

        if (item.Board?.Id != input.BoardId)
            throw new PluginApplicationException($"Item with ID ({input.ItemId}) does not belong to board ({input.BoardId})");

        var column = item.ColumnValues?.FirstOrDefault(x => x.Id == input.ColumnId);
        if (column == null)
            throw new PluginApplicationException($"Unable to find a column with the specified ID ({input.ColumnId}) on item ({input.ItemId})");

        return new GetColumnValueResponse
        {
            Id = column.Id,
            Title = column.Column?.Title ?? string.Empty,
            Type = column.Type,
            Text = column.Text,
            Value = column.Value
        };
    }
}

public class ColumnValueQueryResponse
{
    public List<ColumnValueItemResponse> Items { get; set; } = new();
}

public class ColumnValueItemResponse
{
    public ParentBoardResponse? Board { get; set; }
    public List<ColumnValueGraphQlResponse> ColumnValues { get; set; } = new();
}

public class ColumnValueGraphQlResponse
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Text { get; set; }
    public string? Value { get; set; }
    public ColumnMetadataResponse? Column { get; set; }
}
