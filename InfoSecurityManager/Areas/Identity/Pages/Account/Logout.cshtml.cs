// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using InfoSecurityManager.Data;
using InfoSecurityManager.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InfoSecurityManager.Areas.Identity.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<LogoutModel> _logger;
    private readonly AuditService _auditService;

    public LogoutModel(SignInManager<ApplicationUser> signInManager, ILogger<LogoutModel> logger, AuditService auditService)
    {
        _signInManager = signInManager;
        _logger = logger;
        _auditService = auditService;
    }

    public async Task<IActionResult> OnPost(string? returnUrl = null)
    {
        var userName = User.Identity?.Name ?? "Невідомий користувач";

        await _signInManager.SignOutAsync();

        _logger.LogInformation("User logged out.");
        
        await _auditService.LogAsync("Вихід із системи", $"Користувач {userName} завершив сеанс.", userName);

        if (returnUrl != null)
        {
            return LocalRedirect(returnUrl);
        }
        else
        {
            // This needs to be a redirect so that the browser performs a new
            // request and the identity for the user gets updated.
            return RedirectToPage();
        }
    }
}
