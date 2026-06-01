using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace IVR_CALL.Services
{
    public class TwilioService
    {
        private readonly IConfiguration _configuration;

        public TwilioService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string MakeCall(string toPhone)
        {
            var sid = _configuration["Twilio:AccountSid"];
            var token = _configuration["Twilio:AuthToken"];
            var fromPhone = _configuration["Twilio:PhoneNumber"];

            TwilioClient.Init(sid, token);

            var call = CallResource.Create(
     to: new PhoneNumber(toPhone),
     from: new PhoneNumber(fromPhone),

    url: new Uri("https://ivrpravin.runasp.net/api/call/ivr"),

     statusCallback: new Uri("https://ivrpravin.runasp.net/api/call/status"),

     statusCallbackMethod: Twilio.Http.HttpMethod.Post,

     statusCallbackEvent: new List<string>
     {
        "completed",
        "busy",
        "failed",
        "no-answer",
        "canceled"
     },

     timeout: 30
 );

            return call.Sid;
        }
    }
}