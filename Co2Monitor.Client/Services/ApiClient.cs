using System.Net.Http.Json;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Client.Services;

public class ApiException(string message) : Exception(message);

public class ApiClient(HttpClient http)
{
    public async Task<List<RoomDto>> GetRoomsAsync() =>
        await http.GetFromJsonAsync<List<RoomDto>>("api/rooms") ?? new();

    public async Task SaveRoomAsync(int? id, RoomEditDto dto) =>
        await Ensure(id is null ? await http.PostAsJsonAsync("api/rooms", dto)
                                : await http.PutAsJsonAsync($"api/rooms/{id}", dto));

    public async Task DeleteRoomAsync(int id) => await Ensure(await http.DeleteAsync($"api/rooms/{id}"));

    public async Task<MeasurementDto> CalculateAsync(CreateMeasurementDto dto)
    {
        var resp = await http.PostAsJsonAsync("api/measurements", dto);
        await Ensure(resp);
        return (await resp.Content.ReadFromJsonAsync<MeasurementDto>())!;
    }

    public async Task<List<MeasurementDto>> GetHistoryAsync(int? roomId, Co2Level? level, DateTime? from, DateTime? to)
    {
        var q = new List<string>();
        if (roomId.HasValue) q.Add($"roomId={roomId}");
        if (level.HasValue) q.Add($"level={(int)level.Value}");
        if (from.HasValue) q.Add($"from={from.Value:yyyy-MM-ddTHH:mm:ss}");
        if (to.HasValue) q.Add($"to={to.Value:yyyy-MM-ddTHH:mm:ss}");
        var url = "api/measurements" + (q.Count > 0 ? "?" + string.Join("&", q) : "");
        return await http.GetFromJsonAsync<List<MeasurementDto>>(url) ?? new();
    }

    public async Task DeleteMeasurementAsync(int id) =>
        await Ensure(await http.DeleteAsync($"api/measurements/{id}"));

    private static async Task Ensure(HttpResponseMessage resp)
    {
        if (resp.IsSuccessStatusCode) return;
        string msg;
        try { msg = (await resp.Content.ReadFromJsonAsync<ErrorBody>())?.Error ?? $"Помилка запиту ({(int)resp.StatusCode})"; }
        catch { msg = $"Помилка сервера ({(int)resp.StatusCode})"; }
        throw new ApiException(msg);
    }

    private record ErrorBody(string? Error);
}