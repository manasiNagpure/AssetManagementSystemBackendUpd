using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AssetManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class IssueTypeController : ControllerBase
    {
        private readonly IIssueTypeService _service;
        private readonly IMapper _mapper;

        public IssueTypeController(IIssueTypeService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<IssueType>>> GetIssueTypes(int pageNumber = 1, int pageSize = 10)
        {
            var issues = await _service.GetIssueTypes(pageNumber, pageSize);
            return Ok(issues);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<ActionResult<IssueType>> GetIssueTypeById(int id)
        {
            var issue = await _service.GetIssueTypeById(id);
            if (issue == null)
                return NotFound();
            return Ok(issue);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IssueType>> AddIssueType(IssueType issueType)
        {
            var created = await _service.AddIssueType(issueType);
            return CreatedAtAction(nameof(GetIssueTypeById), new { id = created.IssueTypeId }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IssueType>> UpdateIssueType(int id, IssueType issueType)
        {
            if (id != issueType.IssueTypeId)
                return BadRequest("ID mismatch");

            var updated = await _service.UpdateIssueType(id, issueType);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteIssueType(int id)
        {
            var deleted = await _service.DeleteIssueType(id);
            if (deleted == null)
                return NotFound();
            return NoContent();
        }
    }
}
