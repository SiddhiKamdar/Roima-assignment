using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly ApplicationRepository _applicationRepository;
        public ApplicationsController(ApplicationRepository applicationRepository)
        {
            _applicationRepository = applicationRepository;
        }

        /// <summary>
        /// Get paged list of applications with full candidate details.
        /// Query params: pageNumber, pageSize, jobId, statusId, searchText, sortBy, sortDir
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] int? jobId = null,
            [FromQuery] int? statusId = null,
            [FromQuery] string searchText = null,
            [FromQuery] string sortBy = "applied_at",
            [FromQuery] string sortDir = "DESC")
        {
            try
            {
                var (items, total) = await _applicationRepository.GetAllApplicationsPagedAsync(
                    pageNumber, pageSize, jobId, statusId, searchText, sortBy, sortDir);

                return Ok(new ApiResponse<IEnumerable<ApplicationDto>>
                {
                    Success = true,
                    Data = items,
                    TotalCount = total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _applicationRepository.GetApplicationByIdAsync(id);
                if (item == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Application not found"
                    });
                }

                return Ok(new ApiResponse<ApplicationDetailDto>
                {
                    Success = true,
                    Data = item
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// Create a new application linking a candidate to a job.
        /// Enforces one application per job-candidate pair.
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApplicationCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (request.JobId <= 0 || request.CandidateId <= 0 || request.StatusId <= 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "JobId, CandidateId and StatusId are required."
                });
            }

            try
            {
                var created = await _applicationRepository.CreateApplicationAsync(request);

                return Ok(new ApiResponse<ApplicationCreatedDto>
                {
                    Success = true,
                    Data = created
                });
            }
            catch (InvalidOperationException ex)
            {
                // Job / candidate not found, or duplicate application
                return Conflict(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }


        /// Change application status (e.g., Screening, Shortlisted, Interview, Offer, Joined, Rejected, OnHold)
        /// and log optional reason.

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] ApplicationStatusChangeRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            try
            {
                var ok = await _applicationRepository.ChangeApplicationStatusAsync(
                    id,
                    request.StatusId,
                    request.Reason,
                    request.ChangedBy);

                if (!ok)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Application not found."
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Application status updated."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        /// Mark application as joined and create an employee record in hr_employees.
        [HttpPatch("{id:int}/joining")]
        public async Task<IActionResult> MarkJoined(int id, [FromBody] ApplicationJoiningRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (request.JoiningDate == default ||
                string.IsNullOrWhiteSpace(request.EmployeeNo) ||
                string.IsNullOrWhiteSpace(request.EmploymentType) ||
                request.EmploymentStatusId <= 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "JoiningDate, EmployeeNo, EmploymentType and EmploymentStatusId are required."
                });
            }

            try
            {
                var ok = await _applicationRepository.MarkApplicationJoinedAsync(id, request);

                if (!ok)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Application not found."
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Application marked as joined and employee created."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}
