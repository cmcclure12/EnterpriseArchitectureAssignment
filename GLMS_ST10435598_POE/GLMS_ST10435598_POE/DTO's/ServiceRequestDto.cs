namespace GLMS_ST10435598_POE.DTO_s
{
    public class ServiceRequestDto
    {
        public int ContractId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CostUsd { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
