using System.ComponentModel.DataAnnotations;
using Domain.Common.Enums;

namespace ClinicAPI.Common.InputModels.DeviceInputModels;

public record CreateDeviceInputModel(
    [Required] string Name,
    [Required] string Abbreviation,
    [Required] string SerialNumber,
    [Required] DeviceStatus? Status,
    [Required] string Producer,
    [Required] ICollection<Guid> DeviceCategoryIds,
    DateTime? DateOfPurchase,
    DateTime? DateOfLastMaintenance);

public record UpdateDeviceInputModel(
    [Required] string Name,
    [Required] string Abbreviation,
    [Required] ICollection<Guid> DeviceCategoryIds,
    DateTime? DateOfLastMaintenance);