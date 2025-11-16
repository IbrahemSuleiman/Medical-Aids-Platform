namespace Medical_Services.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add : DbMigration
    {
        public override void Up()
        {
           
            CreateTable(
                "dbo.AllADDs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BloodDonationAddid = c.Int(nullable: false),
                        BloodDonationAdd_bloodtype = c.String(),
                        BloodRequestAddid = c.Int(nullable: false),
                        BloodRequestAdd_bloodtype = c.String(),
                        MedicineSupplyAddid = c.Int(nullable: false),
                        MedicineSupplyAdd_name = c.String(),
                        MedicineRequestAddid = c.Int(nullable: false),
                        MedicineRequestAdd_name = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.AllADDs");
        }
    }
}
