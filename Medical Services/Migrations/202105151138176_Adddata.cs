namespace Medical_Services.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Adddata : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AllADDs", "Add_Type", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AllADDs", "Add_Type");
        }
    }
}
