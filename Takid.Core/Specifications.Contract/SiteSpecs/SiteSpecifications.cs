using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takid.Core.Entities;
using Takid.Core.Specifications.Contract;

namespace Takid.Core.Specifications.Contract.SiteSpecs;

public class SiteByFilterSpecification : BaseSpecifications<Site>
{
    public SiteByFilterSpecification(string? city = null)
        : base(s => (string.IsNullOrEmpty(city) || s.City.ToLower() == city.ToLower()) && s.IsActive)
    { }
}