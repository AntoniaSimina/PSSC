using domain.models;
namespace repositories;

public interface IAwbsRepository
{
    Task AddAwbAsync(GeneratedAWB awb);
}