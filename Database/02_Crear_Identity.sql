

USE CASO_PRACTICO_MEDICO;
GO


CREATE TABLE dbo.AspNetRoles
(
    Id               NVARCHAR(450) NOT NULL,
    Name             NVARCHAR(256) NULL,
    NormalizedName   NVARCHAR(256) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetRoles PRIMARY KEY (Id)
);
GO

CREATE UNIQUE INDEX RoleNameIndex
    ON dbo.AspNetRoles (NormalizedName)
    WHERE NormalizedName IS NOT NULL;
GO

CREATE TABLE dbo.AspNetUsers
(
    Id                   NVARCHAR(450)      NOT NULL,
    UserName             NVARCHAR(256)      NULL,
    NormalizedUserName   NVARCHAR(256)      NULL,
    Email                NVARCHAR(256)      NULL,
    NormalizedEmail      NVARCHAR(256)      NULL,
    EmailConfirmed       BIT                NOT NULL,
    PasswordHash         NVARCHAR(MAX)      NULL,
    SecurityStamp        NVARCHAR(MAX)      NULL,
    ConcurrencyStamp     NVARCHAR(MAX)      NULL,
    PhoneNumber          NVARCHAR(MAX)      NULL,
    PhoneNumberConfirmed BIT                NOT NULL,
    TwoFactorEnabled     BIT                NOT NULL,
    LockoutEnd           DATETIMEOFFSET(7)  NULL,
    LockoutEnabled       BIT                NOT NULL,
    AccessFailedCount    INT                NOT NULL,
    CONSTRAINT PK_AspNetUsers PRIMARY KEY (Id)
);
GO

CREATE INDEX EmailIndex ON dbo.AspNetUsers (NormalizedEmail);
GO

CREATE UNIQUE INDEX UserNameIndex
    ON dbo.AspNetUsers (NormalizedUserName)
    WHERE NormalizedUserName IS NOT NULL;
GO

CREATE TABLE dbo.AspNetRoleClaims
(
    Id         INT IDENTITY(1,1) NOT NULL,
    RoleId     NVARCHAR(450)     NOT NULL,
    ClaimType  NVARCHAR(MAX)     NULL,
    ClaimValue NVARCHAR(MAX)     NULL,
    CONSTRAINT PK_AspNetRoleClaims PRIMARY KEY (Id),
    CONSTRAINT FK_AspNetRoleClaims_AspNetRoles_RoleId
        FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetRoleClaims_RoleId ON dbo.AspNetRoleClaims (RoleId);
GO

CREATE TABLE dbo.AspNetUserClaims
(
    Id         INT IDENTITY(1,1) NOT NULL,
    UserId     NVARCHAR(450)     NOT NULL,
    ClaimType  NVARCHAR(MAX)     NULL,
    ClaimValue NVARCHAR(MAX)     NULL,
    CONSTRAINT PK_AspNetUserClaims PRIMARY KEY (Id),
    CONSTRAINT FK_AspNetUserClaims_AspNetUsers_UserId
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetUserClaims_UserId ON dbo.AspNetUserClaims (UserId);
GO

CREATE TABLE dbo.AspNetUserLogins
(
    LoginProvider       NVARCHAR(450) NOT NULL,
    ProviderKey         NVARCHAR(450) NOT NULL,
    ProviderDisplayName NVARCHAR(MAX) NULL,
    UserId              NVARCHAR(450) NOT NULL,
    CONSTRAINT PK_AspNetUserLogins PRIMARY KEY (LoginProvider, ProviderKey),
    CONSTRAINT FK_AspNetUserLogins_AspNetUsers_UserId
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetUserLogins_UserId ON dbo.AspNetUserLogins (UserId);
GO

CREATE TABLE dbo.AspNetUserRoles
(
    UserId NVARCHAR(450) NOT NULL,
    RoleId NVARCHAR(450) NOT NULL,
    CONSTRAINT PK_AspNetUserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_AspNetUserRoles_AspNetUsers_UserId
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE,
    CONSTRAINT FK_AspNetUserRoles_AspNetRoles_RoleId
        FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_AspNetUserRoles_RoleId ON dbo.AspNetUserRoles (RoleId);
GO

CREATE TABLE dbo.AspNetUserTokens
(
    UserId        NVARCHAR(450) NOT NULL,
    LoginProvider NVARCHAR(450) NOT NULL,
    Name          NVARCHAR(450) NOT NULL,
    Value         NVARCHAR(MAX) NULL,
    CONSTRAINT PK_AspNetUserTokens PRIMARY KEY (UserId, LoginProvider, Name),
    CONSTRAINT FK_AspNetUserTokens_AspNetUsers_UserId
        FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers (Id) ON DELETE CASCADE
);
GO

-------------------------------------------------------------------
-- 2) Relacion de cada cita con el usuario que la creo
-------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID(N'dbo.CITAS') AND name = N'UsuarioId')
BEGIN
    ALTER TABLE dbo.CITAS ADD UsuarioId NVARCHAR(450) NULL;
END
GO

PRINT 'Script 02 (Identity) ejecutado correctamente.';
GO
