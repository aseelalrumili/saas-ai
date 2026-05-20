using AutoMapper;
using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Entities;
using JamiyatiSaaS.Domain.Enums;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JamiyatiSaaS.Application.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(int userId, int tenantId, bool unreadOnly = false, int pageNumber = 1, int pageSize = 20)
    {
        var query = _unitOfWork.Notifications.Query()
            .Where(n => n.TenantId == tenantId && (n.UserId == null || n.UserId == userId) && !n.IsDeleted);

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<NotificationDto>
        {
            Items = items.Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type.ToString(),
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<int> GetUnreadCountAsync(int userId, int tenantId)
    {
        return await _unitOfWork.Notifications.CountAsync(
            n => n.TenantId == tenantId && (n.UserId == null || n.UserId == userId) && !n.IsRead && !n.IsDeleted);
    }

    public async Task MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
        if (notification != null && (notification.UserId == null || notification.UserId == userId))
        {
            notification.IsRead = true;
            await _unitOfWork.SaveChangesAsync();
        }
    }

    public async Task MarkAllAsReadAsync(int userId, int tenantId)
    {
        var notifications = await _unitOfWork.Notifications.FindAsync(
            n => n.TenantId == tenantId && (n.UserId == null || n.UserId == userId) && !n.IsRead && !n.IsDeleted);

        foreach (var n in notifications)
            n.IsRead = true;

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task SendNotificationAsync(int tenantId, int? userId, string title, string message, string type)
    {
        var notification = new Notification
        {
            TenantId = tenantId,
            UserId = userId,
            Title = title,
            Message = message,
            Type = type switch
            {
                "Success" => NotificationType.Success,
                "Warning" => NotificationType.Warning,
                "Error" => NotificationType.Error,
                _ => NotificationType.Info
            },
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.SaveChangesAsync();
    }
}
