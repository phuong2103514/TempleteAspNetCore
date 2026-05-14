using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pratice.DTO;
using Pratice.Services;

namespace Pratice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentController(AppointmentService appointmentService) 
        {
            _appointmentService = appointmentService;
        }

        [HttpPost("createAppointment")]
        public async Task<IActionResult> CreateAppointment(AppointmentRequest request)
        {
            try
            {
                var result = await _appointmentService.createAppointment(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("getListAppointment")]
        public async Task<IActionResult> GetListAppointment()
        {
            try
            {
                var result = await _appointmentService.getListAppointment();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("updateAppointment/{id}")]
        public async Task<IActionResult> UpdateAppointment(int id, AppointmentRequest request)
        {
            try
            {
                var result = await _appointmentService.updateAppointment(id, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("deleteAppointment/{id}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            try
            {
                var result = await _appointmentService.deleteAppointment(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
