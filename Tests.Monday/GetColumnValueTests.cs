using Apps.Monday.Constants;
using Apps.Monday.Models.Dtos;
using Apps.Monday.Models.Requests;
using Apps.Monday.Models.Responses.Items;
using Blackbird.Applications.Sdk.Common.Exceptions;
using FluentAssertions;
using Newtonsoft.Json;

namespace Tests.Monday;

[TestClass]
public class GetColumnValueTests
{
    private static readonly GetColumnValueRequest Input = new() { BoardId = "123", ItemId = "456", ColumnId = "custom_id" };

    [DataTestMethod]
    [DataRow("text", "Hello", "{\"text\":\"Hello\"}")]
    [DataRow("long_text", "Long text", "{\"text\":\"Long text\"}")]
    [DataRow("status", "Done", "{\"index\":1}")]
    [DataRow("dropdown", "One, Two", "{\"ids\":[1,2]}")]
    [DataRow("numbers", "42", "42")]
    [DataRow("date", "2025-01-01", "{\"date\":\"2025-01-01\"}")]
    [DataRow("text", "", null)]
    [DataRow("text", null, null)]
    public void FromQuery_PreservesColumnValues(string type, string? text, string? value)
    {
        var json = JsonConvert.SerializeObject(new { data = new { items = new[] { new { board = new { id = "123" }, column_values = new[] { new { id = "custom_id", type, text, value, column = new { title = "Custom" } } } } } } });
        var data = JsonConvert.DeserializeObject<DataWrapperDto<ColumnValueQueryResponse>>(json, JsonConfig.JsonSettings)!.Data;

        var result = GetColumnValueResponse.FromQuery(data, Input);

        result.Id.Should().Be("custom_id");
        result.Title.Should().Be("Custom");
        result.Type.Should().Be(type);
        result.Text.Should().Be(text);
        result.Value.Should().Be(value);
    }

    [TestMethod]
    public void FromQuery_MissingItem_Throws()
    {
        var action = () => GetColumnValueResponse.FromQuery(new ColumnValueQueryResponse(), Input);
        action.Should().Throw<PluginApplicationException>().WithMessage("*item*456*");
    }

    [TestMethod]
    public void FromQuery_MissingColumn_Throws()
    {
        var data = new ColumnValueQueryResponse { Items = [new() { Board = new() { Id = "123" } }] };
        var action = () => GetColumnValueResponse.FromQuery(data, Input);
        action.Should().Throw<PluginApplicationException>().WithMessage("*column*custom_id*");
    }

    [TestMethod]
    public void FromQuery_WrongBoard_Throws()
    {
        var data = new ColumnValueQueryResponse { Items = [new() { Board = new() { Id = "999" } }] };
        var action = () => GetColumnValueResponse.FromQuery(data, Input);
        action.Should().Throw<PluginApplicationException>().WithMessage("*board*123*");
    }
}
