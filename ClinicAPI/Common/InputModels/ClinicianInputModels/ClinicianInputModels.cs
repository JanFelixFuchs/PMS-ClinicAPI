using System.ComponentModel.DataAnnotations;

namespace ClinicAPI.Common.InputModels.ClinicianInputModels;

public record CreateClinicianInputModel(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] ICollection<Guid> ClinicianCategoryIds);
    
public record UpdateClinicianInputModel(
    [Required] string LastName,
    [Required] ICollection<Guid> ClinicianCategoryIds);