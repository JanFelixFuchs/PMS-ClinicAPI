using System.Net;
using Application.Common.OutputModels.IdentityOutputModels;
using Application.Common.Providers;
using ClinicAPI.Common.Authorization;
using ClinicAPI.Common.Base;
using ClinicAPI.Common.InputModels.IdentityInputModels;
using ClinicAPI.Common.Mappings.IdentityMappings;
using ClinicAPI.Common.Utils.Returns;
using Infrastructure.Common.Configuration;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Annotations;

namespace ClinicAPI.Controllers.IdentityControllers;

[ApiController]
[Route("api/clinics")]
public class ClinicController(
    ILogger<ClinicController> logger,
    IOptions<CookieSettings> cookieSettings,
    IOptions<JwtSettings> jwtSettings,
    IDateTimeProvider dateTimeProvider,
    ISender sender)
    : CustomControllerBase<ClinicController>(logger, cookieSettings, jwtSettings, dateTimeProvider, sender)
{
    [HttpPut]
    [Authorize(Policy = PolicyDefinitions.CanUpdateClinic)]
    [SwaggerOperation("Updates the current clinic")]
    [SwaggerResponse((int)HttpStatusCode.OK, "Updating succeeded", typeof(HttpResult<ClinicOutputModel>))]
    public async Task<ActionResult<HttpResult<ClinicOutputModel>>> UpdateClinic([FromBody] UpdateClinicInputModel updateClinicInputModel)
    {
        return await Execute(
            updateClinicInputModel.ToUpdateClinicCommand(), 
            HttpStatusCode.OK,
            payloadSelector: result => result);
    }
}