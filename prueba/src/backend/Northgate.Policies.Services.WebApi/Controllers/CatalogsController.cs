using Microsoft.AspNetCore.Mvc;
using Northgate.Policies.Application.DTO;
using Northgate.Policies.Application.Interface;

namespace Northgate.Policies.Services.WebApi.Controllers
{
    /// <summary>Reference data used by the quote form.</summary>
    [ApiController]
    [Route("api/catalogs")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError, "application/problem+json")]
    public class CatalogsController : ControllerBase
    {
        private readonly ICatalogsApplication _catalogs;

        public CatalogsController(ICatalogsApplication catalogs)
        {
            _catalogs = catalogs;
        }

        /// <summary>Business types with their rates, supported jurisdictions (with today's date in each) and limits.</summary>
        /// <response code="200">The catalogs.</response>
        [HttpGet]
        [ProducesResponseType(typeof(CatalogsDto), StatusCodes.Status200OK)]
        public ActionResult<CatalogsDto> Get() => _catalogs.Get();
    }
}
