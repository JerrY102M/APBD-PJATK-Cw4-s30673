using Microsoft.EntityFrameworkCore;
using Tut7.Api.Data;
using Tut7.Api.DTOs;
using Tut7.Api.Entities;

namespace Tut7.Api.Services;

public class PcsService(AppDbContext dbContext) : IPcsService
{
    public async Task<ICollection<PcDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Pcs
            .AsNoTracking()
            .OrderBy(pc => pc.Id)
            .Select(pc => new PcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PcComponentsResponseDto?> GetByIdWithComponentsAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.Pcs
            .AsNoTracking()
            .Where(pc => pc.Id == id)
            .Select(pc => new PcComponentsResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PcComponents
                    .OrderBy(pcComponent => pcComponent.ComponentCode)
                    .Select(pcComponent => new PcComponentDto
                    {
                        Amount = pcComponent.Amount,
                        Component = new ComponentDto
                        {
                            Code = pcComponent.Component.Code,
                            Name = pcComponent.Component.Name,
                            Description = pcComponent.Component.Description,
                            Manufacturer = new ComponentManufacturerDto
                            {
                                Id = pcComponent.Component.Manufacturer.Id,
                                Abbreviation = pcComponent.Component.Manufacturer.Abbreviation,
                                FullName = pcComponent.Component.Manufacturer.FullName,
                                FoundationDate = pcComponent.Component.Manufacturer.FoundationDate
                            },
                            Type = new ComponentTypeDto
                            {
                                Id = pcComponent.Component.Type.Id,
                                Abbreviation = pcComponent.Component.Type.Abbreviation,
                                Name = pcComponent.Component.Type.Name
                            }
                        }
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PcDto> CreateAsync(PcCreateUpdateDto request, CancellationToken cancellationToken)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        dbContext.Pcs.Add(pc);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(pc);
    }

    public async Task<PcDto?> UpdateAsync(int id, PcCreateUpdateDto request, CancellationToken cancellationToken)
    {
        var pc = await dbContext.Pcs.FirstOrDefaultAsync(pc => pc.Id == id, cancellationToken);
        if (pc is null)
        {
            return null;
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await dbContext.SaveChangesAsync(cancellationToken);
        return MapToDto(pc);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var pc = await dbContext.Pcs.FirstOrDefaultAsync(pc => pc.Id == id, cancellationToken);
        if (pc is null)
        {
            return false;
        }

        dbContext.Pcs.Remove(pc);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static PcDto MapToDto(Pc pc)
    {
        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}
