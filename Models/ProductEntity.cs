using System;
using Azure;
using Azure.Data.Tables;

namespace AzureTableMvcDemo.Models
{
    public class ProductEntity : ITableEntity
    {
        // ITableEntity members
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }

        // Custom properties
        public string Name { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}
