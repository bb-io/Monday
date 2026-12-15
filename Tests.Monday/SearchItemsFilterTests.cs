using Apps.Monday.Actions;
using Apps.Monday.Models.Requests;
using Apps.Monday.Models.Responses.Items;

namespace Tests.Monday;

[TestClass]
public class SearchItemsFilterTests
{
    private static ItemResponse Item(string name, string status) => new()
    {
        Name = name,
        ColumnValues = [new ColumnValueResponse { Type = "status", Text = status }]
    };

    [TestMethod]
    public void FiltersCombineNameAndStatusAcrossAllItems()
    {
        // Represent items accumulated from two pages, with the match on the second page.
        var items = new[] { Item("Alpha", "Done"), Item("Beta task", "Working"), Item("Another TASK", "Done") };

        Assert.AreEqual(3, ItemActions.FilterItems(items, null).TotalCount);
        Assert.AreEqual(3, ItemActions.FilterItems(items, new() { ItemNameContains = " ", Status = "\t" }).TotalCount);
        Assert.AreEqual(2, ItemActions.FilterItems(items, new() { ItemNameContains = "tAsK" }).TotalCount);
        Assert.AreEqual(2, ItemActions.FilterItems(items, new() { Status = "dOnE" }).TotalCount);
        var both = ItemActions.FilterItems(items, new() { ItemNameContains = "task", Status = "DONE" });
        Assert.AreEqual(1, both.TotalCount);
        Assert.AreEqual("Another TASK", both.Items.Single().Name);
        var empty = ItemActions.FilterItems(items, new() { Status = "don" });
        Assert.AreEqual(0, empty.TotalCount);
        Assert.AreEqual(0, empty.Items.Count);
    }
}
