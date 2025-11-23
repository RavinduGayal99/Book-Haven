namespace BookHaven.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PlainTextPasswordUpdate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Books",
                c => new
                    {
                        BookID = c.Int(nullable: false, identity: true),
                        ISBN = c.String(),
                        Title = c.String(),
                        Author = c.String(),
                        Genre = c.String(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        StockQuantity = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.BookID);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        CustomerID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        ContactInfo = c.String(),
                    })
                .PrimaryKey(t => t.CustomerID);
            
            CreateTable(
                "dbo.Discounts",
                c => new
                    {
                        DiscountID = c.Int(nullable: false, identity: true),
                        DiscountName = c.String(),
                        Percentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.DiscountID);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        RoleID = c.Int(nullable: false, identity: true),
                        RoleName = c.String(),
                    })
                .PrimaryKey(t => t.RoleID);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserID = c.Int(nullable: false, identity: true),
                        Username = c.String(),
                        Password = c.String(),
                        RoleID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.UserID)
                .ForeignKey("dbo.Roles", t => t.RoleID, cascadeDelete: true)
                .Index(t => t.RoleID);
            
            CreateTable(
                "dbo.SaleItems",
                c => new
                    {
                        SaleItemID = c.Int(nullable: false, identity: true),
                        Quantity = c.Int(nullable: false),
                        PriceAtTimeOfSale = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SaleID = c.Int(nullable: false),
                        BookID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.SaleItemID)
                .ForeignKey("dbo.Books", t => t.BookID, cascadeDelete: true)
                .ForeignKey("dbo.Sales", t => t.SaleID, cascadeDelete: true)
                .Index(t => t.SaleID)
                .Index(t => t.BookID);
            
            CreateTable(
                "dbo.Sales",
                c => new
                    {
                        SaleID = c.Int(nullable: false, identity: true),
                        SaleDate = c.DateTime(nullable: false),
                        SubTotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinalTotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CustomerID = c.Int(),
                        DiscountID = c.Int(),
                    })
                .PrimaryKey(t => t.SaleID)
                .ForeignKey("dbo.Customers", t => t.CustomerID)
                .ForeignKey("dbo.Discounts", t => t.DiscountID)
                .Index(t => t.CustomerID)
                .Index(t => t.DiscountID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SaleItems", "SaleID", "dbo.Sales");
            DropForeignKey("dbo.Sales", "DiscountID", "dbo.Discounts");
            DropForeignKey("dbo.Sales", "CustomerID", "dbo.Customers");
            DropForeignKey("dbo.SaleItems", "BookID", "dbo.Books");
            DropForeignKey("dbo.Users", "RoleID", "dbo.Roles");
            DropIndex("dbo.Sales", new[] { "DiscountID" });
            DropIndex("dbo.Sales", new[] { "CustomerID" });
            DropIndex("dbo.SaleItems", new[] { "BookID" });
            DropIndex("dbo.SaleItems", new[] { "SaleID" });
            DropIndex("dbo.Users", new[] { "RoleID" });
            DropTable("dbo.Sales");
            DropTable("dbo.SaleItems");
            DropTable("dbo.Users");
            DropTable("dbo.Roles");
            DropTable("dbo.Discounts");
            DropTable("dbo.Customers");
            DropTable("dbo.Books");
        }
    }
}
