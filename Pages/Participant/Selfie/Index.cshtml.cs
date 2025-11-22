using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Runtag.Data.Entities;
using Runtag.Services;

namespace Runtag.Pages.Participant.Selfie;

[Authorize(Roles = "Participant")]
public class IndexModel : PageModel
{
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly IPhotoStorageService _photoStorageService;
	private readonly IAccountService _accountService;
	private readonly ILogger<IndexModel> _logger;

	public IndexModel(
		UserManager<ApplicationUser> userManager,
		IPhotoStorageService photoStorageService,
		IAccountService accountService,
		ILogger<IndexModel> logger)
	{
		_userManager = userManager;
		_photoStorageService = photoStorageService;
		_accountService = accountService;
		_logger = logger;
	}

	public string? SelfiePreviewUrl { get; private set; }

	public bool HasSelfie => !string.IsNullOrWhiteSpace(SelfiePreviewUrl);

	public async Task<IActionResult> OnGetAsync()
	{
		var user = await _userManager.GetUserAsync(User);
		if (user == null)
		{
			return Challenge();
		}

		ViewData["Title"] = "Update selfie";

		if (!string.IsNullOrWhiteSpace(user.SelfieImageUrl))
		{
			try
			{
				SelfiePreviewUrl = await _photoStorageService.GenerateViewUrlAsync(user.SelfieImageUrl);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Unable to generate selfie preview for user {UserId}.", user.Id);
			}
		}

		return Page();
	}

	public class PresignRequest
	{
		public string? FileName { get; set; }
		public string? ContentType { get; set; }
	}

	public class PresignResponse
	{
		public string UploadUrl { get; set; } = string.Empty;
		public string ObjectKey { get; set; } = string.Empty;
	}

	public class CompleteRequest
	{
		public string? ObjectKey { get; set; }
	}

	public async Task<IActionResult> OnPostPresignAsync([FromBody] PresignRequest request)
	{
		var userId = GetUserId();
		if (userId == Guid.Empty)
		{
			return Challenge();
		}

		if (request == null || string.IsNullOrWhiteSpace(request.FileName))
		{
			return BadRequest("File name is required.");
		}

		var contentType = string.IsNullOrWhiteSpace(request.ContentType)
			? "application/octet-stream"
			: request.ContentType;

		var (uploadUrl, objectKey) = await _photoStorageService.GenerateParticipantSelfieUploadUrlAsync(
			userId,
			request.FileName,
			contentType!);

		return new JsonResult(new PresignResponse
		{
			UploadUrl = uploadUrl,
			ObjectKey = objectKey
		});
	}

	public async Task<IActionResult> OnPostCompleteAsync([FromBody] CompleteRequest request)
	{
		var userId = GetUserId();
		if (userId == Guid.Empty)
		{
			return Challenge();
		}

		if (request == null || string.IsNullOrWhiteSpace(request.ObjectKey))
		{
			return BadRequest("Object key is required.");
		}

		var result = await _accountService.UpdateSelfieAsync(userId, request.ObjectKey);
		if (!result.Succeeded)
		{
			return BadRequest(result.Error ?? "Failed to save selfie.");
		}

		var previewUrl = await _photoStorageService.GenerateViewUrlAsync(request.ObjectKey);

		return new JsonResult(new
		{
			previewUrl
		});
	}

	private Guid GetUserId()
	{
		var id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
		return Guid.TryParse(id, out var guid) ? guid : Guid.Empty;
	}
}

