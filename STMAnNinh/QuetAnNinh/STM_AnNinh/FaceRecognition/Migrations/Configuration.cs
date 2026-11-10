namespace STM_AnNinh.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<STM_AnNinh.ModelAIAnNinh>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "STM_AnNinh.ModelAIAnNinh";
        }

        protected override void Seed(STM_AnNinh.ModelAIAnNinh context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
