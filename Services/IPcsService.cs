using Tut7.Api.DTOs;

namespace Tut7.Api.Services;

public interface IPcsService
{
    Task<ICollection<PcDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<PcComponentsResponseDto?> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken);
    Task<PcDto> CreateAsync(PcCreateUpdateDto request, CancellationToken cancellationToken);
    Task<PcDto?> UpdateAsync(int id, PcCreateUpdateDto request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
