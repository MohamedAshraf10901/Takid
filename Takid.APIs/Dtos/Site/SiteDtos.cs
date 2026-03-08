namespace Takid.APIs.Dtos.Site;

public class SiteDto
{
    public int Id { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateSiteDto
{
    public string SiteName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ClientName { get; set; } = string.Empty;
}
