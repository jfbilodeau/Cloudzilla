using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cloudzilla.Function
{
    public class Echo
    {
        private readonly ILogger<Echo> _logger;

        public Echo(ILogger<Echo> logger)
        {
            _logger = logger;
        }

        [Function("Echo")]
        public IActionResult Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post")]
            HttpRequest req
        )
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            var name = req.Query["name"].ToString();

            if (string.IsNullOrEmpty(name))
            {
                name = "Anomymous";
            }   

            return new OkObjectResult($"Welcome {name} to Azure Functions!");
        }
    }
}
