

using EventEase.Models;
using EventEase.Services;
using System.Net.Http.Json;

class NotificationStoreServiceJSONAsync : INotificationStoreService
{
    private readonly HttpClient _http;

    public NotificationStoreServiceJSONAsync(HttpClient http)
    {
        _http = http;
    }

    public event Action<Notification> OnNotificationAdded;
    public event Action<Notification> OnNotificationRead;

    public Task AddNotificationAsync(Notification notification)
    {
        throw new NotImplementedException();
    }

    public Task DeleteNotificationAsync(int notificationId)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Notification>> GetAllNotificationsAsync()
    {
        var notifications = await _http.GetFromJsonAsync<List<Notification>>("sample-data/notifications.json");
        return notifications ?? new List<Notification>();
    }

    public Task<List<Notification>> GetNotificationsForEventAsync(int eventId)
    {
        throw new NotImplementedException();
    }

    public Task MarkAsReadAsync(int notificationId)
    {
        throw new NotImplementedException();
    }
}