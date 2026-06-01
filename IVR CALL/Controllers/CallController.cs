using IVR_CALL.Data;
using IVR_CALL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Twilio.TwiML;
using Twilio.TwiML.Voice;

namespace IVR_CALL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallController : ControllerBase
    {
        private readonly CallService _callService;
        private readonly CandidateDbContext _context;

        public CallController(
            CallService callService,
            CandidateDbContext context)
        {
            _callService = callService;
            _context = context;
        }

        // START CALLING
        [HttpPost("start")]
        public async Task<IActionResult> StartCall()
        {
            await _callService.StartCalling();

            return Ok("Calling Started");
        }

        // IVR VOICE MESSAGE
        [HttpPost("ivr")]
        public IActionResult IVR()
        {
            var response = new VoiceResponse();

            var gather = new Gather(
                input: new List<Gather.InputEnum>
                {
            Gather.InputEnum.Dtmf
                },
                numDigits: 1,
                timeout: 5,
                action: new Uri(
                    "https://ivrpravin.runasp.net/api/call/response"),
                method: Twilio.Http.HttpMethod.Post
            );

            gather.Say(
                "Hello. This is from Data Tech Genius regarding a job opportunity. Press 1 if interested. Press 2 if not interested.");

            response.Append(gather);

            response.Say("No response received. Goodbye.");

            response.Hangup();

            return Content(response.ToString(), "text/xml");
        }

        // SAVE RESPONSE
        [HttpPost("response")]
        public async Task<IActionResult> SaveResponse(
            [FromForm] string Digits,
            [FromForm] string CallSid)
        {
            var candidate = await _context.TblCandidates
                .FirstOrDefaultAsync(x => x.CallSid == CallSid);

            if (candidate != null)
            {
                if (Digits == "1")
                {
                    candidate.Interested = true;
                    candidate.Status = "Interested";
                    candidate.ResponseKey = 1;
                }
                else if (Digits == "2")
                {
                    candidate.Interested = false;
                    candidate.Status = "Not Interested";
                    candidate.ResponseKey = 2;
                }

                await _context.SaveChangesAsync();
            }

            return Ok("Response Saved Successfully");
        }
        [HttpPost("status")]
        public async Task<IActionResult> CallStatus(
    [FromForm] string CallSid,
    [FromForm] string CallStatus)
        {
            Console.WriteLine($"STATUS CALLBACK: {CallStatus}");
            Console.WriteLine($"CALL SID: {CallSid}");

            var candidate = await _context.TblCandidates
                .FirstOrDefaultAsync(x => x.CallSid == CallSid);

            if (candidate != null)
            {
                switch (CallStatus)
                {
                    case "busy":

                        if (candidate.ResponseKey == null)
                        {
                            candidate.Status = "Busy";
                        }

                        break;

                    case "no-answer":

                        if (candidate.ResponseKey == null)
                        {
                            candidate.Status = "No Answer";
                        }

                        break;

                    case "failed":

                        if (candidate.ResponseKey == null)
                        {
                            candidate.Status = "Failed";
                        }

                        break;

                    case "canceled":

                        if (candidate.ResponseKey == null)
                        {
                            candidate.Status = "Canceled";
                        }

                        break;

                    case "completed":

                        if (candidate.ResponseKey == 1)
                        {
                            candidate.Status = "Interested";
                        }
                        else if (candidate.ResponseKey == 2)
                        {
                            candidate.Status = "Not Interested";
                        }
                        else
                        {
                            candidate.Status = "No Response";
                        }

                        break;
                }

                await _context.SaveChangesAsync();

                Console.WriteLine("DATABASE UPDATED");
            }

            return Ok();
        }
    }
}