using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SalesDataWebAPI.Services
{
    public interface ISalesCSVDataService
    {
         Task<int> LoadCSVDatatoDB(string filepath);
    }
}
