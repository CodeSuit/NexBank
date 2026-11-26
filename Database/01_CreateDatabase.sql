-- ============================================================
-- NexBank - Complete Enterprise Banking Management System
-- Script 01: Create Database
-- Target: Microsoft SQL Server 2016+ (compatible with .NET Framework 4.8.1)
-- Mode: Simulated banking for learning / demonstration / testing
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'NexBank')
BEGIN
    ALTER DATABASE NexBank SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NexBank;
END
GO

CREATE DATABASE NexBank
ON PRIMARY 
(
    NAME = N'NexBank_Data',
    FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\NexBank.mdf',
    SIZE = 200MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 50MB
)
LOG ON 
(
    NAME = N'NexBank_Log',
    FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\NexBank_log.ldf',
    SIZE = 50MB,
    MAXSIZE = 2GB,
    FILEGROWTH = 25MB
);
GO

ALTER DATABASE NexBank SET RECOVERY FULL;
ALTER DATABASE NexBank SET ANSI_NULL_DEFAULT ON;
ALTER DATABASE NexBank SET ANSI_NULLS ON;
ALTER DATABASE NexBank SET ANSI_PADDING ON;
ALTER DATABASE NexBank SET ANSI_WARNINGS ON;
ALTER DATABASE NexBank SET ARITHABORT ON;
ALTER DATABASE NexBank SET CONCAT_NULL_YIELDS_NULL ON;
ALTER DATABASE NexBank SET QUOTED_IDENTIFIER ON;
ALTER DATABASE NexBank SET NUMERIC_ROUNDABORT OFF;
GO

USE NexBank;
GO

PRINT 'Database NexBank created successfully.';
GO
