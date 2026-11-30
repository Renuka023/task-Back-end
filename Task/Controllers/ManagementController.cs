using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Task.Applications.Dtos;
using Task.Domain.Entities;
using Task.Infrastructure;

namespace Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManagementController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;

        public ManagementController(AppDbContext DbContext, IMapper mapper,IConfiguration configuration)
        {
            dbContext = DbContext;
            this.mapper = mapper;
            this.configuration = configuration;
        }

        // Get Assets table
        [HttpGet("Assets")]
        public IActionResult Get()
        {
            var a = new List<AssetDataDto>();
            try
            {
                var assetdata = dbContext.Assets.ToList();
                if (assetdata == null || assetdata.Count == 0)
                {
                    return NotFound("no assetdata found");
                }
                a = mapper.Map<List<AssetDataDto>>(assetdata);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
            return Ok(a);

        }
        [HttpGet("Assets/{id}")]
        public IActionResult GetById(int id)
        {
            var a = new AssetDataDto();
            try
            {
                var assetdata = dbContext.Assets.FirstOrDefault(a => a.Id == id);

                if (assetdata == null)
                {
                    return NotFound("Assetdata NotFound");
                }
                a = mapper.Map<AssetDataDto>(assetdata);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
            return Ok(a);

        }

        [HttpPost("Assets")]
        public IActionResult CreateAssetData([FromBody] AssetDataDto dto)
        {
            try
            {
                var assetdata = mapper.Map<AssetData>(dto);

                dbContext.Assets.Add(assetdata);
                dbContext.SaveChanges();

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = assetdata.Id },
                    assetdata
                );
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating assetdata: {ex.Message}");
            }
        }

        [HttpPut("Assets/{id}")]
        public IActionResult UpdateAssetData(AssetDataDto dto)
        {
            var assetdata = dbContext.Assets
                .FirstOrDefault(a => a.Id == dto.Id);

            if (assetdata == null)
            {
                return NotFound();
            }

            mapper.Map(dto, assetdata);

            dbContext.SaveChanges();

            return Ok(assetdata);
        }

        [HttpDelete("Assets/{id}")]
        public IActionResult DeleteById(int id)
        {
            var assetdata = dbContext.Assets.FirstOrDefault(e => e.Id == id);
            if (assetdata == null)
            {
                return NotFound();
            }
            dbContext.Assets.Remove(assetdata);
            dbContext.SaveChanges();
            return Ok(assetdata);
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public IActionResult Postlogin([FromBody] LoginDto dto)
        {
            try
            {
                // 1. Check user credentials
                var assetdata = dbContext.Assets.FirstOrDefault(u =>
                    u.FirstName == dto.FirstName &&
                    u.EmployeeId == dto.EmployeeId);

                if (assetdata == null)
                {
                    return Unauthorized("Invalid name or employee ID");
                }

                // 2. Get JWT settings
                var jwtSettings = configuration.GetSection("JwtSettings");

                var secretKey = jwtSettings["Key"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];

                if (string.IsNullOrWhiteSpace(secretKey) ||
                    string.IsNullOrWhiteSpace(issuer) ||
                    string.IsNullOrWhiteSpace(audience))
                {
                    return StatusCode(500, "JWT settings are missing");
                }

                // 3. Create claims
                var claims = new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, assetdata.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("FirstName", assetdata.FirstName),
            new Claim("EmployeeId", assetdata.EmployeeId.ToString())
        };

                // 4. Create security key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey));

                // 5. Create credentials
                var creds = new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256);

                // 6. Generate token
                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(15),
                    signingCredentials: creds);

                // 7. Convert token into string
                var tokenKey = new JwtSecurityTokenHandler()
                    .WriteToken(token);

                // 8. Return response
                var result = new
                {
                    FirstName = assetdata.FirstName,
                    Token = tokenKey
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // Get all appointments
        [HttpGet("Appointments")]
        public IActionResult GetAppointments()
        {
            var a = new List<AppointmentDto>();

            try
            {
                var appointmentdata = dbContext.Appointments.ToList();

                if (appointmentdata == null || appointmentdata.Count == 0)
                {
                    return NotFound("No appointment data found");
                }

                a = mapper.Map<List<AppointmentDto>>(appointmentdata);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(a);
        }

        // Get appointment by ID
        [HttpGet("Appointments/{id}")]
        public IActionResult GetAppointmentById(int id)
        {
            var a = new AppointmentDto();

            try
            {
                var appointmentdata = dbContext.Appointments
                    .FirstOrDefault(x => x.Id == id);

                if (appointmentdata == null)
                {
                    return NotFound("Appointment not found");
                }

                a = mapper.Map<AppointmentDto>(appointmentdata);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(a);
        }

        // Create appointment
        [HttpPost("Appointments")]
        public IActionResult CreateAppointment([FromBody] AppointmentDto dto)
        {
            try
            {
                var appointmentdata = mapper.Map<Appointment>(dto);

                dbContext.Appointments.Add(appointmentdata);
                dbContext.SaveChanges();

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = appointmentdata.Id },
                    appointmentdata
                );
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating appointment: {ex.Message}");
            }
        }

        // Update appointment
        [HttpPut("Appointments/{id}")]
        public IActionResult UpdateAppointment(int id, [FromBody] AppointmentDto dto)
        {
            try
            {
                var appointmentdata = dbContext.Appointments
                    .FirstOrDefault(x => x.Id == id);

                if (appointmentdata == null)
                {
                    return NotFound("Appointment not found");
                }

                mapper.Map(dto, appointmentdata);

                appointmentdata.Id = id;

                dbContext.SaveChanges();

                return Ok(appointmentdata);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("Medicallogin")]
        [AllowAnonymous]
        public IActionResult postmedicallogin([FromBody] MedicalLoginDto dto)
        {
            try
            {
                // 1. Check user credentials
                var appointment = dbContext.Appointments.FirstOrDefault(u =>
                    u.PatientName == dto.PatientName &&
                    u.PhoneNumber == dto.PhoneNumber);

                if (appointment == null)
                {
                    return Unauthorized("Invalid login credentials");
                }

                // 2. Get JWT settings
                var jwtSettings = configuration.GetSection("JwtSettings");

                var secretKey = jwtSettings["Key"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];

                if (string.IsNullOrWhiteSpace(secretKey) ||
                    string.IsNullOrWhiteSpace(issuer) ||
                    string.IsNullOrWhiteSpace(audience))
                {
                    return StatusCode(500, "JWT settings are missing");
                }

                // 3. Create claims
                var claims = new[]
                {
            new Claim(JwtRegisteredClaimNames.Sub, appointment.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("PatientName", appointment.PatientName),
            new Claim("PhoneNumber", appointment.PhoneNumber)
        };

                // 4. Create security key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey));

                // 5. Create credentials
                var creds = new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256);

                // 6. Generate token
                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(15),
                    signingCredentials: creds);

                // 7. Convert token into string
                var tokenKey = new JwtSecurityTokenHandler()
                    .WriteToken(token);

                // 8. Return response
                var result = new MedicalResponseDto
                {
                    PatientName = appointment.PatientName,
                    Token = tokenKey
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }




        // Delete appointment
        [HttpDelete("Appointments/{id}")]
        public IActionResult DeleteAppointmentById(int id)
        {
            try
            {
                var appointmentdata = dbContext.Appointments
                    .FirstOrDefault(x => x.Id == id);

                if (appointmentdata == null)
                {
                    return NotFound("Appointment not found");
                }

                dbContext.Appointments.Remove(appointmentdata);
                dbContext.SaveChanges();

                return Ok(appointmentdata);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}

