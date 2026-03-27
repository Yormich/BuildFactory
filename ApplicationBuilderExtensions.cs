namespace BuildFactory
{
    public static class ApplicationBuilderExtensions
    {
        public static void ConfigureMiddlewares(this IApplicationBuilder app)
        {
            app.UseSession();

            app.UseMiddleware<AuthenticationRequestMiddleware>();
            //app.UseFileServer();

            //enable secured http redirection and file extraction from wwwroot
            app.UseHttpsRedirection();

            app.UseStaticFiles();
            //use routing middleware
            app.UseRouting();

            //middleware for modules and login
            app.UseAuthentication();
            app.UseAuthorization();

        }
    }
}
