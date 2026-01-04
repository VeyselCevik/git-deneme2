namespace DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class den : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Contacts", "ReceverMail", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Contacts", "ReceverMail");
        }
    }
}
