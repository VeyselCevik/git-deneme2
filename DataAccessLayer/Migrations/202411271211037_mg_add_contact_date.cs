namespace DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mg_add_contact_date : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Contacts", "ConteactDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Contacts", "ConteactDate");
        }
    }
}
