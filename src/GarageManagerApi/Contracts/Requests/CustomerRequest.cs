using System.ComponentModel.DataAnnotations;

namespace GarageManagerApi.Contracts.Requests;

public class CustomerRequest
{
    private string? _email;

    [Required, MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    public bool IsBusiness { get; set; }

    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    [EmailAddress, MaxLength(254)]
    public string? Email
    {
        get { return _email; }
        set { _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim(); }
    }
}
