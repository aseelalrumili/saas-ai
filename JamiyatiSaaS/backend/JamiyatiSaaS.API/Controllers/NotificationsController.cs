using JamiyatiSaaS.Application.DTOs;
using JamiyatiSaaS.Application.Interfaces;
using JamiyatiSaaS.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JamiyatiSaaS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;
    private readonly ITenantProvider _tenantProvider;

    public NotificationsController(INotificationService notificationService, ITenantProvider tenantProvider)
    {
        _notificationService = notificationService;
        _tenantProvider = tenantProvider;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetAll(
        [FromQuery] bool unreadOnly = false, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var result = await _notificationService.GetUserNotificationsAsync(userId, tenantId, unreadOnly, page, pageSize);
        return Ok(result);
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var tenantId = _tenantProvider.GetCurrentTenantId();
        var count = await _notificationService.GetUnreadCountAsync(userId, tenantId);
        return Ok(new { count });
    }

    [HttpPatch("{id}/read")]
    public async Task<ActionResult> MarkAsRead(int id)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        await _notificationService.MarkAsReadAsync(id, userId);
        return NoContent();
    }

    [HttpPatch("read-all")]
    public async Task<ActionResult> MarkAllAsRead()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var tenantId = _tenantProvider.GetCurrentTenantId();
        await _notificationService.MarkAllAsReadAsync(userId, tenantId);
        return NoContent();
    }
}
