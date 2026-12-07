using Core.ServiceData;
using System.ComponentModel.DataAnnotations;

namespace Api.Requests
{
    public class GrantXpRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public double Amount { get; set; }
        [Required]
        public XPSources Source { get; set; }
    }
}
