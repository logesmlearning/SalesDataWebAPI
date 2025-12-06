using Microsoft.AspNetCore.Mvc;
using SalesDataWebAPI.Services;
using System.Runtime.CompilerServices;


namespace SalesDataWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesDataController : ControllerBase
    {

        private readonly ISalesCSVDataService _salesCSVDataService;
        public SalesDataController(ISalesCSVDataService salesCSVDataService)
        {
             _salesCSVDataService = salesCSVDataService;
        }      

        //// POST api/<SalesDataController>
        //[HttpPost]
        //public Task<IActionResult> LoadCSVData([FromForm] IFormFile form)
        //{
        //    if(form == null)
        //    {
        //        return BadRequest("CSV data file requried");
        //    }


        //}



        /* approaches for this implementation 
         * using formfile so if user upload csv file  we validate file and also ,  validate the extenstions also
         * send service layer to that file for swagger formfile not working so i use inside the projects.
         * 
         */




        [HttpPost]
        public async Task<IActionResult> LoadCSVData()
        {

            string filepath = "CSVData/CSVData.csv";
            try
            {
                await _salesCSVDataService.LoadCSVDatatoDB(filepath);
                return Ok("CSV file Data loaded to DB sucessfully");                    
            }
            catch
            {
                return BadRequest("Failed to Loading CSV file to DB");
            }
                       
        }

       
    }
}
