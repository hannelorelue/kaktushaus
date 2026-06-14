using Kaktushaus.Domain.Models;

namespace Kaktushaus.Application.Interfaces;

public interface IIdentificationService
{
    Task<IEnumerable<IdentificationResult>> IdentifyAsync(Stream imageStream, string mimeType);
}
