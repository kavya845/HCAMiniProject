using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HCAMiniEHR.Migrations
{
    public partial class AddSQLObjects : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sp = @"
CREATE OR ALTER PROCEDURE [Healthcare].[sp_CreateAppointment]
    @PatientId int,
    @Date datetime2,
    @Reason nvarchar(500),
    @DoctorId int = NULL,
    @DoctorName nvarchar(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [Healthcare].[Appointment] ([PatientId], [Date], [Reason], [DoctorId], [DoctorName])
    VALUES (@PatientId, @Date, @Reason, @DoctorId, @DoctorName);
    
    SELECT CAST(SCOPE_IDENTITY() as int);
END";

            var trigger = @"
CREATE OR ALTER TRIGGER [Healthcare].[trg_AuditAppointment]
ON [Healthcare].[Appointment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Handle Inserts
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO [Healthcare].[AuditLog] ([Action], [TableName], [RecordId], [Date], [Details])
        SELECT 'INSERT', 'Appointment', i.Id, GETDATE(), 'Created Appointment for PatientId: ' + CAST(i.PatientId AS NVARCHAR(50))
        FROM inserted i;
    END

    -- Handle Updates
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO [Healthcare].[AuditLog] ([Action], [TableName], [RecordId], [Date], [Details])
        SELECT 'UPDATE', 'Appointment', i.Id, GETDATE(), 'Updated Appointment for PatientId: ' + CAST(i.PatientId AS NVARCHAR(50))
        FROM inserted i;
    END

    -- Handle Deletes
    IF EXISTS (SELECT * FROM deleted) AND NOT EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO [Healthcare].[AuditLog] ([Action], [TableName], [RecordId], [Date], [Details])
        SELECT 'DELETE', 'Appointment', d.Id, GETDATE(), 'Deleted Appointment Id: ' + CAST(d.Id AS NVARCHAR(50))
        FROM deleted d;
    END
END";

            migrationBuilder.Sql(sp);
            migrationBuilder.Sql(trigger);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE [Healthcare].[sp_CreateAppointment]");
            migrationBuilder.Sql("DROP TRIGGER [Healthcare].[trg_AuditAppointment]");
        }
    }
}
