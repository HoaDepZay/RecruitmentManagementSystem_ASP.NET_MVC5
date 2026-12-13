using System;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Microsoft.Owin.Host.SystemWeb;
using Microsoft.Owin.Infrastructure;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;
using RMS.BLL.Services;

[assembly: OwinStartup(typeof(RMS.Web.Startup))]

namespace RMS.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = "ApplicationCookie",
                LoginPath = new PathString("/Auth/Login"),
                ExpireTimeSpan = TimeSpan.FromDays(7),
                SlidingExpiration = true
            });

            app.SetDefaultSignInAsAuthenticationType("ExternalCookie");
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = "ExternalCookie",
                ExpireTimeSpan = TimeSpan.FromMinutes(5),
                CookieManager = new SameSiteFallbackCookieManager()
            });

            var googleClientId = AppConfigHelper.Get("Authentication:Google:ClientId");
            var googleClientSecret = AppConfigHelper.Get("Authentication:Google:ClientSecret");
            if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
            {
                app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions
                {
                    ClientId = googleClientId,
                    ClientSecret = googleClientSecret,
                    SignInAsAuthenticationType = "ExternalCookie",
                    CookieManager = new SameSiteFallbackCookieManager(),
                    Provider = new GoogleOAuth2AuthenticationProvider
                    {
                        OnAuthenticated = context =>
                        {
                            var picture = context.User?["picture"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(picture))
                            {
                                context.Identity.AddClaim(new System.Security.Claims.Claim("picture", picture));
                            }
                            return System.Threading.Tasks.Task.CompletedTask;
                        }
                    }
                });
            }

            app.MapSignalR();
        }

        private class SameSiteFallbackCookieManager : ICookieManager
        {
            private readonly ICookieManager _inner = new SystemWebChunkingCookieManager();

            public string GetRequestCookie(IOwinContext context, string key)
                => _inner.GetRequestCookie(context, key);

            public void AppendResponseCookie(IOwinContext context, string key, string value, CookieOptions options)
            {
                if (options != null && options.SameSite == Microsoft.Owin.SameSiteMode.None && !context.Request.IsSecure)
                {
                    options.SameSite = Microsoft.Owin.SameSiteMode.Lax;
                    options.Secure = false;
                }
                _inner.AppendResponseCookie(context, key, value, options);
            }

            public void DeleteCookie(IOwinContext context, string key, CookieOptions options)
            {
                if (options != null && options.SameSite == Microsoft.Owin.SameSiteMode.None && !context.Request.IsSecure)
                {
                    options.SameSite = Microsoft.Owin.SameSiteMode.Lax;
                    options.Secure = false;
                }
                _inner.DeleteCookie(context, key, options);
            }
        }
    }
}
