namespace Medical_Services.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class applyformedicinesupply1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ApplyForMedicineSupplies",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Message = c.String(),
                        ApplyDate = c.DateTime(nullable: false),
                        AddID = c.Int(nullable: false),
                        UserId = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ApplyForMedicineSupplies");
        }
    }
}
