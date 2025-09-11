using System;

namespace storagetrigger;

public class TableOrder
{
    public string? PartitionKey { get; set; }
    public string? RowKey { get; set; }
    public decimal Price { get; set; }
}
