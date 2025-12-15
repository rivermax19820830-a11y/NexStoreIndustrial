using Microsoft.AspNetCore.Mvc;
using NexStoreIndustrial.Core.Services;
using NexStoreIndustrial.Core.Models;

namespace NexStoreIndustrial.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationsController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetApplications([FromQuery] AppCategory? category = null, [FromQuery] string? searchQuery = null)
        {
            var applications = await _applicationService.GetAllApplicationsAsync(category, searchQuery);
            return Ok(applications);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetApplication(int id)
        {
            var application = await _applicationService.GetApplicationByIdAsync(id);
            if (application == null)
            {
                return NotFound();
            }
            return Ok(application);
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplication([FromBody] Application application)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdApplication = await _applicationService.CreateApplicationAsync(application);
            return CreatedAtAction(nameof(GetApplication), new { id = createdApplication.Id }, createdApplication);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateApplication(int id, [FromBody] Application application)
        {
            if (id != application.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedApplication = await _applicationService.UpdateApplicationAsync(application);
            return Ok(updatedApplication);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            var result = await _applicationService.DeleteApplicationAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _applicationService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("tags")]
        public async Task<IActionResult> GetTags()
        {
            var tags = await _applicationService.GetAllTagsAsync();
            return Ok(tags);
        }
    }
}