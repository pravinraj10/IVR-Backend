using Microsoft.AspNetCore.Mvc;
using IVR_CALL.Services;
using IVR_CALL.Data;
using Microsoft.EntityFrameworkCore;

namespace IVR_CALL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly ExcelService _excelService;
        private readonly CandidateDbContext _context;

        public CandidateController(
            ExcelService excelService,
            CandidateDbContext context)
        {
            _excelService = excelService;
            _context = context;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadExcel(IFormFile file)
        {
            await _excelService.UploadCandidates(file);

            return Ok("Candidates Uploaded Successfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetCandidates(
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 20, 
            [FromQuery] string? search = null)
        {
            var allQuery = _context.TblCandidates.AsQueryable();

            // Compute global stats matching the UI categorization
            var totalCount = await allQuery.CountAsync();
            
            var pendingCount = await allQuery.CountAsync(c => 
                c.Status == null || 
                c.Status.ToLower() == "pending" || 
                c.Status.ToLower() == "calling");
                
            var interestedCount = await allQuery.CountAsync(c => 
                c.Status != null && 
                c.Status.ToLower() == "interested");
                
            var notInterestedCount = await allQuery.CountAsync(c => 
                c.Status != null && (
                    c.Status.ToLower().Contains("not") || 
                    c.Status.ToLower() == "failed" || 
                    c.Status.ToLower().Contains("answer") || 
                    c.Status.ToLower() == "busy" || 
                    c.Status.ToLower() == "canceled" || 
                    c.Status.ToLower() == "completed"
                ));

            // Apply search filter if specified
            var query = allQuery;
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(c => 
                    (c.Name != null && c.Name.ToLower().Contains(lowerSearch)) || 
                    (c.Phone != null && c.Phone.ToLower().Contains(lowerSearch)) || 
                    (c.Status != null && c.Status.ToLower().Contains(lowerSearch))
                );
            }

            var totalFiltered = await query.CountAsync();

            // Fetch paginated results ordered by ascending ID
            var candidates = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var hasMore = (page * pageSize) < totalFiltered;

            return Ok(new
            {
                candidates,
                totalCount,
                pendingCount,
                interestedCount,
                notInterestedCount,
                totalFiltered,
                hasMore
            });
        }

        [HttpPut("comment/{id}")]
        public async Task<IActionResult> SaveComment(int id, [FromBody] string comment)
        {
            var candidate = await _context.TblCandidates.FindAsync(id);

            if (candidate == null)
            {
                return NotFound("Candidate not found");
            }

            candidate.HrComment = comment;

            await _context.SaveChangesAsync();

            return Ok("Comment Saved Successfully");
        }
    }
}