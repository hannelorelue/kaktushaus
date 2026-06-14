using Kaktushaus.Application.Interfaces;
using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.UseCases;

public class IdentifyPlantUseCase(IIdentificationService identificationService)
{
    public Task<IEnumerable<IdentificationResult>> ExecuteAsync(Stream imageStream, string mimeType)
        => identificationService.IdentifyAsync(imageStream, mimeType);
}
