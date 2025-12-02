using Human.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Human.Controllers.Dashboard
{
    [ApiController]
    [Route("api/admin/profile")]
    [Authorize(Roles = "Admin")]
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userMgr;

        public ProfileController(UserManager<ApplicationUser> userMgr)
        {
            _userMgr = userMgr;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        public class NotificationSettingsDto
        {
            public bool NotifyOnNewContact { get; set; }
            public bool NotifyOnNewDonation { get; set; }
            public bool NotifyOnNewVolunteer { get; set; }
        }

        // used for full update
        public class UpdateNotificationSettingsDto
        {
            public bool? NotifyOnNewContact { get; set; }
            public bool? NotifyOnNewDonation { get; set; }
            public bool? NotifyOnNewVolunteer { get; set; }
        }
        public class ProfileDto
        {
            public string Email { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
            public string AvatarUrl { get; set; }
        }

        public class UpdateProfileDto
        {
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
        }

        public class ChangePasswordDto
        {
            public string CurrentPassword { get; set; }
            public string NewPassword { get; set; }
        }
        public class AvatarUploadDto
        {
            [FromForm(Name = "file")]
            public IFormFile File { get; set; }
        }
            [HttpGet("notifications")]
        public async Task<IActionResult> GetNotificationSettings()
        {
            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.Users.AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new NotificationSettingsDto
                {
                    NotifyOnNewContact = u.NotifyOnNewContact,
                    NotifyOnNewDonation = u.NotifyOnNewDonation,
                    NotifyOnNewVolunteer = u.NotifyOnNewVolunteer
                }).FirstOrDefaultAsync();

            if (user == null) return NotFound();
            return Ok(user);
        }

        // PUT: api/admin/profile/notifications
        // ارسال كل الحقول (يمكن ارسال subset — سنقوم بتحديث فقط الحقول الموجودة)
        [HttpPut("notifications")]
        public async Task<IActionResult> UpdateNotificationSettings([FromBody] UpdateNotificationSettingsDto model)
        {
            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            // إذا القيمة != null نحدثها، وإلا نترك القيمة القديمة
            if (model.NotifyOnNewContact.HasValue) user.NotifyOnNewContact = model.NotifyOnNewContact.Value;
            if (model.NotifyOnNewDonation.HasValue) user.NotifyOnNewDonation = model.NotifyOnNewDonation.Value;
            if (model.NotifyOnNewVolunteer.HasValue) user.NotifyOnNewVolunteer = model.NotifyOnNewVolunteer.Value;

            var res = await _userMgr.UpdateAsync(user);
            if (!res.Succeeded) return BadRequest(res.Errors);

            return NoContent();
        }

        // PATCH: api/admin/profile/notifications/toggle/{key}
        // مفيد لعمل زر تبديل (toggle) لكل إشعار منفصل في الواجهة
        [HttpPatch("notifications/toggle/{key}")]
        public async Task<IActionResult> ToggleNotification(string key)
        {
            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            switch (key?.ToLower())
            {
                case "contact":
                    user.NotifyOnNewContact = !user.NotifyOnNewContact;
                    break;
                case "donation":
                    user.NotifyOnNewDonation = !user.NotifyOnNewDonation;
                    break;
                case "volunteer":
                    user.NotifyOnNewVolunteer = !user.NotifyOnNewVolunteer;
                    break;
                default:
                    return BadRequest("Unknown notification key");
            }

            var res = await _userMgr.UpdateAsync(user);
            if (!res.Succeeded) return BadRequest(res.Errors);

            return Ok(new NotificationSettingsDto
            {
                NotifyOnNewContact = user.NotifyOnNewContact,
                NotifyOnNewDonation = user.NotifyOnNewDonation,
                NotifyOnNewVolunteer = user.NotifyOnNewVolunteer
            });
        }
        // GET: api/admin/profile
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound();

            return Ok(new ProfileDto
            {
                Email = user.Email,
                FullName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                AvatarUrl = user.AvatarUrl
            });
        }

        // PUT: api/admin/profile
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            // تحديث الاسم/رقم التليفون
            if (!string.IsNullOrWhiteSpace(model.FullName))
                user.UserName = model.FullName;

            if (!string.IsNullOrWhiteSpace(model.PhoneNumber))
                user.PhoneNumber = model.PhoneNumber;

            var res = await _userMgr.UpdateAsync(user);
            if (!res.Succeeded)
                return BadRequest(res.Errors);

            return NoContent();
        }

        
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            if (string.IsNullOrWhiteSpace(model.CurrentPassword) || string.IsNullOrWhiteSpace(model.NewPassword))
                return BadRequest("Passwords required");

            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            var result = await _userMgr.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        // POST: api/admin/profile/avatar (رفع صورة)
        // يخزن الملف في wwwroot/uploads/avatars و يحدث avatarUrl
        [HttpPost("avatar")]
        [RequestSizeLimit(10_000_000)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAvatar([FromForm] AvatarUploadDto model)
        {
            var file = model?.File;
            if (file == null || file.Length == 0) return BadRequest("File required");

            var id = GetUserId();
            if (id == null) return Unauthorized();

            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            var uploadsRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");
            if (!Directory.Exists(uploadsRoot)) Directory.CreateDirectory(uploadsRoot);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsRoot, fileName);

            using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }

            // رابط نسبي
            var relativeUrl = $"/uploads/avatars/{fileName}";
            user.AvatarUrl = relativeUrl;
            await _userMgr.UpdateAsync(user);

            return Ok(new { AvatarUrl = relativeUrl });
        }
        public class FileUploadOperationFilter : IOperationFilter
        {
            public void Apply(OpenApiOperation operation, OperationFilterContext context)
            {
                // نبحث في باراميترز الميثود ونستخدم ApiDescription للحصول على مزيد من المعلومات
                var paramDescriptions = context.ApiDescription.ParameterDescriptions;

                // اجمع حقول الفورم (Form) بما في ذلك IFormFile
                var formParams = paramDescriptions
                    .Where(p => p.Source.Id.Equals("Form", System.StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // إذا مفيش حقول فورم نخرج
                if (!formParams.Any()) return;

                // جهّز schema للـ multipart/form-data
                var schema = new OpenApiSchema { Type = "object", Properties = new System.Collections.Generic.Dictionary<string, OpenApiSchema>() };

                foreach (var p in formParams)
                {
                    var name = p.Name;

                    // تحقّق إن نوع الباراميتر في MethodInfo يطابق file
                    var paramInfo = context.MethodInfo.GetParameters().FirstOrDefault(x => x.Name == name);
                    var isFile = paramInfo != null && (
                        paramInfo.ParameterType == typeof(IFormFile) ||
                        paramInfo.ParameterType == typeof(IFormFile[]) ||
                        paramInfo.ParameterType == typeof(IFormFileCollection) ||
                        paramInfo.ParameterType == typeof(System.Collections.Generic.IEnumerable<IFormFile>)
                    );

                    if (isFile)
                    {
                        schema.Properties[name] = new OpenApiSchema
                        {
                            Type = "string",
                            Format = "binary",
                            Description = $"File parameter {name}"
                        };
                    }
                    else
                    {
                        // نصي/عادي
                        schema.Properties[name] = new OpenApiSchema
                        {
                            Type = "string"
                        };
                    }
                }

                operation.RequestBody = new OpenApiRequestBody
                {
                    Required = true,
                    Content =
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = schema
                    }
                }
                };

                // أزل أي parameters متكررة من operation.Parameters (لأننا عالجناهم في RequestBody)
                if (operation.Parameters != null && operation.Parameters.Count > 0)
                {
                    var toRemove = operation.Parameters.Where(p => formParams.Any(fp => fp.Name == p.Name)).ToList();
                    foreach (var r in toRemove) operation.Parameters.Remove(r);
                }
            }
        }
    }
}
