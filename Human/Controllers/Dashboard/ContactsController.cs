using Human.Models.Data;
using Human.Models.Dtos;
using Human.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;

namespace Human.Controllers.Dashboard
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly HumanContext _db;
        public ContactsController(HumanContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ContactQueryParameters query)
        {
            var q = _db.Contacts.AsNoTracking().Where(x => !x.IsDeleted);

            // Search اختياري
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim().ToLower();
                q = q.Where(x =>
                    (x.Name ?? "").ToLower().Contains(s) ||
                    (x.Email ?? "").ToLower().Contains(s) ||
                    (x.Subject ?? "").ToLower().Contains(s) ||
                    (x.Message ?? "").ToLower().Contains(s)
                );
            }

            // ContactType اختياري
            if (!string.IsNullOrWhiteSpace(query.ContactType))
                q = q.Where(x => x.ContactType == query.ContactType);

            // Status اختياري
            if (!string.IsNullOrWhiteSpace(query.Status))
                q = q.Where(x => x.Status == query.Status);

            // From/To اختياريين
            if (query.From.HasValue)
                q = q.Where(x => x.ContactDate >= query.From.Value);
            if (query.To.HasValue)
                q = q.Where(x => x.ContactDate <= query.To.Value);

            // Sort اختياري
            bool desc = query.SortDesc;
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                q = query.SortBy.ToLower() switch
                {
                    "name" => desc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
                    "email" => desc ? q.OrderByDescending(x => x.Email) : q.OrderBy(x => x.Email),
                    "contacttype" => desc ? q.OrderByDescending(x => x.ContactType) : q.OrderBy(x => x.ContactType),
                    "status" => desc ? q.OrderByDescending(x => x.Status) : q.OrderBy(x => x.Status),
                    _ => desc ? q.OrderByDescending(x => x.ContactDate) : q.OrderBy(x => x.ContactDate)
                };
            }
            else
            {
                // لو ما بعتش SortBy، نرتب افتراضي حسب التاريخ تنازلي
                q = q.OrderByDescending(x => x.ContactDate);
            }

            // Pagination
            var page = query.Page ?? 1;
            var pageSize = query.PageSize ?? 10;
            var skip = (page - 1) * pageSize;

            // حساب العدد الإجمالي بعد الفلاتر
            var total = await q.LongCountAsync();

            // جلب العناصر مع pagination
            var items = await q.Skip(skip).Take(pageSize)
                .Select(x => new ContactListItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    ContactType = x.ContactType,
                    PhoneNumber = x.PhoneNumber,
                    Subject = x.Subject,
                    Status = x.Status,
                    ContactDate = x.ContactDate
                }).ToArrayAsync();

            // بناء النتيجة
            var result = new PagedResult<ContactListItemDto>
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize),
                Items = items
            };

            return Ok(result);
        }



        // GET: api/admin/contacts/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _db.Contacts.AsNoTracking()
                .Where(x => x.Id == id && !x.IsDeleted)
                .Select(x => new ContactDetailsDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    ContactType = x.ContactType,
                    PhoneNumber = x.PhoneNumber,
                    Subject = x.Subject,
                    Message = x.Message,
                    Status = x.Status,
                    ContactDate = x.ContactDate,
                    IsDeleted = x.IsDeleted
                }).FirstOrDefaultAsync();

            if (entity == null) return NotFound();
            return Ok(entity);
        }

        // POST: api/admin/contacts
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateContactDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = new Contact
            {
                Name = model.Name,
                Email = model.Email,
                ContactType = model.ContactType,
                PhoneNumber = model.PhoneNumber,
                Subject = model.Subject,
                Message = model.Message,
                Status = "New",
                ContactDate = DateTime.UtcNow,
                IsDeleted = false
            };

            _db.Contacts.Add(entity);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
        }

        // PUT: api/admin/contacts/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateContactDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var entity = await _db.Contacts.FindAsync(id);
            if (entity == null || entity.IsDeleted) return NotFound();

            // تحديث الحقول فقط إذا أُرسل فيها قيمة جديدة (يمكن ضبط السلوك حسب رغبتك)
            entity.Name = string.IsNullOrWhiteSpace(model.Name) ? entity.Name : model.Name;
            entity.Email = string.IsNullOrWhiteSpace(model.Email) ? entity.Email : model.Email;
            entity.ContactType = string.IsNullOrWhiteSpace(model.ContactType) ? entity.ContactType : model.ContactType;
            entity.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? entity.PhoneNumber : model.PhoneNumber;
            entity.Subject = string.IsNullOrWhiteSpace(model.Subject) ? entity.Subject : model.Subject;
            entity.Message = string.IsNullOrWhiteSpace(model.Message) ? entity.Message : model.Message;
            entity.Status = string.IsNullOrWhiteSpace(model.Status) ? entity.Status : model.Status;

            _db.Contacts.Update(entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/admin/contacts/{id}  (soft delete)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Contacts.FindAsync(id);
            if (entity == null || entity.IsDeleted) return NotFound();

            entity.IsDeleted = true;
            _db.Contacts.Update(entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return BadRequest("Status required");

            var entity = await _db.Contacts.FindAsync(id);
            if (entity == null || entity.IsDeleted) return NotFound();

            entity.Status = status;
            _db.Contacts.Update(entity);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpGet("stats/summary")]
        public async Task<IActionResult> Summary()
        {
            var total = await _db.Contacts.Where(c => !c.IsDeleted).CountAsync();

            var byType = await _db.Contacts.Where(c => !c.IsDeleted)
                .GroupBy(c => c.ContactType)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .ToListAsync();

            var byStatus = await _db.Contacts.Where(c => !c.IsDeleted)
                .GroupBy(c => c.Status)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .ToListAsync();

            return Ok(new
            {
                Total = total,
                ByType = byType.ToDictionary(x => x.Key ?? "Unknown", x => x.Count),
                ByStatus = byStatus.ToDictionary(x => x.Key ?? "Unknown", x => x.Count)
            });
        }

        // GET: api/admin/contacts/export
        //[HttpGet("export")]
        //public async Task<IActionResult> ExportAll([FromQuery] ContactQueryParameters query)
        //{
        //    // لإخراج كل النتائج: نضبط pageSize كبير ونحصل على البيانات
        //    var q = _db.Contacts.AsNoTracking().Where(x => !x.IsDeleted);

        //    if (!string.IsNullOrWhiteSpace(query.Search))
        //    {
        //        var s = query.Search.Trim().ToLower();
        //        q = q.Where(x =>
        //            x.Name.ToLower().Contains(s) ||
        //            x.Email.ToLower().Contains(s) ||
        //            x.Subject.ToLower().Contains(s) ||
        //            x.Message.ToLower().Contains(s)
        //        );
        //    }

        //    if (!string.IsNullOrWhiteSpace(query.ContactType))
        //        q = q.Where(x => x.ContactType == query.ContactType);

        //    if (!string.IsNullOrWhiteSpace(query.Status))
        //        q = q.Where(x => x.Status == query.Status);

        //    if (query.From.HasValue)
        //        q = q.Where(x => x.ContactDate >= query.From.Value);

        //    if (query.To.HasValue)
        //        q = q.Where(x => x.ContactDate <= query.To.Value);

        //    var items = await q.OrderByDescending(x => x.ContactDate)
        //        .Select(x => new ContactListItemDto
        //        {
        //            Id = x.Id,
        //            Name = x.Name,
        //            Email = x.Email,
        //            ContactType = x.ContactType,
        //            PhoneNumber = x.PhoneNumber,
        //            Subject = x.Subject,
        //            Status = x.Status,
        //            ContactDate = x.ContactDate
        //        }).ToListAsync();

        //    var sb = new StringBuilder();
        //    sb.AppendLine("Id,Name,Email,ContactType,PhoneNumber,Subject,Status,ContactDate");
        //    foreach (var it in items)
        //    {
        //        sb.AppendLine($"{it.Id},\"{EscapeCsv(it.Name)}\",\"{EscapeCsv(it.Email)}\",\"{EscapeCsv(it.ContactType)}\",\"{EscapeCsv(it.PhoneNumber)}\",\"{EscapeCsv(it.Subject)}\",\"{EscapeCsv(it.Status)}\",\"{it.ContactDate:O}\"");
        //    }

        //    var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        //    return File(bytes, "text/csv", $"contacts_export_{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
        //}
    }
}
