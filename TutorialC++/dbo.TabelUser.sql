CREATE TABLE [dbo].[TabelUser] (
    [Id]         INT NOT NULL,
    [Nume]       NVARCHAR (50) NULL,
    [Prenume]    NVARCHAR (50) NULL,
    [Utilizator] NVARCHAR (20) NULL,
    [Parola]     NVARCHAR (20) NULL,
    [Punctaj]    INT           NOT NULL IDENTITY(0, 0),
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

