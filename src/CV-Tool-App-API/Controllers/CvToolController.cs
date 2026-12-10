using CV_Tool_App_Services.Interfaces;
using CV_Tool_App_Services.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CV_Tool_App_API.Controllers
{
    /// <summary>
    /// Provides operations for retrieving documents.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class CvToolController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Creates a document controller.
        /// </summary>
        /// <param name="documentService">Service used to retrieve documents.</param>
        public CvToolController(
            IDocumentService documentService)
        {
            _documentService = documentService;
        }

        /// <summary>
        /// Retrieves the document.
        /// </summary>
        /// <returns>The retrieved document.</returns>
        /// <response code="200">Returns the document.</response>
        [HttpGet("GetDocument")]
        [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
        public IActionResult GetDocument()
        {
            var document = _documentService.GetDocument();
            return Ok(document);
        }
    }
}
