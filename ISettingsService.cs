using OrionDuplicateInspector.Models;

namespace OrionDuplicateInspector.Contracts;

public interface ISettingsService
{
    ApplicationSettings Load();

    void Save(ApplicationSettings settings);
}