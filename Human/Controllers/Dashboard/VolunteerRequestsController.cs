using Human.Models.Data;
using Human.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Human.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VolunteerRequestsController : ControllerBase
    {
        private readonly HumanContext _context;

        public VolunteerRequestsController(HumanContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------------------
        // 1) GET ALL with search + pagination + filter by status
        // ---------------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll(
            int page = 1,
            int pageSize = 10,
            string? search = "",
            string? status = "")
        {
            var query = _context.VolunteerRequests
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.MobileNumber.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(x => x.Status == status);
            }

            int total = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new VolunteerRequestListDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Address = x.Address,
                    MobileNumber = x.MobileNumber,
                    AvailableHours = x.AvailableHours,
                    Skills = x.Skills,
                    CollegeOrJob = x.CollegeOrJob,
                    Status = x.Status,
                    RequestDate = x.RequestDate
                })
                .ToListAsync();

            return Ok(new PagedResultDto<VolunteerRequestListDto>
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = data
            });
        }

        // ---------------------------------------------------------------
        // 2) GET BY ID
        // ---------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _context.VolunteerRequests
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (request == null)
                return NotFound("الطلب غير موجود");

            var dto = new VolunteerRequestDetailsDto
            {
                Id = request.Id,
                Name = request.Name,
                Email = request.Email,
                Address = request.Address,
                MobileNumber = request.MobileNumber,
                AvailableHours = request.AvailableHours,
                Skills = request.Skills,
                CollegeOrJob = request.CollegeOrJob,
                Status = request.Status,
                RequestDate = request.RequestDate
            };

            return Ok(dto);
        }

        // ---------------------------------------------------------------
        // 3) UPDATE STATUS + Auto-add volunteer if مقبول
        // ---------------------------------------------------------------
        [HttpPut("update-status/{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto model)
        {
            var request = await _context.VolunteerRequests
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (request == null)
                return NotFound("الطلب غير موجود");

            request.Status = model.Status;

            // AUTO ADD to Volunteers when مقبول
            if (model.Status == "مقبول")
            {
                bool exists = await _context.Volunteers
                    .AnyAsync(v => v.MobileNumber == request.MobileNumber);

                if (!exists)
                {
                    var volunteer = new Volunteer
                    {
                        Name = request.Name,
                        Address = request.Address,
                        MobileNumber = request.MobileNumber,
                        VolunteerHours = request.AvailableHours,
                        VolunteerType = "مشروع",
                        Status = "نشط",
                        ProjectCampaignName = null
                    };

                    await _context.Volunteers.AddAsync(volunteer);
                }
            }

            await _context.SaveChangesAsync();
            return Ok("تم تحديث حالة الطلب بنجاح");
        }

        // ---------------------------------------------------------------
        // 4) SOFT DELETE
        // ---------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var request = await _context.VolunteerRequests
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (request == null)
                return NotFound("الطلب غير موجود");

            request.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok("تم حذف الطلب بنجاح");
        }

        // ---------------------------------------------------------------
        // 5) Dashboard Summary
        // ---------------------------------------------------------------
        [HttpGet("summary")]
        public async Task<IActionResult> Summary()
        {
            var summary = new VolunteerRequestSummaryDto
            {
                Total = await _context.VolunteerRequests.CountAsync(x => !x.IsDeleted),
                Accepted = await _context.VolunteerRequests.CountAsync(x => x.Status == "مقبول" && !x.IsDeleted),
                Rejected = await _context.VolunteerRequests.CountAsync(x => x.Status == "مرفوض" && !x.IsDeleted),
                Pending = await _context.VolunteerRequests.CountAsync(x => x.Status == "معلق" && !x.IsDeleted),
                Today = await _context.VolunteerRequests
                    .CountAsync(x => x.RequestDate.Date == DateTime.Today && !x.IsDeleted)
            };

            return Ok(summary);
        }

        // ===============================================================
        // DTOs (as requested, placed at the END of the controller file)
        // ===============================================================

        public class VolunteerRequestListDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
            public string MobileNumber { get; set; }
            public int AvailableHours { get; set; }
            public string Skills { get; set; }
            public string CollegeOrJob { get; set; }
            public string Status { get; set; }
            public DateTime RequestDate { get; set; }
        }

        public class VolunteerRequestDetailsDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
            public string MobileNumber { get; set; }
            public int AvailableHours { get; set; }
            public string Skills { get; set; }
            public string CollegeOrJob { get; set; }
            public string Status { get; set; }
            public DateTime RequestDate { get; set; }
        }

        public class UpdateStatusDto
        {
            public string Status { get; set; }
        }

        public class VolunteerRequestSummaryDto
        {
            public int Total { get; set; }
            public int Accepted { get; set; }
            public int Rejected { get; set; }
            public int Pending { get; set; }
            public int Today { get; set; }
        }

        public class PagedResultDto<T>
        {
            public int Total { get; set; }
            public int Page { get; set; }
            public int PageSize { get; set; }
            public List<T> Data { get; set; }
        }
    }
}
