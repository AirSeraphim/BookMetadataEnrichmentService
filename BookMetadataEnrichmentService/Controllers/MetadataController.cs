using BookMetadataEnrichmentService.Models;
using BookMetadataEnrichmentService.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookMetadataEnrichmentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetadataController : ControllerBase
    {
        private readonly IMetadataService _metadataService;
        private readonly ILogger<MetadataController> _logger;

        public MetadataController(IMetadataService metadataService, ILogger<MetadataController> logger)
        {
            _metadataService = metadataService ?? throw new ArgumentNullException(nameof(metadataService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Запрашивает обогащение метаданных книги.
        /// </summary>
        /// <param name="request">Объект запроса, содержащий информацию для поиска (название, автор, ISBN).</param>
        /// <returns>Объект ответа с результатами обогащения.</returns>
        [HttpPost("enrich")]
        [ProducesResponseType(typeof(EnrichmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(EnrichmentResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(EnrichmentResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(EnrichmentResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<EnrichmentResponse>> EnrichMetadata([FromBody] EnrichmentRequest request)
        {
            if (request == null)
            {
                return BadRequest(new EnrichmentResponse(false, "Request object cannot be null."));
            }

            var result = await _metadataService.EnrichMetadataAsync(request);

            if (result.Success)
            {
                return Ok(result); // 200 OK
            }
            else
            {
                // Возвращаем 404, если книга не найдена, или 500 с понятным сообщением
                if (result.Message.Contains("found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result); // 404 Not Found
                }
                else
                {
                    // Для других ошибок — 500 с сообщением
                    return StatusCode(500, new EnrichmentResponse(false, $"Internal error: {result.Message}"));
                }
            }
        }
    }
}