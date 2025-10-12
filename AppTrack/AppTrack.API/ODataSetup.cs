using AppTrack.DOMAIN;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;

namespace AppTrack.API
{
    public static class ODataSetup
    {
        private static ODataModelBuilder objBuilder;

        public static IServiceCollection ConfigureServicesOData(this IServiceCollection services)
        {
            objBuilder = new ODataConventionModelBuilder();
            ConfigureEntitySets(objBuilder);

            services.AddControllers().AddOData(
            options => options.Select().Filter().OrderBy().Expand().Count().SetMaxTop(null).AddRouteComponents(
                "odata",
                objBuilder.GetEdmModel()));
            return services;
        }

        private static void ConfigureEntitySets(ODataModelBuilder builder)
        {
            builder.EntitySet<App>("App").EntityType.HasKey(t => t.Id);
            builder.EntitySet<SupportEmail>("SupportEmail").EntityType.HasKey(t => t.Id);
            builder.EntitySet<CostCenter>("CostCenter").EntityType.HasKey(t => t.Id);
            builder.EntitySet<Database>("Database").EntityType.HasKey(t => t.Id);
        }
    }
}
