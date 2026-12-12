using System;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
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
                ExpireTimeSpan = TimeSpan.FromMinutes(5)
            });

            var googleClientId = AppConfigHelper.Get("Authentication:Google:ClientId");
            var googleClientSecret = AppConfigHelper.Get("Authentication:Google:ClientSecret");
            if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
            {
                app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions
                {
                    ClientId = googleClientId,
                    ClientSecret = googleClientSecret,
                    SignInAsAuthenticationType = "ExternalCookie"
                });
            }

            app.MapSignalR();
        }
    }
}
