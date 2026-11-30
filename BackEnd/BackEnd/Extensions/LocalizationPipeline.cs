namespace BackEnd.Extensions
{
    public class LocalizationPipeline
    {
        public void Configure(IApplicationBuilder app,RequestLocalizationOptions localizationOptions)
        {
            app.UseRequestLocalization(localizationOptions);
        }
    }
}
