namespace IVR_CALL.Models
{
    public partial class TblCandidate
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Phone { get; set; }

        public string? Status { get; set; }

        public int? ResponseKey { get; set; }

        public bool? Interested { get; set; }

        public string? CallSid { get; set; }
        public string? HrComment { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}