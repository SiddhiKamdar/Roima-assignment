using api.Models;
using api.Repositories;
using api.Services;
using Microsoft.AspNetCore.Mvc;
using ResumeParser;          
using ResumeParser.ResumeProcessor; 

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidatesController : Controller
    {
        private readonly CandidateRepository _candidateRepository;
        private readonly ResumeStorageService _resumeStorage;
        
        public CandidatesController(CandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public CandidatesController(
            CandidateRepository candidateRepository,
            ResumeStorageService resumeStorage)
        {
            _candidateRepository = candidateRepository;
            _resumeStorage = resumeStorage;
        }
        /// Get single candidate by id with skills.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _candidateRepository.GetCandidateByIdAsync(id);
                if (item == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Candidate not found"
                    });
                }

                return Ok(new ApiResponse<CandidateDetailDto>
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

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string searchText = null,
            [FromQuery] int? skillId = null,
            [FromQuery] string sortBy = "created_at",
            [FromQuery] string sortDir = "DESC")
        {
            try
            {
                var (items, total) = await _candidateRepository.GetAllCandidatesPagedAsync(
                    pageNumber, pageSize, searchText, skillId, sortBy, sortDir);

                return Ok(new ApiResponse<IEnumerable<CandidateListItemDto>>
                {
                    Success = true,
                    Data = items,
                    TotalCount = total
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CandidateCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.CandidateName) ||
                string.IsNullOrWhiteSpace(request.CandidateEmail))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "CandidateName and CandidateEmail are required."
                });
            }

            try
            {
                var created = await _candidateRepository.CreateCandidateAsync(request);

                return Ok(new ApiResponse<CandidateDetailDto>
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


        /// Update an existing candidate and replace their skills list.
        /// Skills in the request fully overwrite previous skills for this candidate.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CandidateCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Request body is required."
                });
            }

            if (string.IsNullOrWhiteSpace(request.CandidateName) ||
                string.IsNullOrWhiteSpace(request.CandidateEmail))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "CandidateName and CandidateEmail are required."
                });
            }

            try
            {
                var updated = await _candidateRepository.UpdateCandidateAsync(id, request);

                return Ok(new ApiResponse<CandidateDetailDto>
                {
                    Success = true,
                    Data = updated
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


        /// Get all applications for a candidate, including job title and status.
        [HttpGet("{id:int}/applications")]
        public async Task<IActionResult> GetApplications(int id)
        {
            try
            {
                var items = await _candidateRepository.GetCandidateApplicationsAsync(id);

                return Ok(new ApiResponse<IEnumerable<CandidateApplicationDto>>
                {
                    Success = true,
                    Data = items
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


        /// Soft delete a candidate (marks as deleted, does not remove history).
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _candidateRepository.DeleteCandidateAsync(id);

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Candidate deleted successfully."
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

        /// <summary>
        /// Uploads a resume, parses it, and auto-fills candidate details.
        /// Stores the resume under App_Data/Resumes and saves resume_url.
        /// </summary>
       /* [HttpPost("parse-resume")]
        public async Task<IActionResult> ParseResume([FromForm] IFormFile resumeFile)
        {
            if (resumeFile == null || resumeFile.Length == 0)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Resume file is required."
                });
            }

            try
            {
                // 1) Save file to App_Data/Resumes
                var relativePath = await _resumeStorage.SaveResumeAsync(resumeFile);

                // 2) Get physical path for parsing
                var physicalPath = _resumeStorage.GetPhysicalPath(relativePath);

                // 3) Extract data from resume (placeholder)
                // TODO: Replace with actual ResumeParser or Azure Document Intelligence call.
                // For now, assume you have a method ParseResumeFile that returns a simple object.
                var parsed = await ParseResumeFileAsync(physicalPath);

                // 4) Map parsed data to CandidateCreateRequest
                var request = new CandidateCreateRequest
                {
                    CandidateName = parsed.FullName,
                    CandidateEmail = parsed.Email,
                    CandidatePhone = parsed.Phone,
                    CandidateImage = null,
                    ResumeUrl = relativePath,   // store as relative path
                    ResumeText = parsed.RawText,
                    UserId = null,
                    SkillIds = parsed.SkillIds ?? new List<int>()
                };

                var created = await _candidateRepository.CreateCandidateAsync(request);

                return Ok(new ApiResponse<CandidateDetailDto>
                {
                    Success = true,
                    Data = created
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
*/


        /// <summary>
        /// Uses the Ajeet ResumeParser NuGet package to parse the resume file
        /// and extract basic candidate data.
        /// </summary>
       /* private async Task<ParsedResume> ParseResumeFileAsync(string path)
        {
            return await Task.Run(() =>
            {
                var parser = new ResumeParse();
                var output = parser.Parse(path); // from package sample[web:17]

                var parsed = new ParsedResume
                {
                    FullName = string.Join(" ",
                        new[] { output.FirstName, output.MiddleName, output.LastName }
                        .Where(x => !string.IsNullOrWhiteSpace(x))),
                    Email = output.EmailAddress,
                    Phone = (output.PhoneNumbers != null && output.PhoneNumbers.Any())
                        ? output.PhoneNumbers.First()
                        : null,
                    RawText = output.SummaryDescription // or another text property if the lib exposes one
                };

                // TODO: map output.Skills / Languages => SkillIds based on your lkp_skills table
                // For now, leave SkillIds empty; later you can query lkp_skills to map names to IDs.

                return parsed;
            });
        }*/
    }
}
