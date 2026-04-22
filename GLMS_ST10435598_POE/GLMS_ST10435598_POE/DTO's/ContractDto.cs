namespace GLMS_ST10435598_POE.DTO_s
{
    public class ContractDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string ServiceLevel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
