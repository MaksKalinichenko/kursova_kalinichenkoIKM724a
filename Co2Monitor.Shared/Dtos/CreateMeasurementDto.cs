using System.ComponentModel.DataAnnotations;

namespace Co2Monitor.Shared.Dtos;

public class CreateMeasurementDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть приміщення")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Введіть показник сенсора")]
    [Range(0, 10000, ErrorMessage = "Значення CO2 має бути в межах 0–10000 ppm")]
    public int? Ppm { get; set; }
}