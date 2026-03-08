using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takid.APIs.Dtos.Guard;
using Takid.APIs.Errors;
using Takid.APIs.Helpers;
using Takid.Core;
using Takid.Core.Entities;
using Takid.Core.Enums;
using Takid.Core.Repositories.Contract;
using Takid.Core.Specifications.Contract.GuardSpecs;

namespace Takid.APIs.Controllers;

[ApiController]
[Route("api/guards")]
[Authorize]
public class GuardsController : ControllerBase
{
    private readonly IGenericRepository<Guard> _guardsRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GuardsController(IGenericRepository<Guard> guardsRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _guardsRepo = guardsRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<Pagination<GuardDto>>> GetAll([FromQuery] GuardSpecParams specParams)
    {
        var spec = new GuardWithFiltersSpecification(specParams);
        var countSpec = new GuardWithFiltersSpecification(specParams.Search);

        var guards = await _guardsRepo.GetAllWithSpecAsync(spec);
        var count = await _guardsRepo.GetCountWithSpecAsync(countSpec);
        var dtos = _mapper.Map<IEnumerable<GuardDto>>(guards);

        return Ok(new Pagination<GuardDto>(specParams.PageIndex, specParams.PageSize, count, dtos));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GuardDetailDto>> GetById(int id)
    {
        var spec = new GuardWithAssignmentsSpecification(id);
        var guard = await _guardsRepo.GetWithSpecAsync(spec);
        if (guard is null) return NotFound(new ApiResponse(404));

        return Ok(_mapper.Map<GuardDetailDto>(guard));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GuardDto>> Create(CreateGuardDto dto)
    {
        var existing = await _guardsRepo.GetAllWithSpecAsync(
            new GuardWithFiltersSpecification(dto.NationalId));

        if (existing.Any(g => g.NationalId == dto.NationalId))
            return Conflict(new ApiResponse(409, "National ID already exists"));

        var guard = _mapper.Map<Guard>(dto);
        await _guardsRepo.AddAsync(guard);
        await _unitOfWork.CompleteAsync();

        return CreatedAtAction(nameof(GetById), new { id = guard.Id }, _mapper.Map<GuardDto>(guard));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GuardDto>> Update(int id, UpdateGuardDto dto)
    {
        var guard = await _guardsRepo.GetByIdAsync(id);
        if (guard is null) return NotFound(new ApiResponse(404));

        if (dto.FullName != null) guard.FullName = dto.FullName;
        if (dto.PhoneNumber != null) guard.PhoneNumber = dto.PhoneNumber;
        if (dto.Email != null) guard.Email = dto.Email;
        if (dto.Status.HasValue) guard.Status = dto.Status.Value;
        if (dto.PhotoUrl != null) guard.PhotoUrl = dto.PhotoUrl;
        guard.UpdatedAt = DateTime.UtcNow;

        _guardsRepo.Update(guard);
        await _unitOfWork.CompleteAsync();

        return Ok(_mapper.Map<GuardDto>(guard));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id)
    {
        var guard = await _guardsRepo.GetByIdAsync(id);
        if (guard is null) return NotFound(new ApiResponse(404));

        guard.Status = GuardStatus.Inactive;
        guard.UpdatedAt = DateTime.UtcNow;
        _guardsRepo.Update(guard);
        await _unitOfWork.CompleteAsync();

        return Ok(new ApiResponse(200, "Guard deactivated successfully"));
    }
}
