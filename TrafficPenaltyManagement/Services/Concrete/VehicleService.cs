using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.BLL.Exceptions;
using TrafficPenaltyManagement.DTOs.Common;
using TrafficPenaltyManagement.DTOs.Vehicles;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Repository.Abstract;
using TrafficPenaltyManagement.Services.Abstract;
using TrafficPenaltyManagement.Services.Mapping;

namespace TrafficPenaltyManagement.Services.Concrete;

public class VehicleService : IVehicleService
{
    private readonly IUnitOfWork _unitOfWork;

    public VehicleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<VehicleDto>> GetPagedAsync(
        VehicleFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Vehicles
            .Query()
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();

            query = query.Where(vehicle =>
                vehicle.PlateNumber.ToLower().Contains(search) ||
                vehicle.Brand.ToLower().Contains(search) ||
                vehicle.Model.ToLower().Contains(search));
        }

        if (filter.VehicleType.HasValue)
        {
            query = query.Where(vehicle =>
                vehicle.VehicleType == filter.VehicleType.Value);
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(vehicle =>
                vehicle.IsActive == filter.IsActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var vehicles = await query
            .OrderByDescending(vehicle => vehicle.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(vehicle => new
            {
                Vehicle = vehicle,
                PenaltyCount = vehicle.Penalties.Count()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<VehicleDto>
        {
            Items = vehicles
                .Select(item => item.Vehicle.ToDto(item.PenaltyCount))
                .ToList(),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<List<VehicleLookupDto>> GetLookupAsync(
        CancellationToken cancellationToken = default)
    {
        var vehicles = await _unitOfWork.Vehicles
            .Query()
            .AsNoTracking()
            .Where(vehicle => vehicle.IsActive)
            .OrderBy(vehicle => vehicle.PlateNumber)
            .ToListAsync(cancellationToken);

        return vehicles
            .Select(vehicle => vehicle.ToLookupDto())
            .ToList();
    }

    public async Task<VehicleDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await _unitOfWork.Vehicles
            .GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Araç", id);

        return vehicle.ToDto();
    }

    public async Task<VehicleDto> CreateAsync(
        VehicleCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        var plate = NormalizePlate(dto.PlateNumber);

        if (await _unitOfWork.Vehicles.PlateExistsAsync(
                plate, null, cancellationToken))
        {
            throw new BusinessRuleException(
                $"'{plate}' plakası zaten kayıtlı.");
        }

        var vehicle = new Vehicle
        {
            PlateNumber = plate,
            VehicleType = dto.VehicleType,
            Brand = dto.Brand.Trim(),
            Model = dto.Model.Trim(),
            ModelYear = dto.ModelYear,
            IsActive = dto.IsActive
        };

        await _unitOfWork.Vehicles.AddAsync(
            vehicle, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return vehicle.ToDto();
    }

    public async Task<VehicleDto> UpdateAsync(
        int id,
        VehicleUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await _unitOfWork.Vehicles
            .GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Araç", id);

        var plate = NormalizePlate(dto.PlateNumber);

        if (await _unitOfWork.Vehicles.PlateExistsAsync(
                plate, id, cancellationToken))
        {
            throw new BusinessRuleException(
                $"'{plate}' plakası başka bir araçta kayıtlı.");
        }

        vehicle.PlateNumber = plate;
        vehicle.VehicleType = dto.VehicleType;
        vehicle.Brand = dto.Brand.Trim();
        vehicle.Model = dto.Model.Trim();
        vehicle.ModelYear = dto.ModelYear;
        vehicle.IsActive = dto.IsActive;
        vehicle.UpdatedAt = DateTime.Now;

        _unitOfWork.Vehicles.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return vehicle.ToDto();
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await _unitOfWork.Vehicles
            .GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Araç", id);

        if (await _unitOfWork.Vehicles.HasPenaltiesAsync(
        id, cancellationToken))
        {
            throw new BusinessRuleException(
                "Bu araca ait trafik cezası kayıtları bulunduğu için araç silinemez. Aracı pasife alabilirsiniz.");
        }

        vehicle.UpdatedAt = DateTime.Now;

        _unitOfWork.Vehicles.SoftDelete(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Plakayı boşluksuz ve büyük harfli hâle getirir.</summary>
    private static string NormalizePlate(string plateNumber)
    {
        return plateNumber
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .ToUpperInvariant();
    }
}
