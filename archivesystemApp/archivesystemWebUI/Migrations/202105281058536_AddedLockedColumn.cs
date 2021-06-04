namespace archivesystemWebUI.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddedLockedColumn : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Files", "IsLocked", c => c.Boolean(nullable: true));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Files", "IsLocked");
        }
    }
}
