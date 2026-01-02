using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InterviewRoundsController : ControllerBase
    {
        private readonly InterviewRoundRepository _interviewRoundRepository;

        public InterviewRoundsController(InterviewRoundRepository interviewRoundRepository)
        {
            _interviewRoundRepository = interviewRoundRepository;
        }


        /// Schedule a new interview round for an application with optional panel members.
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InterviewRoundCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (request.ApplicationId <= 0 || request.RoundNo <= 0 || string.IsNullOrWhiteSpace(request.RoundType))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "ApplicationId, RoundNo and RoundType are required."
                });
            }

            try
            {
                var created = await _interviewRoundRepository.CreateInterviewRoundAsync(request);

                return Ok(new ApiResponse<InterviewRoundCreatedDto>
                {
                    Success = true,
                    Data = created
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

        /// Get all interview rounds scheduled for this application.
        [HttpGet("{id:int}/interviewrounds")]
        public async Task<IActionResult> GetInterviewRounds(int id)
        {
            try
            {
                var rounds = await _interviewRoundRepository.GetRoundsByApplicationAsync(id);

                return Ok(new ApiResponse<IEnumerable<InterviewRoundListItemDto>>
                {
                    Success = true,
                    Data = rounds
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


        /// Change interview round status (Scheduled, Completed, Cancelled, NoShow, etc.).
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] InterviewRoundStatusChangeRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Status))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Status is required."
                });
            }

            try
            {
                var ok = await _interviewRoundRepository.ChangeRoundStatusAsync(
                    id,
                    request.Status,
                    request.ChangedBy);

                if (!ok)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Interview round not found."
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Interview round status updated."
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


        /// Submit feedback for an interview round by an interviewer (one per user per round).
        [HttpPost("{id:int}/feedback")]
        public async Task<IActionResult> AddFeedback(int id, [FromBody] InterviewFeedbackCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            // Ensure route id and body RoundId are consistent
            request.RoundId = id;

            if (request.UserId <= 0 || request.OverallRating < 1 || request.OverallRating > 5)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "UserId and OverallRating (1-5) are required."
                });
            }

            try
            {
                var created = await _interviewRoundRepository.CreateFeedbackAsync(request);

                return Ok(new ApiResponse<InterviewFeedbackDto>
                {
                    Success = true,
                    Data = created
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
