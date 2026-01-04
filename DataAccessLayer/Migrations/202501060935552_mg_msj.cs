namespace DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mg_msj : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Contacts", "draftsstatus", c => c.Boolean(nullable: false));
            AddColumn("dbo.Messages", "draftsstatus", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Messages", "draftsstatus");
            DropColumn("dbo.Contacts", "draftsstatus");
        }
    }
}
