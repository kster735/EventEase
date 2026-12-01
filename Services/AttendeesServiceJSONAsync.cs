namespace EventEase.Services;

using EventEase.Models;
using System.Net.Http.Json;

// async crud operations for attendees
public class AttendeesServiceJSONAsync : IAttendeeService
{
    private readonly HttpClient _http;
    public AttendeesServiceJSONAsync(HttpClient http)
    {
        _http = http;
    }
    public Task<AttendeeModel> CreateAttendeeAsync(AttendeeModel newAttendee)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAttendeeAsync(int attendeeId)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<AttendeeModel>> GetAllAttendeesAsync()
    {
        var attendees = await _http.GetFromJsonAsync<IEnumerable<AttendeeModel>>("sample-data/attendees.json");
        return attendees ?? new List<AttendeeModel>();
    }

    public Task<List<AttendeeModel>> GetAttendeesByEventIdAsync(int eventId)
    {
        throw new NotImplementedException();
    }

    public Task<AttendeeModel> GetAttendeeByIdAsync(int attendeeId)
    {
        throw new NotImplementedException();
    }

    public Task<AttendeeModel> UpdateAttendeeAsync(AttendeeModel updatedAttendee)
    {
        throw new NotImplementedException();
    }
}