using System.Net.Http.Json;
using TG.Blazor.IndexedDB;
using EventEase.Models;
namespace EventEase.Services;

public class IndexedDbSeeder
{
    private readonly HttpClient _http;
    private readonly IndexedDBManager _db;

    public IndexedDbSeeder(HttpClient http, IndexedDBManager db)
    {
        _http = http;
        _db = db;
    }

    public async Task SeedAsync()
    {
        // 1. Check if events store already has data
        var existing = await _db.GetRecords<Event>("events");

        if (existing.Count > 0)
        {
            // Already seeded
            return;
        }

        // 2. Load JSON from wwwroot/data/events.json
        var events = await _http.GetFromJsonAsync<List<Event>>("sample-data/events.json");

        if (events is null || events.Count == 0)
            return;



        foreach (var evt in events)
        {
            var storedEvent = new StoreRecord<Event>
            {
                Storename = "events",
                Data = evt,
            };

            await _db.AddRecord(storedEvent);
        }


        // 3. Load JSON from wwwroot/data/attendees.json
        var attendees = await _http.GetFromJsonAsync<List<AttendeeModel>>("sample-data/attendees.json");

        if (attendees is null || attendees.Count == 0)
            return;

        foreach (var attendee in attendees)
        {
            var storedAttendee = new StoreRecord<AttendeeModel>
            {
                Storename = "attendees",
                Data = attendee,
            };

            await _db.AddRecord(storedAttendee);
        }


        // 4. Load JSON from wwwroot/data/notifications.json
        var notifications = await _http.GetFromJsonAsync<List<Notification>>("sample-data/notifications.json");
        if (notifications is null || notifications.Count == 0)
            return;
        foreach (var notification in notifications)
        {
            var storedNotification = new StoreRecord<Notification>
            {
                Storename = "notifications",
                Data = notification,
            };

            await _db.AddRecord(storedNotification);
        }
    }
}
