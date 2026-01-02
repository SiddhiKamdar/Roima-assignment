using api.Models;
using api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OffersController : ControllerBase
    {
        private readonly OfferRepository _offerRepository;

        public OffersController(OfferRepository offerRepository)
        {
            _offerRepository = offerRepository;
        }

        /// Create a new offer for an application (only one per application).
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OfferCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (request.ApplicationId <= 0 || request.CtcAnnual <= 0 || request.StatusId <= 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "ApplicationId, CtcAnnual and StatusId are required."
                });
            }

            try
            {
                var created = await _offerRepository.CreateOfferAsync(request);

                return Ok(new ApiResponse<OfferDto>
                {
                    Success = true,
                    Data = created
                });
            }
            catch (InvalidOperationException ex)
            {
                // Application not found / offer exists / invalid status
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

        /// Change offer status (Offered, Accepted, Declined, etc.).
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] OfferStatusChangeRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (request.StatusId <= 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "StatusId is required."
                });
            }

            try
            {
                var ok = await _offerRepository.ChangeOfferStatusAsync(id, request.StatusId, request.ChangedBy);

                if (!ok)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Offer not found."
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Offer status updated."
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
