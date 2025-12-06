using Microsoft.AspNetCore.Mvc;
using SalesDataWebAPI.Models;

namespace SalesDataWebAPI.Services
{
    public class SalesCSVDataService: ISalesCSVDataService
    {
        private readonly ILogger<SalesCSVDataService> _logger;
        public SalesCSVDataService(ILogger<SalesCSVDataService> logger)
        
        {
            _logger = logger;
        }

        // service for loaddata to db
        public async Task<int> LoadCSVDatatoDB(string filepath)
        {

            if (!File.Exists(filepath)) {
                _logger.LogWarning($"File Not found");
            }

            var  Lines = File.ReadAllLinesAsync(filepath);


           string parts = string.Join("\r\n", Lines);

            

            List<Sale> sale = new List<Sale>();
          


            int nextline = 1;
            foreach (var Line in parts)
            {
                nextline = nextline + 1;

                //sale.Add.Add(Line);
            }

            return (0);
        }
    }
}
