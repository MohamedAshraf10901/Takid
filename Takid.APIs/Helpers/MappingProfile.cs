using AutoMapper;
using Takid.APIs.Dtos.Attendance;
using Takid.APIs.Dtos.Guard;
using Takid.APIs.Dtos.Shift;
using Takid.APIs.Dtos.Site;
using Takid.Core.Entities;

namespace Takid.APIs.Helpers;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Guard, GuardDto>();
        CreateMap<Guard, GuardDetailDto>()
            .ForMember(d => d.Assignments, o => o.MapFrom(s => s.ShiftAssignments));

        CreateMap<CreateGuardDto, Guard>();

        CreateMap<ShiftAssignment, ShiftSummaryDto>()
            .ForMember(d => d.SiteName, o => o.MapFrom(s => s.Site != null ? s.Site.SiteName : string.Empty))
            .ForMember(d => d.StartTime, o => o.MapFrom(s => s.StartTime.ToString(@"hh\:mm")))
            .ForMember(d => d.EndTime, o => o.MapFrom(s => s.EndTime.ToString(@"hh\:mm")))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Site, SiteDto>();
        CreateMap<CreateSiteDto, Site>();

        CreateMap<ShiftAssignment, ShiftDto>()
            .ForMember(d => d.GuardName, o => o.MapFrom(s => s.Guard != null ? s.Guard.FullName : string.Empty))
            .ForMember(d => d.SiteName, o => o.MapFrom(s => s.Site != null ? s.Site.SiteName : string.Empty))
            .ForMember(d => d.StartTime, o => o.MapFrom(s => s.StartTime.ToString(@"hh\:mm")))
            .ForMember(d => d.EndTime, o => o.MapFrom(s => s.EndTime.ToString(@"hh\:mm")));

        CreateMap<AttendanceRecord, AttendanceDto>()
            .ForMember(d => d.GuardName, o => o.MapFrom(s => s.ShiftAssignment != null && s.ShiftAssignment.Guard != null ? s.ShiftAssignment.Guard.FullName : string.Empty))
            .ForMember(d => d.SiteName, o => o.MapFrom(s => s.ShiftAssignment != null && s.ShiftAssignment.Site != null ? s.ShiftAssignment.Site.SiteName : string.Empty));
    }
}
