namespace Kaktushaus.Domain.Models;

public class IdentificationResult
{
    public string CommonName { get; set; } = string.Empty;
    public string LatinName { get; set; } = string.Empty;
    public double Score { get; set; }
}
