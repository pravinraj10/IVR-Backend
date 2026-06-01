using IVR_CALL.Data;
using Microsoft.EntityFrameworkCore;

namespace IVR_CALL.Services
{
    public class CallService
    {
        private readonly CandidateDbContext _context;
        private readonly TwilioService _twilioService;

        public CallService(
            CandidateDbContext context,
            TwilioService twilioService)
        {
            _context = context;
            _twilioService = twilioService;
        }

        public async Task StartCalling()
        {
            var targetStatuses = new[]
            {
              "Pending"
              };

                var candidates = await _context.TblCandidates
                .Where(x =>
                    string.IsNullOrEmpty(x.Status) ||
                    targetStatuses.Contains(x.Status))
                .ToListAsync();

            Console.WriteLine($"Candidates Count: {candidates.Count}");
            foreach (var candidate in candidates)
            {
                try
                {
                    candidate.Status = "Calling";
                    await _context.SaveChangesAsync();

                    var callSid = _twilioService.MakeCall(candidate.Phone);

                    candidate.CallSid = callSid;

                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    candidate.Status = "Failed";

                    await _context.SaveChangesAsync();

                    Console.WriteLine(ex.Message);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}