IF DB_ID('EmployeeLeaveDb') IS NULL
BEGIN
    CREATE DATABASE EmployeeLeaveDb;
END
GO

USE EmployeeLeaveDb;
GO

IF OBJECT_ID('dbo.EmployeeLeave', 'U') IS NOT NULL DROP TABLE dbo.EmployeeLeave;
IF OBJECT_ID('dbo.Employee', 'U') IS NOT NULL DROP TABLE dbo.Employee;
IF OBJECT_ID('dbo.LeaveType', 'U') IS NOT NULL DROP TABLE dbo.LeaveType;
IF OBJECT_ID('dbo.Qualification', 'U') IS NOT NULL DROP TABLE dbo.Qualification;
GO

CREATE TABLE dbo.Qualification (
    QualificationId INT IDENTITY(1,1) PRIMARY KEY,
    QualificationName NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.LeaveType (
    LeaveTypeId INT IDENTITY(1,1) PRIMARY KEY,
    LeaveTypeName NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.Employee (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeNumber NVARCHAR(20) NOT NULL UNIQUE,
    EmployeeName NVARCHAR(100) NOT NULL UNIQUE,
    BirthDate DATE NOT NULL,
    QualificationId INT NOT NULL,
    CONSTRAINT FK_Employee_Qualification FOREIGN KEY (QualificationId) REFERENCES dbo.Qualification(QualificationId)
);

CREATE TABLE dbo.EmployeeLeave (
    LeaveId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    LeaveTypeId INT NOT NULL,
    StartDate DATE NOT NULL,
    Duration INT NOT NULL,
    CONSTRAINT FK_EmployeeLeave_Employee FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId) ON DELETE CASCADE,
    CONSTRAINT FK_EmployeeLeave_LeaveType FOREIGN KEY (LeaveTypeId) REFERENCES dbo.LeaveType(LeaveTypeId)
);

INSERT INTO dbo.Qualification (QualificationName)
VALUES ('High School'), ('Diploma'), ('Bachelor'), ('Master'), ('PhD');

INSERT INTO dbo.LeaveType (LeaveTypeName)
VALUES ('Annual'), ('Sick'), ('Casual');
GO

CREATE PROCEDURE dbo.usp_GetQualifications
AS
BEGIN
    SET NOCOUNT ON;
    SELECT QualificationId, QualificationName FROM dbo.Qualification ORDER BY QualificationName;
END
GO

CREATE PROCEDURE dbo.usp_GetLeaveTypes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT LeaveTypeId, LeaveTypeName FROM dbo.LeaveType ORDER BY LeaveTypeName;
END
GO

CREATE PROCEDURE dbo.usp_GetEmployeesPaged
    @PageIndex INT,
    @PageSize INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartRow INT = ((@PageIndex - 1) * @PageSize) + 1;
    DECLARE @EndRow INT = @PageIndex * @PageSize;

    WITH EmployeeWithLeave AS
    (
        SELECT
            e.EmployeeId,
            e.EmployeeNumber,
            e.EmployeeName,
            e.BirthDate,
            q.QualificationId,
            q.QualificationName,
            ISNULL(SUM(l.Duration), 0) AS TotalLeaveDays,
            ROW_NUMBER() OVER (ORDER BY e.EmployeeName) AS RowNumber
        FROM dbo.Employee e
        INNER JOIN dbo.Qualification q ON e.QualificationId = q.QualificationId
        LEFT JOIN dbo.EmployeeLeave l ON e.EmployeeId = l.EmployeeId
        GROUP BY e.EmployeeId, e.EmployeeNumber, e.EmployeeName, e.BirthDate, q.QualificationId, q.QualificationName
    )
    SELECT *, (SELECT COUNT(1) FROM dbo.Employee) AS TotalRecords
    FROM EmployeeWithLeave
    WHERE RowNumber BETWEEN @StartRow AND @EndRow;
END
GO

CREATE PROCEDURE dbo.usp_GetEmployeeById
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.EmployeeId,
        e.EmployeeNumber,
        e.EmployeeName,
        e.BirthDate,
        e.QualificationId,
        q.QualificationName,
        ISNULL((SELECT SUM(Duration) FROM dbo.EmployeeLeave WHERE EmployeeId = e.EmployeeId), 0) AS TotalLeaveDays
    FROM dbo.Employee e
    INNER JOIN dbo.Qualification q ON e.QualificationId = q.QualificationId
    WHERE e.EmployeeId = @EmployeeId;
END
GO

CREATE PROCEDURE dbo.usp_CheckEmployeeNumberExists
    @EmployeeNumber NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(1) FROM dbo.Employee WHERE EmployeeNumber = @EmployeeNumber;
END
GO

CREATE PROCEDURE dbo.usp_CheckEmployeeNameExists
    @EmployeeName NVARCHAR(100),
    @ExcludeEmployeeId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(1)
    FROM dbo.Employee
    WHERE EmployeeName = @EmployeeName
      AND (@ExcludeEmployeeId IS NULL OR EmployeeId <> @ExcludeEmployeeId);
END
GO

CREATE PROCEDURE dbo.usp_InsertEmployee
    @EmployeeNumber NVARCHAR(20),
    @EmployeeName NVARCHAR(100),
    @BirthDate DATE,
    @QualificationId INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Employee (EmployeeNumber, EmployeeName, BirthDate, QualificationId)
    VALUES (@EmployeeNumber, @EmployeeName, @BirthDate, @QualificationId);
END
GO

CREATE PROCEDURE dbo.usp_UpdateEmployee
    @EmployeeId INT,
    @EmployeeName NVARCHAR(100),
    @BirthDate DATE,
    @QualificationId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Employee
    SET EmployeeName = @EmployeeName,
        BirthDate = @BirthDate,
        QualificationId = @QualificationId
    WHERE EmployeeId = @EmployeeId;
END
GO

CREATE PROCEDURE dbo.usp_DeleteEmployee
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Employee WHERE EmployeeId = @EmployeeId;
END
GO

CREATE PROCEDURE dbo.usp_GetLeavesByEmployee
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        l.LeaveId,
        l.EmployeeId,
        l.LeaveTypeId,
        l.StartDate,
        l.Duration,
        lt.LeaveTypeName
    FROM dbo.EmployeeLeave l
    INNER JOIN dbo.LeaveType lt ON l.LeaveTypeId = lt.LeaveTypeId
    WHERE l.EmployeeId = @EmployeeId
    ORDER BY l.StartDate;
END
GO

CREATE PROCEDURE dbo.usp_InsertEmployeeLeave
    @EmployeeId INT,
    @LeaveTypeId INT,
    @StartDate DATE,
    @Duration INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.EmployeeLeave (EmployeeId, LeaveTypeId, StartDate, Duration)
    VALUES (@EmployeeId, @LeaveTypeId, @StartDate, @Duration);
END
GO

CREATE PROCEDURE dbo.usp_DeleteEmployeeLeave
    @LeaveId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.EmployeeLeave WHERE LeaveId = @LeaveId;
END
GO

CREATE PROCEDURE dbo.usp_CheckOverlappingLeave
    @EmployeeId INT,
    @LeaveId INT = NULL,
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(1)
    FROM dbo.EmployeeLeave l
    WHERE l.EmployeeId = @EmployeeId
      AND (@LeaveId IS NULL OR l.LeaveId <> @LeaveId)
      AND l.StartDate <= @EndDate
      AND DATEADD(DAY, l.Duration - 1, l.StartDate) >= @StartDate;
END
GO

CREATE PROCEDURE dbo.usp_GetTotalLeaveDaysByTypeAndYear
    @EmployeeId INT,
    @Year INT,
    @ExcludeLeaveId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ISNULL(SUM(Duration), 0)
    FROM dbo.EmployeeLeave
    WHERE EmployeeId = @EmployeeId
      AND YEAR(StartDate) = @Year
      AND (@ExcludeLeaveId IS NULL OR LeaveId <> @ExcludeLeaveId);
END
GO

CREATE PROCEDURE dbo.usp_UpdateEmployeeLeave
    @LeaveId INT,
    @LeaveTypeId INT,
    @StartDate DATE,
    @Duration INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.EmployeeLeave
    SET LeaveTypeId = @LeaveTypeId,
        StartDate = @StartDate,
        Duration = @Duration
    WHERE LeaveId = @LeaveId;
END
GO
