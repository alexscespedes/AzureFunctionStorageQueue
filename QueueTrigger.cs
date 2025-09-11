using System;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using storagetrigger;

namespace Company.Function;

public class QueueTrigger
{
    private readonly ILogger<QueueTrigger> _logger;

    public QueueTrigger(ILogger<QueueTrigger> logger)
    {
        _logger = logger;
    }

    [Function(nameof(QueueTrigger))]
    [TableOutput("Order", Connection="appstorage90090030_STORAGE")]
    public object Run([QueueTrigger("appqueue", Connection = "appstorage90090030_STORAGE")] Order order)
    {
        TableOrder tableOrder = new TableOrder()
        {
            PartitionKey = order.CourseName,
            RowKey = $"Order {order.Id}",
            Price = order.Price
        };
        _logger.LogInformation("Data written to table");
        return tableOrder;
    }
}