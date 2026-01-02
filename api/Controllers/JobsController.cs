using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly JobRepository _jobRepository;

        public JobsController(JobRepository jobRepository)
        {
            _jobRepository = jobRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJobs(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var (jobs, totalCount) = await _jobRepository.GetAllJobsPagedAsync(pageNumber, pageSize);

                return Ok(new ApiResponse<IEnumerable<JobDto>>
                {
                    Success = true,
                    Data = jobs,
                    TotalCount = totalCount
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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var job = await _jobRepository.GetJobByIdAsync(id);
                if (job == null)
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Job not found." });

                return Ok(new ApiResponse<JobDetailDto>
                {
                    Success = true,
                    Data = job
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateJob([FromBody] JobCreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.JobTitle))
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "JobTitle is required." });
            }

            try
            {
                var newJobId = await _jobRepository.AddJobAsync(dto);
                if (newJobId <= 0)
                {
                    return StatusCode(500, new ApiResponse<string> { Success = false, Message = "Failed to create job." });
                }

                return Ok(new ApiResponse<object> { Success = true, Data = new { JobId = newJobId } });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateJob([FromRoute] int id, [FromBody] JobUpdateDto dto)
        {
            if (dto == null)
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Request body required." });

            try
            {
                var updated = await _jobRepository.UpdateJobAsync(id, dto);
                if (!updated)
                    return NotFound(new ApiResponse<string> { Success = false, Message = "Job not found or update failed." });

                return Ok(new ApiResponse<object> { Success = true, Data = new { JobId = id } });
            }
            catch (SqlException sqlEx)
            {
                // surface SQL errors clearly
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = sqlEx.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string> { Success = false, Message = ex.Message });
            }
        }

        /// Change job status (Open / OnHold / Closed) and log reason/selected candidate.
        
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] JobStatusChangeRequest request)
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
                var ok = await _jobRepository.ChangeJobStatusAsync(
                    id,
                    request.StatusId,
                    request.Reason,
                    request.SelectedCandidateId,
                    request.ChangedBy);

                if (!ok)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Job not found."
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Job status updated."
                });
            }
            catch (SqlException ex) when (ex.Number == 50020)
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

    }
}
