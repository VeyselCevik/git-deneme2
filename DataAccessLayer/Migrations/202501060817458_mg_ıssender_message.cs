namespace DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mg_ıssender_message : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Messages", "IsSender", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Messages", "IsSender");
        }
    }
}
