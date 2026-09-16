using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddNewExternalRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Declare 
@RoleId uniqueidentifier = '5f0880c9-2efa-41f3-8bc9-e7574d49dc4d',
@UserId uniqueidentifier = newid();

INSERT INTO [SIS].[Roles]
           ([Id]
           ,[Name]
           ,[NormalizedName]
           ,[ConcurrencyStamp])
     VALUES
           (@RoleId
           ,'External'
           ,'EXTERNAL'
           ,NEWID());

INSERT INTO [SIS].[Users]
           ([Id]
           ,[Name]
           ,[LastName]
           ,[UserName]
           ,[NormalizedUserName]
           ,[Email]
           ,[NormalizedEmail]
           ,[EmailConfirmed]
           ,[PasswordHash]
           ,[SecurityStamp]
           ,[ConcurrencyStamp]
           ,[PhoneNumber]
           ,[PhoneNumberConfirmed]
           ,[TwoFactorEnabled]
           ,[LockoutEnd]
           ,[LockoutEnabled]
           ,[AccessFailedCount])
     VALUES
           (@UserId
           ,'Equisoft'
           ,''
           ,'901253015'
           ,'EQUISOFT'
           ,'andres.arias@finanzauto.com.co'
           ,'ANDRES.ARIAS@FINANZAUTO.COM.CO'
           ,1
           ,NULL
           ,NEWID()
           ,newid()
           ,NULL
           ,0
           ,0
           ,NULL
           ,1
           ,0);


INSERT INTO [SIS].[UserRoles]
           ([UserId]
           ,[RoleId])
     VALUES
           (@UserId
           ,@RoleId);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
