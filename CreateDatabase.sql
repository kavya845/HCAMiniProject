-- Database Creation Script for HCAMiniEHR

-- Note: The database is created by EF Core, but here is the script to create the schema and objects manually if needed.
-- CREATE DATABASE HCAMiniProject;
-- GO
-- USE HCAMiniProject;
-- GO

-- Create Schema
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Healthcare')
BEGIN
    EXEC('CREATE SCHEMA [Healthcare]')
END
GO

-- Note: The tables are created by EF Core. If you need to create them manually, use the following:
/*
CREATE TABLE [Healthcare].[Patient] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [DOB] datetime2 NOT NULL,
    [Gender] nvarchar(20) NOT NULL,
    [ContactInfo] nvarchar(200) NULL,
    CONSTRAINT [PK_Patient] PRIMARY KEY ([Id])
);

CREATE TABLE [Healthcare].[Appointment] (
    [Id] int NOT NULL IDENTITY,
    [PatientId] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [Reason] nvarchar(500) NOT NULL,
    [DoctorName] nvarchar(100) NULL,
    CONSTRAINT [PK_Appointment] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Appointment_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Healthcare].[Patient] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Healthcare].[LabOrder] (
    [Id] int NOT NULL IDENTITY,
    [AppointmentId] int NOT NULL,
    [TestName] nvarchar(200) NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    CONSTRAINT [PK_LabOrder] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LabOrder_Appointment_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Healthcare].[Appointment] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Healthcare].[AuditLog] (
    [Id] int NOT NULL IDENTITY,
    [Action] nvarchar(50) NOT NULL,
    [TableName] nvarchar(100) NOT NULL,
    [RecordId] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [Details] nvarchar(1000) NULL,
    CONSTRAINT [PK_AuditLog] PRIMARY KEY ([Id])
);
*/

-- Create Stored Procedure: CreateAppointment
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
END
GO

-- Create Trigger: AuditLog for Appointment Table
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
END
GO

-- Ensure Healthcare schema exists
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Healthcare')
BEGIN
    EXEC('CREATE SCHEMA [Healthcare]');
END
GO

-- Create Doctor table if it does not exist
IF OBJECT_ID('Healthcare.Doctor', 'U') IS NULL
BEGIN
    CREATE TABLE [Healthcare].[Doctor] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [FirstName] NVARCHAR(50) NOT NULL,
        [LastName] NVARCHAR(50) NOT NULL,
        [Specialty] NVARCHAR(100) NULL,
        [ContactInfo] NVARCHAR(200) NULL
    );
    PRINT 'Created Healthcare.Doctor';
END
ELSE
BEGIN
    PRINT 'Healthcare.Doctor already exists';
END
GO

-- Insert dummy doctors
INSERT INTO [Healthcare].[Doctor] (FirstName, LastName, Specialty, ContactInfo)
VALUES
    (N'Emily',   N'Watson',   N'General Practitioner', N'emily.watson@example.com; (555) 010-1001'),
    (N'James',   N'Nguyen',   N'Cardiology',           N'james.nguyen@example.com; (555) 010-1002'),
    (N'Priya',   N'Kumar',    N'Endocrinology',       N'priya.kumar@example.com; (555) 010-1003'),
    (N'Michael', N'Santos',   N'Pediatrics',          N'michael.santos@example.com; (555) 010-1004'),
    (N'Alice',   N'Johnson',  N'Dermatology',         N'alice.johnson@example.com; (555) 010-1005');
GO

-- Verify inserted data
SELECT Id, FirstName, LastName, Specialty, ContactInfo
FROM [Healthcare].[Doctor]
ORDER BY LastName, FirstName;
GO

-- (Optional) If you want some existing appointments to reference these doctors,
-- update Appointment.DoctorId for sample appointment rows.
-- WARNING: change the Appointment Ids on the WHERE clause to ones that exist in your DB.
-- Example: assign doctor with Id = 1 to appointment Id = 10 and so on.

-- Example assignments (edit appointment ids to match your data)
UPDATE [Healthcare].[Appointment]
SET DoctorId = 1
WHERE Id = 10;  -- replace 10 with a real appointment id

UPDATE [Healthcare].[Appointment]
SET DoctorId = 2
WHERE Id = 11;  -- replace 11 with a real appointment id

UPDATE [Healthcare].[Appointment]
SET DoctorId = 3
WHERE Id IN (12, 13);  -- replace with real appointment ids
GO

-- Validate the appointment -> doctor assignments (shows appointment id, date, patient id, doctor id, doctor name)
SELECT a.Id AS AppointmentId,
       a.Date,
       a.PatientId,
       a.DoctorId,
       d.FirstName + ' ' + d.LastName AS DoctorFullName,
       a.DoctorName AS LegacyDoctorName
FROM [Healthcare].[Appointment] a
LEFT JOIN [Healthcare].[Doctor] d ON a.DoctorId = d.Id
ORDER BY a.Date DESC;
GO