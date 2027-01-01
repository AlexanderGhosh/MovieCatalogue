IF DB_ID('MovieCatalogue') IS NULL CREATE DATABASE MovieCatalogue;
GO
IF SUSER_ID('movieapp') IS NULL
    CREATE LOGIN movieapp WITH PASSWORD = '$(MSSQL_SA_PASSWORD)';
GO
USE MovieCatalogue;
IF USER_ID('movieapp') IS NULL CREATE USER movieapp FOR LOGIN movieapp;
ALTER ROLE db_owner ADD MEMBER movieapp;
GO