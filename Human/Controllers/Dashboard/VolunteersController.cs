using Human.Models.Data;
using Human.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Human.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VolunteersController : ControllerBase
    {
        private readonly HumanContext _context;

        public VolunteersController(HumanContext context)
        {
            _context = context;
        }
        // GET: api/Volunteers/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetVolunteersSummary()
        {
            try
            {
                var totalVolunteers = await _context.Volunteers
                    .CountAsync(v => !v.IsDeleted);

                var activeCases = await _context.Volunteers
                    .CountAsync(c => !c.IsDeleted && c.Status == "نشط");

                var inactiveCases = await _context.Volunteers
                    .CountAsync(c => !c.IsDeleted && c.Status == "منقطع");


                // ⭐ Count projects based on distinct ProjectCampaignName
                var distinctProjectsCount = await _context.Volunteers
                    .Where(p => !p.IsDeleted && p.ProjectCampaignName != null)
                    .Select(p => p.ProjectCampaignName)
                    .Distinct()
                    .CountAsync();

                var summary = new VolunteersSummaryDto
                {
                    TotalVolunteers = totalVolunteers,
                    ActiveCases = activeCases,
                    InactiveCases = inactiveCases,
                    TotalProjects = distinctProjectsCount
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "An unexpected error occurred.",
                    Error = ex.Message
                });
            }
        }


        // =============================================================
        // 🟢 GET ALL (Search + Filter + Pagination)
        // =============================================================
        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? search,
            string? name,
            string? address,
            string? mobile,
            string? volunteerType,
            string? status,
            string? project,
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                var query = _context.Volunteers.Where(v => !v.IsDeleted).AsQueryable();

                // 🔍 General Search
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(v =>
                        v.Name.Contains(search) ||
                        v.Address.Contains(search) ||
                        v.MobileNumber.Contains(search) ||
                        v.ProjectCampaignName.Contains(search));
                }

                // 🎯 Filters
                if (!string.IsNullOrWhiteSpace(name))
                    query = query.Where(v => v.Name.Contains(name));

                if (!string.IsNullOrWhiteSpace(address))
                    query = query.Where(v => v.Address.Contains(address));

                if (!string.IsNullOrWhiteSpace(mobile))
                    query = query.Where(v => v.MobileNumber.Contains(mobile));

                if (!string.IsNullOrWhiteSpace(volunteerType))
                    query = query.Where(v => v.VolunteerType == volunteerType);

                if (!string.IsNullOrWhiteSpace(status))
                    query = query.Where(v => v.Status == status);

                if (!string.IsNullOrWhiteSpace(project))
                    query = query.Where(v => v.ProjectCampaignName.Contains(project));

                // Pagination
                var total = await query.CountAsync();
                var list = await query
                    .OrderByDescending(v => v.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                // Manual mapping
                var result = list.Select(v => new VolunteerResponseDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address,
                    MobileNumber = v.MobileNumber,
                    VolunteerHours = v.VolunteerHours,
                    VolunteerType = v.VolunteerType,
                    Status = v.Status,
                    ProjectCampaignName = v.ProjectCampaignName
                });

                return Ok(new
                {
                    total,
                    page,
                    pageSize,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server Error", error = ex.Message });
            }
        }

        // =============================================================
        // 🟢 GET BY ID
        // =============================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var v = await _context.Volunteers
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

                if (v == null)
                    return NotFound(new { message = "Volunteer not found" });

                return Ok(new VolunteerResponseDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address,
                    MobileNumber = v.MobileNumber,
                    VolunteerHours = v.VolunteerHours,
                    VolunteerType = v.VolunteerType,
                    Status = v.Status,
                    ProjectCampaignName = v.ProjectCampaignName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server Error", error = ex.Message });
            }
        }

        // =============================================================
        // 🟢 CREATE
        // =============================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VolunteerCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var volunteer = new Volunteer
                {
                    Name = dto.Name,
                    Address = dto.Address,
                    MobileNumber = dto.MobileNumber,
                    VolunteerHours = dto.VolunteerHours,
                    VolunteerType = dto.VolunteerType,
                    Status = dto.Status,
                    ProjectCampaignName = dto.ProjectCampaignName
                };

                await _context.Volunteers.AddAsync(volunteer);
                await _context.SaveChangesAsync();

                return Ok(new VolunteerResponseDto
                {
                    Id = volunteer.Id,
                    Name = volunteer.Name,
                    Address = volunteer.Address,
                    MobileNumber = volunteer.MobileNumber,
                    VolunteerHours = volunteer.VolunteerHours,
                    VolunteerType = volunteer.VolunteerType,
                    Status = volunteer.Status,
                    ProjectCampaignName = volunteer.ProjectCampaignName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server Error", error = ex.Message });
            }
        }

        // =============================================================
        // 🟢 UPDATE
        // =============================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] VolunteerUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var v = await _context.Volunteers
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

                if (v == null)
                    return NotFound(new { message = "Volunteer not found" });

                // Manual Update
                v.Name = dto.Name;
                v.Address = dto.Address;
                v.MobileNumber = dto.MobileNumber;
                v.VolunteerHours = dto.VolunteerHours;
                v.VolunteerType = dto.VolunteerType;
                v.Status = dto.Status;
                v.ProjectCampaignName = dto.ProjectCampaignName;

                await _context.SaveChangesAsync();

                return Ok(new VolunteerResponseDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address,
                    MobileNumber = v.MobileNumber,
                    VolunteerHours = v.VolunteerHours,
                    VolunteerType = v.VolunteerType,
                    Status = v.Status,
                    ProjectCampaignName = v.ProjectCampaignName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server Error", error = ex.Message });
            }
        }

        // =============================================================
        // 🔴 SOFT DELETE
        // =============================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var v = await _context.Volunteers.FirstOrDefaultAsync(x => x.Id == id);

                if (v == null)
                    return NotFound(new { message = "Volunteer not found" });

                v.IsDeleted = true;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Volunteer deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server Error", error = ex.Message });
            }
        }

        // ======================================================================
        // 📌 DTOs AT THE END OF THE CONTROLLER (AS YOU REQUESTED)
        // ======================================================================
        public class VolunteersSummaryDto
        {
            public int TotalVolunteers { get; set; }
            public int ActiveCases { get; set; }
            public int InactiveCases { get; set; }
            public int TotalProjects { get; set; }  // ⭐ NEW
        }

        public class VolunteerCreateDto
        {
            public string Name { get; set; }
            public string Address { get; set; }
            public string MobileNumber { get; set; }
            public int VolunteerHours { get; set; }
            public string VolunteerType { get; set; }
            public string Status { get; set; }
            public string ProjectCampaignName { get; set; }
        }

        public class VolunteerUpdateDto
        {
            public string Name { get; set; }
            public string Address { get; set; }
            public string MobileNumber { get; set; }
            public int VolunteerHours { get; set; }
            public string VolunteerType { get; set; }
            public string Status { get; set; }
            public string ProjectCampaignName { get; set; }
        }

        public class VolunteerResponseDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string MobileNumber { get; set; }
            public int VolunteerHours { get; set; }
            public string VolunteerType { get; set; }
            public string Status { get; set; }
            public string ProjectCampaignName { get; set; }
        }
    }
}
