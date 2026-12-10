using CV_Tool_App_DB.Models;
using CV_Tool_App_Services.Dtos;
using CV_Tool_App_Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace CV_Tool_App_Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(ILogger<DocumentService> logger)
        {
            _logger = logger;
        }

        public DocumentDto GetDocument()
        {
            _logger.LogInformation("GetDocument called");
            var document = CreateDocument();
            _logger.LogInformation("GetDocument returned document with Id: {Id}.", document.Id);
            return new DocumentDto(document.Id, document.UserId, document.Version);
        }

        private Document CreateDocument()
        {
            return new Document { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Version = Random.Shared.Next(1, 100) };
        }
    }
}
