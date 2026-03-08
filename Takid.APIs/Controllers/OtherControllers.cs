using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takid.APIs.Dtos.Attendance;
using Takid.APIs.Dtos.Shift;
using Takid.APIs.Dtos.Site;
using Takid.APIs.Errors;
using Takid.Core;
using Takid.Core.Entities;
using Takid.Core.Enums;
using Takid.Core.Repositories.Contract;
using Takid.Core.Specifications.Contract.AttendanceSpecs;
using Takid.Core.Specifications.Contract.ShiftSpecs;
using Takid.Core.Specifications.Contract.SiteSpecs;

namespace Takid.APIs.Controllers;

[ApiController]
[Route("api/sites")]
[Authorize]
public class SitesController : ControllerBase
{
    private readonly IGenericRepository<Site> _sitesRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SitesController(IGenericRepository<Site> sitesRepo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _sitesRepo = sitesRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SiteDto>>> GetAll([FromQuery] string? city = null)
    {
        var sites = string.IsNullOrEmpty(city)
        ? await _sitesRepo.GetAllAsync()
        : await _sitesRepo.GetAllWithSpecAsync(new SiteByFilterSpecification(city));

        return Ok(_mapper.Map<IEnumerable<SiteDto>>(sites));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SiteDto>> Create(CreateSiteDto dto)
    {
        if (dto.Latitude < -90 || dto.Latitude > 90 || dto.Longitude < -180 || dto.Longitude > 180)
            return BadRequest(new ApiResponse(400, "Invalid GPS coordinates"));

        var site = _mapper.Map<Site>(dto);
        await _sitesRepo.AddAsync(site);
        await _unitOfWork.CompleteAsync();

        return CreatedAtAction(nameof(GetAll), _mapper.Map<SiteDto>(site));
    }
}

[ApiController]
[Route("api/shifts")]
[Authorize]
public class ShiftsController : ControllerBase
{
    private readonly IGenericRepository<ShiftAssignment> _shiftsRepo;
    private readonly IGenericRepository<Guard> _guardsRepo;
    private readonly IGenericRepository<Site> _sitesRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ShiftsController(IGenericRepository<ShiftAssignment> shiftsRepo,
        IGenericRepository<Guard> guardsRepo, IGenericRepository<Site> sitesRepo,
        IUnitOfWork unitOfWork, IMapper mapper)
    {
        _shiftsRepo = shiftsRepo;
        _guardsRepo = guardsRepo;
        _sitesRepo = sitesRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ShiftDto>> Create(CreateShiftDto dto)
    {
        if (await _guardsRepo.GetByIdAsync(dto.GuardId) is null)
            return NotFound(new ApiResponse(404, "Guard not found"));

        if (await _sitesRepo.GetByIdAsync(dto.SiteId) is null)
            return NotFound(new ApiResponse(404, "Site not found"));

        if (!TimeSpan.TryParse(dto.StartTime, out var start) || !TimeSpan.TryParse(dto.EndTime, out var end))
            return BadRequest(new ApiResponse(400, "Invalid time format. Use HH:mm"));

        var conflictSpec = new ShiftConflictSpecification(dto.GuardId, dto.ShiftDate, start, end);
        var conflicts = await _shiftsRepo.GetAllWithSpecAsync(conflictSpec);
        if (conflicts.Any()) return Conflict(new ApiResponse(409, "Guard has a conflicting shift"));

        var shift = new ShiftAssignment
        {
            GuardId = dto.GuardId, SiteId = dto.SiteId,
            ShiftDate = dto.ShiftDate, StartTime = start, EndTime = end
        };

        await _shiftsRepo.AddAsync(shift);
        await _unitOfWork.CompleteAsync();

        var spec = new ShiftWithDetailsSpecification(shift.Id);
        var created = await _shiftsRepo.GetWithSpecAsync(spec);
        return CreatedAtAction(nameof(GetGuardShifts), new { id = dto.GuardId }, _mapper.Map<ShiftDto>(created));
    }

    [HttpGet("guard/{id}")]
    public async Task<ActionResult<IEnumerable<ShiftDto>>> GetGuardShifts(
        int id, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        if (await _guardsRepo.GetByIdAsync(id) is null)
            return NotFound(new ApiResponse(404, "Guard not found"));

        var spec = new ShiftWithDetailsSpecification(new ShiftSpecParams { GuardId = id, From = from, To = to });
        var shifts = await _shiftsRepo.GetAllWithSpecAsync(spec);
        return Ok(_mapper.Map<IEnumerable<ShiftDto>>(shifts));
    }
}

[ApiController]
[Route("api/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IGenericRepository<AttendanceRecord> _attendanceRepo;
    private readonly IGenericRepository<ShiftAssignment> _shiftsRepo;
    private readonly IGenericRepository<Site> _sitesRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private const double MaxDistanceKm = 0.5;

    public AttendanceController(IGenericRepository<AttendanceRecord> attendanceRepo,
        IGenericRepository<ShiftAssignment> shiftsRepo, IGenericRepository<Site> sitesRepo,
        IUnitOfWork unitOfWork, IMapper mapper)
    {
        _attendanceRepo = attendanceRepo;
        _shiftsRepo = shiftsRepo;
        _sitesRepo = sitesRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    [HttpPost("checkin")]
    public async Task<ActionResult<AttendanceDto>> CheckIn(CheckInDto dto)
    {
        var shift = await _shiftsRepo.GetByIdAsync(dto.ShiftAssignmentId);
        if (shift is null) return NotFound(new ApiResponse(404, "Shift not found"));

        var existingSpec = new AttendanceReportSpecification(dto.ShiftAssignmentId);
        var existing = await _attendanceRepo.GetWithSpecAsync(existingSpec);
        if (existing != null) return Conflict(new ApiResponse(409, "Already checked in"));

        var site = await _sitesRepo.GetByIdAsync(shift.SiteId);
        var distance = CalculateDistance(dto.Latitude, dto.Longitude, site!.Latitude, site.Longitude);
        if (distance > MaxDistanceKm)
            return BadRequest(new ApiResponse(400, $"Too far from site: {distance:F2}km (max {MaxDistanceKm}km)"));

        var record = new AttendanceRecord
        {
            ShiftAssignmentId = dto.ShiftAssignmentId,
            CheckInTime = DateTime.UtcNow,
            CheckInLatitude = dto.Latitude,
            CheckInLongitude = dto.Longitude,
            Notes = dto.Notes
        };

        await _attendanceRepo.AddAsync(record);
        await _unitOfWork.CompleteAsync();
        return Ok(_mapper.Map<AttendanceDto>(record));
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<AttendanceDto>> CheckOut(CheckOutDto dto)
    {
        var spec = new AttendanceReportSpecification(dto.ShiftAssignmentId);
        var record = await _attendanceRepo.GetWithSpecAsync(spec);

        if (record is null) return NotFound(new ApiResponse(404, "No check-in found"));
        if (record.CheckOutTime.HasValue) return Conflict(new ApiResponse(409, "Already checked out"));

        record.CheckOutTime = DateTime.UtcNow;
        record.CheckOutLatitude = dto.Latitude;
        record.CheckOutLongitude = dto.Longitude;

        var shift = await _shiftsRepo.GetByIdAsync(dto.ShiftAssignmentId);
        if (shift != null) { shift.Status = ShiftStatus.Completed; _shiftsRepo.Update(shift); }

        _attendanceRepo.Update(record);
        await _unitOfWork.CompleteAsync();
        return Ok(_mapper.Map<AttendanceDto>(record));
    }

    [HttpGet("report")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetReport(
        [FromQuery] DateTime? date, [FromQuery] int? guardId, [FromQuery] int? siteId)
    {
        var spec = new AttendanceReportSpecification(date, guardId, siteId);
        var records = await _attendanceRepo.GetAllWithSpecAsync(spec);
        return Ok(_mapper.Map<IEnumerable<AttendanceDto>>(records));
    }

    private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
