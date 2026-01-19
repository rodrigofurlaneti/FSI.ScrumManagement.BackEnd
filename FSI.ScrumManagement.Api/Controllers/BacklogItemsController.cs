using FSI.ScrumManagement.Application.DTOs;
using FSI.ScrumManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FSI.ScrumManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BacklogItemsController : ControllerBase
    {
        private readonly IBacklogItemAppService _appService;

        public BacklogItemsController(IBacklogItemAppService appService)
        {
            _appService = appService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateBacklogItemRequest request)
        {
            await _appService.CreateAsync(request);
            return StatusCode(201); 
        }

        [HttpPut("{id}/effort")]
        public async Task<IActionResult> UpdateEffort(int id, [FromBody] UpdateEffortRequest request)
        {
            await _appService.UpdateEffortAsync(id, request);
            return NoContent();
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            await _appService.CompleteAsync(id);
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BacklogItemResponse>>> Get()
        {
            var result = await _appService.GetAllAsync();
            return Ok(result);
        }
    }
}