using Microsoft.AspNetCore.Mvc;
using ReadNewsAPI.DTOs.Response;
using ReadNewsAPI.Services;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReadNewsAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ILogger<TagController> _logger;
        private readonly ITagService _tagService;
        public TagController(ILogger<TagController> logger, ITagService tagService)
        {
            _logger = logger;
            _tagService = tagService;
        }
        // GET: api/<TagController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tags = await _tagService.GetAllAsync();
            if (tags == null || !tags.Any())
            {
                return Ok(ApiResponse<object>.Success("No tags found."));
            }
            return Ok(ApiResponse<IEnumerable<TagResponse>>.Success(tags, ""));
        }

        // GET api/<TagController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
           var tag = await _tagService.GetByIdAsync(id);
            if (tag == null)
            {
                return NotFound(ApiResponse<object>.Fail($"Tag with ID {id} not found."));
            }
            return Ok(ApiResponse<TagResponse>.Success(tag, ""));
        }

        // POST api/<TagController>
        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return BadRequest(ApiResponse<object>.Fail("Tag value cannot be null or empty."));
            }

                var tag = _tagService.AddAsync(value);
                return CreatedAtAction(nameof(Get), ApiResponse<TagResponse>.Success(new TagResponse {TagId = tag.Id, Name = value}, "Tag created successfully."));

        }

        // PUT api/<TagController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] string value)
        {
            if(id == default || string.IsNullOrEmpty(value))
            {
                return BadRequest(ApiResponse<object>.Fail("Tag ID and value cannot be null or empty."));
            }
            await _tagService.UpdateAsync(value, id);
            return Ok(ApiResponse<bool>.Success(true, "Tag updated successfully."));
        }

        // DELETE api/<TagController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == default)
            {
                return BadRequest(ApiResponse<object>.Fail("Tag ID cannot be null or empty."));
            }
            await _tagService.DeleteAsync(id);
            
            return Ok(ApiResponse<bool>.Success(true, "Tag deleted successfully."));
        }
    }
}
