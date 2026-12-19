using Application.UseCases.RoleUseCases.Commands.CreateRoleCommand;
using Application.UseCases.RoleUseCases.Commands.UpdateRoleCommand;
using ClinicAPI.Common.InputModels.IdentityInputModels;

namespace ClinicAPI.Common.Mappings.IdentityMappings;

public static class RoleMappings
{
    public static CreateRoleCommand ToCreateRoleCommand(this CreateRoleInputModel createRoleInputModel)
    {
        return new CreateRoleCommand(
            createRoleInputModel.Name,
            createRoleInputModel.Claims,
            createRoleInputModel.UserIds);
    }

    public static UpdateRoleCommand ToUpdateRoleCommand(
        this UpdateRoleInputModel updateRoleInputModel,
        Guid id)
    {
        return new UpdateRoleCommand(
            id,
            updateRoleInputModel.Name,
            updateRoleInputModel.Claims);
    }
}