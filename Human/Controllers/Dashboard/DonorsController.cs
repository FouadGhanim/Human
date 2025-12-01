using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Human.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Human.Models.Data;

namespace Human.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorsController : ControllerBase
    {
        private readonly HumanContext _context;

        public DonorsController(HumanContext context)
        {
            _context = context;
        }

        // GET: api/Donors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonorResponseDTO>>> GetDonors()
        {
            var donors = await _context.Donors.Where(d => d.IsDeleted == false).ToListAsync();

            var responseDTOs = new List<DonorResponseDTO>();
            foreach (var donor in donors)
            {
                var dto = new DonorResponseDTO
                {
                    Id = donor.Id,
                    Name = donor.Name,
                    Address = donor.Address,
                    PhoneNumber = donor.PhoneNumber,
                    DonationDate = donor.DonationDate,
                    DonationAmount = donor.DonationAmount,
                    DonationMethod = donor.DonationMethod,
                    DonationType = donor.DonationType,
                    Status = donor.Status,
                    ProjectCampaignName = donor.ProjectCampaignName
                };
                responseDTOs.Add(dto);
            }

            return Ok(responseDTOs);
        }

        // GET: api/Donors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DonorResponseDTO>> GetDonor(int id)
        {
            var donor = await _context.Donors.FindAsync(id);

            if (donor == null || donor.IsDeleted == true)
            {
                return NotFound(new { Message = "المتبرع غير موجود" });
            }

            var responseDTO = new DonorResponseDTO
            {
                Id = donor.Id,
                Name = donor.Name,
                Address = donor.Address,
                PhoneNumber = donor.PhoneNumber,
                DonationDate = donor.DonationDate,
                DonationAmount = donor.DonationAmount,
                DonationMethod = donor.DonationMethod,
                DonationType = donor.DonationType,
                Status = donor.Status,
                ProjectCampaignName = donor.ProjectCampaignName
            };

            return responseDTO;
        }

        // GET: api/Donors/search?name={name}
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<DonorResponseDTO>>> SearchDonors([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                var allDonors = await _context.Donors.Where(d => d.IsDeleted == false).ToListAsync();

                var responseDTOs = new List<DonorResponseDTO>();
                foreach (var donor in allDonors)
                {
                    var dto = new DonorResponseDTO
                    {
                        Id = donor.Id,
                        Name = donor.Name,
                        Address = donor.Address,
                        PhoneNumber = donor.PhoneNumber,
                        DonationDate = donor.DonationDate,
                        DonationAmount = donor.DonationAmount,
                        DonationMethod = donor.DonationMethod,
                        DonationType = donor.DonationType,
                        Status = donor.Status,
                        ProjectCampaignName = donor.ProjectCampaignName
                    };
                    responseDTOs.Add(dto);
                }

                return Ok(responseDTOs);
            }

            var donors = await _context.Donors
                .Where(d => d.Name.Contains(name) && d.IsDeleted == false)
                .ToListAsync();

            var searchResponseDTOs = new List<DonorResponseDTO>();
            foreach (var donor in donors)
            {
                var dto = new DonorResponseDTO
                {
                    Id = donor.Id,
                    Name = donor.Name,
                    Address = donor.Address,
                    PhoneNumber = donor.PhoneNumber,
                    DonationDate = donor.DonationDate,
                    DonationAmount = donor.DonationAmount,
                    DonationMethod = donor.DonationMethod,
                    DonationType = donor.DonationType,
                    Status = donor.Status,
                    ProjectCampaignName = donor.ProjectCampaignName
                };
                searchResponseDTOs.Add(dto);
            }

            return Ok(searchResponseDTOs);
        }

        
        // GET: api/Donors/paginated?page=1&pageSize=10
        [HttpGet("paginated")]
        public async Task<ActionResult<PaginatedResponse<DonorResponseDTO>>> GetDonorsPaginated(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var totalCount = await _context.Donors.Where(d => d.IsDeleted == false).CountAsync();
            var donors = await _context.Donors.Where(d => d.IsDeleted == false)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var donorDTOs = new List<DonorResponseDTO>();
            foreach (var donor in donors)
            {
                var dto = new DonorResponseDTO
                {
                    Id = donor.Id,
                    Name = donor.Name,
                    Address = donor.Address,
                    PhoneNumber = donor.PhoneNumber,
                    DonationDate = donor.DonationDate,
                    DonationAmount = donor.DonationAmount,
                    DonationMethod = donor.DonationMethod,
                    DonationType = donor.DonationType,
                    Status = donor.Status,
                    ProjectCampaignName = donor.ProjectCampaignName
                };
                donorDTOs.Add(dto);
            }

            var response = new PaginatedResponse<DonorResponseDTO>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = donorDTOs
            };

            return Ok(response);
        }
        // GET: api/Donors/available-projects
        [HttpGet("available-projects")]
        public async Task<ActionResult<IEnumerable<ProjectSelectionDTO>>> GetAvailableProjects()
        {
            // Get all main projects that are not deleted
            var mainProjects = await _context.MainProjects
                .Where(mp => !mp.IsDeleted)
                .Include(mp => mp.SubProjects.Where(sp => !sp.IsDeleted))
                .OrderBy(mp => mp.Name)
                .ToListAsync();

            var response = new List<ProjectSelectionDTO>();

            foreach (var mainProject in mainProjects)
            {
                if (mainProject.SubProjects != null && mainProject.SubProjects.Any())
                {
                    // If main project has sub-projects, create entries for each sub-project
                    foreach (var subProject in mainProject.SubProjects)
                    {
                        response.Add(new ProjectSelectionDTO
                        {
                            MainProjectId = mainProject.Id,
                            MainProjectName = mainProject.Name,
                            SubProjectId = subProject.Id,
                            SubProjectName = subProject.Name,
                            DisplayText = $"{mainProject.Name} - {subProject.Name}",
                            FullPath = $"{mainProject.Name}/{subProject.Name}"
                        });
                    }
                }
                else
                {
                    // If no sub-projects, just add the main project
                    response.Add(new ProjectSelectionDTO
                    {
                        MainProjectId = mainProject.Id,
                        MainProjectName = mainProject.Name,
                        SubProjectId = null,
                        SubProjectName = null,
                        DisplayText = mainProject.Name,
                        FullPath = mainProject.Name
                    });
                }
            }

            return Ok(response);
        }

        // POST: api/Donors
        [HttpPost]
        public async Task<ActionResult<DonorResponseDTO>> CreateDonor(DonorCreateDTO donorCreateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var donor = new Donor
            {
                Name = donorCreateDTO.Name,
                Address = donorCreateDTO.Address,
                PhoneNumber = donorCreateDTO.PhoneNumber,
                DonationDate = donorCreateDTO.DonationDate ?? DateTime.Now,
                DonationAmount = donorCreateDTO.DonationAmount,
                DonationMethod = donorCreateDTO.DonationMethod,
                DonationType = donorCreateDTO.DonationType,
                Status = donorCreateDTO.Status,
                ProjectCampaignName = donorCreateDTO.ProjectCampaignName
            };

            _context.Donors.Add(donor);
            await _context.SaveChangesAsync();

            var responseDTO = new DonorResponseDTO
            {
                Id = donor.Id,
                Name = donor.Name,
                Address = donor.Address,
                PhoneNumber = donor.PhoneNumber,
                DonationDate = donor.DonationDate,
                DonationAmount = donor.DonationAmount,
                DonationMethod = donor.DonationMethod,
                DonationType = donor.DonationType,
                Status = donor.Status,
                ProjectCampaignName = donor.ProjectCampaignName
            };

            return CreatedAtAction(nameof(GetDonor), new { id = donor.Id }, responseDTO);
        }

        // PUT: api/Donors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDonor(int id, DonorUpdateDTO donorUpdateDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var donor = await _context.Donors.FindAsync(id);
            if (donor == null)
            {
                return NotFound(new { Message = "المتبرع غير موجود" });
            }

            donor.Name = donorUpdateDTO.Name;
            donor.Address = donorUpdateDTO.Address;
            donor.PhoneNumber = donorUpdateDTO.PhoneNumber;
            donor.DonationDate = donorUpdateDTO.DonationDate;
            donor.DonationAmount = donorUpdateDTO.DonationAmount;
            donor.DonationMethod = donorUpdateDTO.DonationMethod;
            donor.DonationType = donorUpdateDTO.DonationType;
            donor.Status = donorUpdateDTO.Status;
            donor.ProjectCampaignName = donorUpdateDTO.ProjectCampaignName;

            _context.Entry(donor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonorExists(id))
                {
                    return NotFound(new { Message = "المتبرع غير موجود" });
                }
                else
                {
                    throw;
                }
            }

            return Ok("تم العديل بنجاح!");
        }

       

        // DELETE: api/Donors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor == null)
            {
                return NotFound(new { Message = "المتبرع غير موجود" });
            }

            donor.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok("تم الحذف بنجاح!");
        }

        // GET: api/Donors/summary
        [HttpGet("summary")]
        public async Task<ActionResult<DonorSummaryDTO>> GetDonorSummary()
        {
            var totalDonors = await _context.Donors.Where(d=>d.IsDeleted == false).CountAsync();
            var totalDonationAmount = await _context.Donors.Where(d=>d.IsDeleted == false).SumAsync(d => d.DonationAmount);
            var averageDonation = totalDonors > 0 ? totalDonationAmount / totalDonors : 0;
            var lastDonationDate = await _context.Donors.Where(d => d.IsDeleted == false).MaxAsync(d => (DateTime?)d.DonationDate);

            var summary = new DonorSummaryDTO
            {
                TotalDonors = totalDonors,
                TotalDonationAmount = totalDonationAmount,
                AverageDonation = averageDonation,
                LastDonationDate = lastDonationDate
            };

            return Ok(summary);
        }

        

       

        private bool DonorExists(int id)
        {
            return _context.Donors.Any(e => e.Id == id);
        }
    }

    // DTOs Definition
    public class DonorCreateDTO
    {
        [Required(ErrorMessage = "اسم المتبرع مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون اسم المتبرع بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يجب أن يتجاوز 200 حرف")]
        public string Address { get; set; }

        [Required(ErrorMessage = "رقم التلفون مطلوب")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "رقم التلفون يجب أن يبدأ بـ 01 ويحتوي على 11 رقماً")]
        public string PhoneNumber { get; set; }

        public DateTime? DonationDate { get; set; }

        [Required(ErrorMessage = "مبلغ التبرع مطلوب")]
        [Range(1, double.MaxValue, ErrorMessage = "مبلغ التبرع يجب أن يكون أكبر من صفر")]
        public decimal DonationAmount { get; set; }

        [Required(ErrorMessage = "طريقة التبرع مطلوبة")]
        [StringLength(50, ErrorMessage = "طريقة التبرع لا يجب أن تتجاوز 50 حرف")]
        public string DonationMethod { get; set; }

        [Required(ErrorMessage = "نوع التبرع مطلوب")]
        [StringLength(20, ErrorMessage = "نوع التبرع لا يجب أن يتجاوز 20 حرف")]
        public string DonationType { get; set; }

        [Required(ErrorMessage = "حالة التبرع مطلوبة")]
        [StringLength(20, ErrorMessage = "حالة التبرع لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; }

        [StringLength(100, ErrorMessage = "اسم المشروع/الحملة لا يجب أن يتجاوز 100 حرف")]
        public string ProjectCampaignName { get; set; }
    }

    public class DonorUpdateDTO
    {
        [Required(ErrorMessage = "اسم المتبرع مطلوب")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "يجب أن يكون اسم المتبرع بين 3 و 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يجب أن يتجاوز 200 حرف")]
        public string Address { get; set; }

        [Required(ErrorMessage = "رقم التلفون مطلوب")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "رقم التلفون يجب أن يبدأ بـ 01 ويحتوي على 11 رقماً")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "تاريخ التبرع مطلوب")]
        public DateTime DonationDate { get; set; }

        [Required(ErrorMessage = "مبلغ التبرع مطلوب")]
        [Range(1, double.MaxValue, ErrorMessage = "مبلغ التبرع يجب أن يكون أكبر من صفر")]
        public decimal DonationAmount { get; set; }

        [Required(ErrorMessage = "طريقة التبرع مطلوبة")]
        [StringLength(50, ErrorMessage = "طريقة التبرع لا يجب أن تتجاوز 50 حرف")]
        public string DonationMethod { get; set; }

        [Required(ErrorMessage = "نوع التبرع مطلوب")]
        [StringLength(20, ErrorMessage = "نوع التبرع لا يجب أن يتجاوز 20 حرف")]
        public string DonationType { get; set; }

        [Required(ErrorMessage = "حالة التبرع مطلوبة")]
        [StringLength(20, ErrorMessage = "حالة التبرع لا يجب أن تتجاوز 20 حرف")]
        public string Status { get; set; }

        [StringLength(100, ErrorMessage = "اسم المشروع/الحملة لا يجب أن يتجاوز 100 حرف")]
        public string ProjectCampaignName { get; set; }
    }
    public class ProjectSelectionDTO
    {
        public int MainProjectId { get; set; }
        public string MainProjectName { get; set; }
        public int? SubProjectId { get; set; }
        public string SubProjectName { get; set; }
        public string DisplayText { get; set; } // For dropdown display: "مدرار" or "مدرار - وصلات مياه"
        public string FullPath { get; set; } // For internal use: "مدرار" or "مدرار/وصلات مياه"
    }
    public class DonorResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DonationDate { get; set; }
        public decimal DonationAmount { get; set; }
        public string DonationMethod { get; set; }
        public string DonationType { get; set; }
        public string Status { get; set; }
        public string ProjectCampaignName { get; set; }
    }

    public class DonorSummaryDTO
    {
        public int TotalDonors { get; set; }
        public decimal TotalDonationAmount { get; set; }
        public decimal AverageDonation { get; set; }
        public DateTime? LastDonationDate { get; set; }
    }

    public class DonationByTypeDTO
    {
        public string DonationType { get; set; }
        public decimal TotalAmount { get; set; }
        public int Count { get; set; }
    }

    public class DonationByMethodDTO
    {
        public string DonationMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public int Count { get; set; }
    }

    public class PaginatedResponse<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public List<T> Items { get; set; }
    }
}