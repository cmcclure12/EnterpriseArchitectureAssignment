using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GLMS_ST10435598_POE.Models;

[Table("ServiceRequest")]
public class ServiceRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18, 2)")]
    [Range(1,double.MaxValue)]
    public decimal Cost { get; set; }

    [Required]
    [Column(TypeName = "decimal(18, 2)")]
    [Range(1,double.MaxValue)]
    public decimal CostUsd { get; set; }

    [Required]
    [StringLength(50)]
    public string Status { get; set; } = string.Empty;

    public int ContractId { get; set; }

    [ForeignKey(nameof(ContractId))]
    public Contract Contract { get; set; } = null!;
}
