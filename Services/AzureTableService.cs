using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Data.Tables;
using AzureTableMvcDemo.Models;
using Microsoft.Extensions.Configuration;

namespace AzureTableMvcDemo.Services
{
    public class AzureTableService
    {
        private readonly TableClient _tableClient;

        public AzureTableService(IConfiguration configuration)
        {
            var conn = configuration["AzureTable:ConnectionString"];
            var tableName = configuration["AzureTable:TableName"] ?? "Products";
            _tableClient = new TableClient(conn, tableName);
        }

        public async Task EnsureTableAsync()
        {
            await _tableClient.CreateIfNotExistsAsync();
        }

        public async Task InsertOrUpdateProductAsync(ProductEntity product)
        {
            await _tableClient.UpsertEntityAsync(product);
        }

        public async Task<List<ProductEntity>> GetProductsAsync(string partitionKey = "default")
        {
            var list = new List<ProductEntity>();
            string filter = $"PartitionKey eq '{partitionKey.Replace("'", "''")}'";
            await foreach (var entity in _tableClient.QueryAsync<ProductEntity>(filter))
            {
                list.Add(entity);
            }
            return list;
        }
    }
}
