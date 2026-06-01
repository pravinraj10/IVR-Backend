using OfficeOpenXml;
using IVR_CALL.Data;
using IVR_CALL.Models;

namespace IVR_CALL.Services
{
    public class ExcelService
    {
        private readonly CandidateDbContext _context;

        public ExcelService(CandidateDbContext context)
        {
            _context = context;
        }

        public async Task UploadCandidates(IFormFile file)
        {
            using var stream = new MemoryStream();

            await file.CopyToAsync(stream);

            ExcelPackage.License.SetNonCommercialPersonal("Pravin");

            using var package = new ExcelPackage(stream);

            var worksheet = package.Workbook.Worksheets[0];

            int rowCount = worksheet.Dimension.Rows;

            for (int row = 2; row <= rowCount; row++)
            {
                var candidate = new TblCandidate
                {
                    Name = worksheet.Cells[row, 1].Text,
                    Phone = "+91" + worksheet.Cells[row, 2].Text,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };

                _context.TblCandidates.Add(candidate);
            }

            await _context.SaveChangesAsync();
        }
    }
}