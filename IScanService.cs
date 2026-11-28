using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Contracts;

public interface IScanService
{
    Task<ScanResult> ScanAsync(
        ScanRequest request);
}