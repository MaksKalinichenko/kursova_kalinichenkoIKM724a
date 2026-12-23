using System.ComponentModel.DataAnnotations;

namespace Co2Monitor.Shared.Dtos;

public class RoomEditDto : IValidatableObject
{
    [Required(ErrorMessage = "Вкажіть назву приміщення")]
    [StringLength(100, ErrorMessage = "Назва — не довше 100 символів")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Опис — не довше 300 символів")]
    public string? Description { get; set; }

    [Range(400, 5000, ErrorMessage = "Поріг «провітрити» має бути в межах 400–5000 ppm")]
    public int VentilateThresholdPpm { get; set; } = 1000;

    [Range(500, 10000, ErrorMessage = "Поріг «небезпечно» має бути в межах 500–10000 ppm")]
    public int DangerThresholdPpm { get; set; } = 2000;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (VentilateThresholdPpm >= DangerThresholdPpm)
        {
            yield return new ValidationResult(
                "Поріг «провітрити» має бути меншим за поріг «небезпечно»",
                new[] { nameof(VentilateThresholdPpm), nameof(DangerThresholdPpm) });
        }
    }
}