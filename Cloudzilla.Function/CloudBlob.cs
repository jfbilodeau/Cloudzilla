// Default URL for triggering event grid function in the local environment.
// http://localhost:7071/runtime/webhooks/EventGrid?functionName={functionname}

using System;
using Azure.Messaging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Cloudzilla.Function
{
    public class CloudBlob
    {
        private readonly ILogger<CloudBlob> _logger;

        public CloudBlob(ILogger<CloudBlob> logger)
        {
            _logger = logger;
        }

        [Function(nameof(CloudBlob))]
        public void Run(
            [EventGridTrigger]
            CloudEvent cloudEvent
        )
        {
            _logger.LogInformation("Event type: {type}, Event subject: {subject}", cloudEvent.Type, cloudEvent.Subject);
        }
    }
}
