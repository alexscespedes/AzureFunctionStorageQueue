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
    public void Run([QueueTrigger("appqueue", Connection = "appstorage90090030_STORAGE")] Order order)
    {
        _logger.LogInformation($"Order Id: {order.Id}");
        _logger.LogInformation($"Course Name: {order.CourseName}");
        _logger.LogInformation($"Price: {order.Price}");
    }
}