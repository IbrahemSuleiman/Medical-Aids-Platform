namespace Medical_Services.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Reinit : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        UserType = c.String(),
                        LastName = c.String(),
                        MiddleName = c.String(),
                        DOB = c.DateTime(nullable: false),
                        Weight = c.Int(nullable: false),
                        Address = c.String(),
                        Mobile = c.String(),
                        NationalId = c.String(),
                        SocialStatus = c.String(),
                        ImagePath = c.String(),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                        Discriminator = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.BloodDonations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        BloodTypeCategoryId = c.Int(nullable: false),
                        BloodGroup = c.String(),
                        Rhesus = c.String(),
                        Hemoglobin = c.String(),
                        HealhState = c.String(),
                        ContagiousDisease = c.Boolean(nullable: false),
                        Message = c.String(),
                        DonateDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CategoryBloodTypes", t => t.BloodTypeCategoryId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.BloodTypeCategoryId);
            
            CreateTable(
                "dbo.CategoryBloodTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CategoryName = c.String(),
                        CategoryDescription = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.BloodTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BloodGroup = c.String(),
                        Rhesus = c.String(),
                        UserId = c.String(maxLength: 128),
                        BloodTypeCategoryId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CategoryBloodTypes", t => t.BloodTypeCategoryId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.BloodTypeCategoryId);
            
            CreateTable(
                "dbo.BloodRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        BloodTypeCategoryId = c.Int(nullable: false),
                        BloodGroup = c.String(),
                        Rhesus = c.String(),
                        Amount = c.Int(nullable: false),
                        Note = c.String(),
                        RequestDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CategoryBloodTypes", t => t.BloodTypeCategoryId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.BloodTypeCategoryId);
            
            CreateTable(
                "dbo.CategoryMedicines",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CategoryName = c.String(),
                        CategoryDescription = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Medicines",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Uses = c.String(),
                        Therapy = c.String(),
                        Type = c.String(),
                        SideEffects = c.String(),
                        Notes = c.String(),
                        MedicineCategoryId = c.Int(nullable: false),
                        UserId = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CategoryMedicines", t => t.MedicineCategoryId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.MedicineCategoryId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.MedicineRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        MedicineName = c.String(),
                        Quantity = c.Int(nullable: false),
                        Note = c.String(),
                        RequestDate = c.DateTime(nullable: false),
                        MedicineCategoryId = c.Int(nullable: false),
                        medicine_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Medicines", t => t.medicine_Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.medicine_Id);
            
            CreateTable(
                "dbo.MedicineSupplies",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        MedicineName = c.String(),
                        Quantity = c.Int(nullable: false),
                        Price = c.Int(nullable: false),
                        Note = c.String(),
                        AnnounceDate = c.DateTime(nullable: false),
                        MedicineCategoryId = c.Int(nullable: false),
                        medicine_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Medicines", t => t.medicine_Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.medicine_Id);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.MedicineSupplies", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.MedicineSupplies", "medicine_Id", "dbo.Medicines");
            DropForeignKey("dbo.MedicineRequests", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.MedicineRequests", "medicine_Id", "dbo.Medicines");
            DropForeignKey("dbo.Medicines", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Medicines", "MedicineCategoryId", "dbo.CategoryMedicines");
            DropForeignKey("dbo.BloodRequests", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.BloodRequests", "BloodTypeCategoryId", "dbo.CategoryBloodTypes");
            DropForeignKey("dbo.BloodDonations", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.BloodDonations", "BloodTypeCategoryId", "dbo.CategoryBloodTypes");
            DropForeignKey("dbo.BloodTypes", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.BloodTypes", "BloodTypeCategoryId", "dbo.CategoryBloodTypes");
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.MedicineSupplies", new[] { "medicine_Id" });
            DropIndex("dbo.MedicineSupplies", new[] { "UserId" });
            DropIndex("dbo.MedicineRequests", new[] { "medicine_Id" });
            DropIndex("dbo.MedicineRequests", new[] { "UserId" });
            DropIndex("dbo.Medicines", new[] { "UserId" });
            DropIndex("dbo.Medicines", new[] { "MedicineCategoryId" });
            DropIndex("dbo.BloodRequests", new[] { "BloodTypeCategoryId" });
            DropIndex("dbo.BloodRequests", new[] { "UserId" });
            DropIndex("dbo.BloodTypes", new[] { "BloodTypeCategoryId" });
            DropIndex("dbo.BloodTypes", new[] { "UserId" });
            DropIndex("dbo.BloodDonations", new[] { "BloodTypeCategoryId" });
            DropIndex("dbo.BloodDonations", new[] { "UserId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.MedicineSupplies");
            DropTable("dbo.MedicineRequests");
            DropTable("dbo.Medicines");
            DropTable("dbo.CategoryMedicines");
            DropTable("dbo.BloodRequests");
            DropTable("dbo.BloodTypes");
            DropTable("dbo.CategoryBloodTypes");
            DropTable("dbo.BloodDonations");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
        }
    }
}
