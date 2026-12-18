using Gaois.Altcha;
using Microsoft.AspNetCore.Mvc;

namespace TearmaWeb.Controllers;

[Route("altcha")]
public class AltchaController(AltchaService altchaService) : Controller
{
    private static bool IsSuper(HttpRequest request)
    {
        return request.Host.Host == "super.tearma.ie";
    }

    [HttpGet("verify")]
    public IActionResult Verify(string returnUrl)
    {
        var challenge = altchaService.Generate();

        ViewData["NoFooterAltcha"] = true;
        ViewData["PageTitle"] = "Fíorú slándála · Security verification";
        ViewData["IsSuper"] = IsSuper(Request);

        return View(new AltchaPageModel("ga", returnUrl, challenge));
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyPost(string uilang , string altcha, string returnUrl)
    {
        ViewData["NoFooterAltcha"] = true;
        ViewData["PageTitle"] = "Fíorú slándála · Security verification";
        ViewData["IsSuper"] = IsSuper(Request);

        if (string.IsNullOrWhiteSpace(altcha))
        {
            var challenge = altchaService.Generate();
            ModelState.AddModelError("", "Theip ar an bhfíorú. · Verification failed.");
            return View("Verify", new AltchaPageModel(uilang, returnUrl, challenge));
        }

        try
        {
            var result = await altchaService.Validate(altcha, HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                var challenge = altchaService.Generate();
                ModelState.AddModelError("", "Theip ar an bhfíorú. · Verification failed.");
                return View("Verify", new AltchaPageModel(uilang, returnUrl, challenge));
            }

            altchaService.IssueTrustCookie(HttpContext);

            return RedirectToAction("Verified", new { uilang, returnUrl });
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            return new EmptyResult();
        }
    }

    [HttpGet("verified")]
    public IActionResult Verified(string returnUrl)
    {
        ViewData["NoFooterAltcha"] = true;
        ViewData["PageTitle"] = "Fíorú críochnaithe · Verification complete";
        ViewData["IsSuper"] = IsSuper(Request);

        return View(new AltchaPageModel("ga", returnUrl));
    }
}