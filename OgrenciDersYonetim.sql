IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Kullanicilar] (
    [Id] int NOT NULL IDENTITY,
    [AdSoyad] nvarchar(100) NOT NULL,
    [UserName] nvarchar(50) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [PasswordHash] nvarchar(500) NOT NULL,
    [OlusturmaTarihi] datetime2 NOT NULL,
    CONSTRAINT [PK_Kullanicilar] PRIMARY KEY ([Id])
);

CREATE TABLE [Dersler] (
    [Id] int NOT NULL IDENTITY,
    [DersKodu] nvarchar(20) NOT NULL,
    [DersAdi] nvarchar(100) NOT NULL,
    [Kredi] int NOT NULL,
    [Aciklama] nvarchar(500) NULL,
    [KullaniciId] int NOT NULL,
    CONSTRAINT [PK_Dersler] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Dersler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Ogrenciler] (
    [Id] int NOT NULL IDENTITY,
    [Ad] nvarchar(50) NOT NULL,
    [Soyad] nvarchar(50) NOT NULL,
    [Numara] nvarchar(20) NOT NULL,
    [Bolum] nvarchar(100) NOT NULL,
    [Sinif] int NOT NULL,
    [KullaniciId] int NOT NULL,
    CONSTRAINT [PK_Ogrenciler] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Ogrenciler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OgrenciDersler] (
    [OgrenciId] int NOT NULL,
    [DersId] int NOT NULL,
    [KayitTarihi] datetime2 NOT NULL,
    CONSTRAINT [PK_OgrenciDersler] PRIMARY KEY ([OgrenciId], [DersId]),
    CONSTRAINT [FK_OgrenciDersler_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OgrenciDersler_Ogrenciler_OgrenciId] FOREIGN KEY ([OgrenciId]) REFERENCES [Ogrenciler] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_Dersler_KullaniciId_DersKodu] ON [Dersler] ([KullaniciId], [DersKodu]);

CREATE UNIQUE INDEX [IX_Kullanicilar_Email] ON [Kullanicilar] ([Email]);

CREATE UNIQUE INDEX [IX_Kullanicilar_UserName] ON [Kullanicilar] ([UserName]);

CREATE INDEX [IX_OgrenciDersler_DersId] ON [OgrenciDersler] ([DersId]);

CREATE UNIQUE INDEX [IX_Ogrenciler_KullaniciId_Numara] ON [Ogrenciler] ([KullaniciId], [Numara]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260404113204_InitialCreate', N'9.0.9');

ALTER TABLE [Kullanicilar] ADD [Rol] nvarchar(20) NOT NULL DEFAULT N'Admin';

CREATE TABLE [Ogretmenler] (
    [Id] int NOT NULL IDENTITY,
    [Ad] nvarchar(50) NOT NULL,
    [Soyad] nvarchar(50) NOT NULL,
    [SicilNo] nvarchar(20) NOT NULL,
    [Brans] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Telefon] nvarchar(20) NULL,
    [KullaniciId] int NOT NULL,
    CONSTRAINT [PK_Ogretmenler] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Ogretmenler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [OgretmenDersler] (
    [OgretmenId] int NOT NULL,
    [DersId] int NOT NULL,
    [AtamaTarihi] datetime2 NOT NULL,
    CONSTRAINT [PK_OgretmenDersler] PRIMARY KEY ([OgretmenId], [DersId]),
    CONSTRAINT [FK_OgretmenDersler_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OgretmenDersler_Ogretmenler_OgretmenId] FOREIGN KEY ([OgretmenId]) REFERENCES [Ogretmenler] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_OgretmenDersler_DersId] ON [OgretmenDersler] ([DersId]);

CREATE UNIQUE INDEX [IX_Ogretmenler_KullaniciId_Email] ON [Ogretmenler] ([KullaniciId], [Email]);

CREATE UNIQUE INDEX [IX_Ogretmenler_KullaniciId_SicilNo] ON [Ogretmenler] ([KullaniciId], [SicilNo]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260405090941_AddOgretmenModule', N'9.0.9');

CREATE TABLE [Notlar] (
    [Id] int NOT NULL IDENTITY,
    [OgrenciId] int NOT NULL,
    [DersId] int NOT NULL,
    [KullaniciId] int NOT NULL,
    [Vize] float NOT NULL,
    [Final] float NOT NULL,
    [Ortalama] float NOT NULL,
    [HarfNotu] nvarchar(5) NOT NULL,
    [GectiMi] bit NOT NULL,
    [OlusturmaTarihi] datetime2 NOT NULL,
    [GuncellenmeTarihi] datetime2 NULL,
    [Aciklama] nvarchar(300) NULL,
    CONSTRAINT [PK_Notlar] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notlar_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Notlar_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Notlar_Ogrenciler_OgrenciId] FOREIGN KEY ([OgrenciId]) REFERENCES [Ogrenciler] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Notlar_DersId] ON [Notlar] ([DersId]);

CREATE UNIQUE INDEX [IX_Notlar_KullaniciId_OgrenciId_DersId] ON [Notlar] ([KullaniciId], [OgrenciId], [DersId]);

CREATE INDEX [IX_Notlar_OgrenciId] ON [Notlar] ([OgrenciId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260405110649_AddNotModule', N'9.0.9');

ALTER TABLE [Kullanicilar] ADD [AktifMi] bit NOT NULL DEFAULT CAST(1 AS bit);

ALTER TABLE [Kullanicilar] ADD [BagliOgrenciId] int NULL;

ALTER TABLE [Kullanicilar] ADD [BagliOgretmenId] int NULL;

CREATE UNIQUE INDEX [IX_Kullanicilar_BagliOgrenciId] ON [Kullanicilar] ([BagliOgrenciId]) WHERE [BagliOgrenciId] IS NOT NULL;

CREATE UNIQUE INDEX [IX_Kullanicilar_BagliOgretmenId] ON [Kullanicilar] ([BagliOgretmenId]) WHERE [BagliOgretmenId] IS NOT NULL;

ALTER TABLE [Kullanicilar] ADD CONSTRAINT [FK_Kullanicilar_Ogrenciler_BagliOgrenciId] FOREIGN KEY ([BagliOgrenciId]) REFERENCES [Ogrenciler] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Kullanicilar] ADD CONSTRAINT [FK_Kullanicilar_Ogretmenler_BagliOgretmenId] FOREIGN KEY ([BagliOgretmenId]) REFERENCES [Ogretmenler] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260405113444_AddLinkedAccountRoleModel', N'9.0.9');

ALTER TABLE [Ogretmenler] ADD [ProfilFotografUrl] nvarchar(500) NULL;

ALTER TABLE [Ogrenciler] ADD [ProfilFotografUrl] nvarchar(500) NULL;

CREATE TABLE [Devamsizliklar] (
    [Id] int NOT NULL IDENTITY,
    [OgrenciId] int NOT NULL,
    [DersId] int NOT NULL,
    [KullaniciId] int NOT NULL,
    [Tarih] datetime2 NOT NULL,
    [KatildiMi] bit NOT NULL,
    [Aciklama] nvarchar(300) NULL,
    CONSTRAINT [PK_Devamsizliklar] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Devamsizliklar_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Devamsizliklar_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Devamsizliklar_Ogrenciler_OgrenciId] FOREIGN KEY ([OgrenciId]) REFERENCES [Ogrenciler] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Devamsizliklar_DersId] ON [Devamsizliklar] ([DersId]);

CREATE UNIQUE INDEX [IX_Devamsizliklar_KullaniciId_OgrenciId_DersId_Tarih] ON [Devamsizliklar] ([KullaniciId], [OgrenciId], [DersId], [Tarih]);

CREATE INDEX [IX_Devamsizliklar_OgrenciId] ON [Devamsizliklar] ([OgrenciId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260405120352_AddAttendanceAndPhotos', N'9.0.9');

ALTER TABLE [Devamsizliklar] DROP CONSTRAINT [FK_Devamsizliklar_Dersler_DersId];

ALTER TABLE [Notlar] DROP CONSTRAINT [FK_Notlar_Dersler_DersId];

ALTER TABLE [OgrenciDersler] DROP CONSTRAINT [FK_OgrenciDersler_Dersler_DersId];

EXEC sp_rename N'[OgrenciDersler].[DersId]', N'DersAcilimiId', 'COLUMN';

EXEC sp_rename N'[OgrenciDersler].[IX_OgrenciDersler_DersId]', N'IX_OgrenciDersler_DersAcilimiId', 'INDEX';

EXEC sp_rename N'[Notlar].[DersId]', N'DersAcilimiId', 'COLUMN';

EXEC sp_rename N'[Notlar].[IX_Notlar_KullaniciId_OgrenciId_DersId]', N'IX_Notlar_KullaniciId_OgrenciId_DersAcilimiId', 'INDEX';

EXEC sp_rename N'[Notlar].[IX_Notlar_DersId]', N'IX_Notlar_DersAcilimiId', 'INDEX';

EXEC sp_rename N'[Devamsizliklar].[DersId]', N'DersAcilimiId', 'COLUMN';

EXEC sp_rename N'[Devamsizliklar].[IX_Devamsizliklar_KullaniciId_OgrenciId_DersId_Tarih]', N'IX_Devamsizliklar_KullaniciId_OgrenciId_DersAcilimiId_Tarih', 'INDEX';

EXEC sp_rename N'[Devamsizliklar].[IX_Devamsizliklar_DersId]', N'IX_Devamsizliklar_DersAcilimiId', 'INDEX';

ALTER TABLE [Ogretmenler] ADD [BolumId] int NULL;

ALTER TABLE [Ogrenciler] ADD [SubeId] int NULL;

CREATE TABLE [Bolumler] (
    [Id] int NOT NULL IDENTITY,
    [Ad] nvarchar(150) NOT NULL,
    [KullaniciId] int NOT NULL,
    [AktifMi] bit NOT NULL,
    CONSTRAINT [PK_Bolumler] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Bolumler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Subeler] (
    [Id] int NOT NULL IDENTITY,
    [KullaniciId] int NOT NULL,
    [BolumId] int NOT NULL,
    [SinifSeviyesi] int NOT NULL,
    [SubeKodu] nvarchar(10) NOT NULL,
    [AktifMi] bit NOT NULL,
    CONSTRAINT [PK_Subeler] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Subeler_Bolumler_BolumId] FOREIGN KEY ([BolumId]) REFERENCES [Bolumler] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Subeler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DersAcilimlari] (
    [Id] int NOT NULL IDENTITY,
    [KullaniciId] int NOT NULL,
    [DersId] int NOT NULL,
    [OgretmenId] int NULL,
    [SubeId] int NULL,
    [AkademikYil] nvarchar(20) NOT NULL,
    [Donem] nvarchar(20) NOT NULL,
    [AktifMi] bit NOT NULL,
    CONSTRAINT [PK_DersAcilimlari] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DersAcilimlari_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DersAcilimlari_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DersAcilimlari_Ogretmenler_OgretmenId] FOREIGN KEY ([OgretmenId]) REFERENCES [Ogretmenler] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DersAcilimlari_Subeler_SubeId] FOREIGN KEY ([SubeId]) REFERENCES [Subeler] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_Ogretmenler_BolumId] ON [Ogretmenler] ([BolumId]);

CREATE INDEX [IX_Ogrenciler_SubeId] ON [Ogrenciler] ([SubeId]);

CREATE UNIQUE INDEX [IX_Bolumler_KullaniciId_Ad] ON [Bolumler] ([KullaniciId], [Ad]);

CREATE INDEX [IX_DersAcilimlari_DersId] ON [DersAcilimlari] ([DersId]);

CREATE UNIQUE INDEX [IX_DersAcilimlari_KullaniciId_DersId_SubeId_AkademikYil_Donem] ON [DersAcilimlari] ([KullaniciId], [DersId], [SubeId], [AkademikYil], [Donem]) WHERE [SubeId] IS NOT NULL;

CREATE INDEX [IX_DersAcilimlari_OgretmenId] ON [DersAcilimlari] ([OgretmenId]);

CREATE INDEX [IX_DersAcilimlari_SubeId] ON [DersAcilimlari] ([SubeId]);

CREATE INDEX [IX_Subeler_BolumId] ON [Subeler] ([BolumId]);

CREATE UNIQUE INDEX [IX_Subeler_KullaniciId_BolumId_SinifSeviyesi_SubeKodu] ON [Subeler] ([KullaniciId], [BolumId], [SinifSeviyesi], [SubeKodu]);

INSERT INTO Bolumler (Ad, KullaniciId, AktifMi)
SELECT DISTINCT LTRIM(RTRIM(Bolum)), KullaniciId, 1
FROM Ogrenciler
WHERE Bolum IS NOT NULL
  AND LTRIM(RTRIM(Bolum)) <> ''
  AND NOT EXISTS (
      SELECT 1
      FROM Bolumler b
      WHERE b.KullaniciId = Ogrenciler.KullaniciId
        AND b.Ad = LTRIM(RTRIM(Ogrenciler.Bolum))
  );

INSERT INTO Subeler (KullaniciId, BolumId, SinifSeviyesi, SubeKodu, AktifMi)
SELECT DISTINCT
    o.KullaniciId,
    b.Id,
    CASE WHEN o.Sinif < 1 THEN 1 ELSE o.Sinif END,
    N'A',
    1
FROM Ogrenciler o
INNER JOIN Bolumler b
    ON b.KullaniciId = o.KullaniciId
   AND b.Ad = LTRIM(RTRIM(o.Bolum))
WHERE o.Bolum IS NOT NULL
  AND LTRIM(RTRIM(o.Bolum)) <> ''
  AND NOT EXISTS (
      SELECT 1
      FROM Subeler s
      WHERE s.KullaniciId = o.KullaniciId
        AND s.BolumId = b.Id
        AND s.SinifSeviyesi = CASE WHEN o.Sinif < 1 THEN 1 ELSE o.Sinif END
        AND s.SubeKodu = N'A'
  );

UPDATE o
SET o.SubeId = s.Id
FROM Ogrenciler o
INNER JOIN Bolumler b
    ON b.KullaniciId = o.KullaniciId
   AND b.Ad = LTRIM(RTRIM(o.Bolum))
INNER JOIN Subeler s
    ON s.KullaniciId = o.KullaniciId
   AND s.BolumId = b.Id
   AND s.SinifSeviyesi = CASE WHEN o.Sinif < 1 THEN 1 ELSE o.Sinif END
   AND s.SubeKodu = N'A'
WHERE o.SubeId IS NULL
  AND o.Bolum IS NOT NULL
  AND LTRIM(RTRIM(o.Bolum)) <> '';

SET IDENTITY_INSERT DersAcilimlari ON;

WITH TekOgretmen AS
(
    SELECT DersId, MIN(OgretmenId) AS OgretmenId
    FROM OgretmenDersler
    GROUP BY DersId
    HAVING COUNT(*) = 1
)
INSERT INTO DersAcilimlari (Id, KullaniciId, DersId, OgretmenId, SubeId, AkademikYil, Donem, AktifMi)
SELECT
    d.Id,
    d.KullaniciId,
    d.Id,
    t.OgretmenId,
    NULL,
    CAST(YEAR(GETDATE()) AS nvarchar(4)) + N'-' + CAST(YEAR(GETDATE()) + 1 AS nvarchar(4)),
    N'Guz',
    1
FROM Dersler d
LEFT JOIN TekOgretmen t ON t.DersId = d.Id
WHERE NOT EXISTS (
    SELECT 1
    FROM DersAcilimlari da
    WHERE da.Id = d.Id
);

SET IDENTITY_INSERT DersAcilimlari OFF;

ALTER TABLE [Devamsizliklar] ADD CONSTRAINT [FK_Devamsizliklar_DersAcilimlari_DersAcilimiId] FOREIGN KEY ([DersAcilimiId]) REFERENCES [DersAcilimlari] ([Id]) ON DELETE CASCADE;

ALTER TABLE [Notlar] ADD CONSTRAINT [FK_Notlar_DersAcilimlari_DersAcilimiId] FOREIGN KEY ([DersAcilimiId]) REFERENCES [DersAcilimlari] ([Id]) ON DELETE CASCADE;

ALTER TABLE [OgrenciDersler] ADD CONSTRAINT [FK_OgrenciDersler_DersAcilimlari_DersAcilimiId] FOREIGN KEY ([DersAcilimiId]) REFERENCES [DersAcilimlari] ([Id]) ON DELETE CASCADE;

ALTER TABLE [Ogrenciler] ADD CONSTRAINT [FK_Ogrenciler_Subeler_SubeId] FOREIGN KEY ([SubeId]) REFERENCES [Subeler] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Ogretmenler] ADD CONSTRAINT [FK_Ogretmenler_Bolumler_BolumId] FOREIGN KEY ([BolumId]) REFERENCES [Bolumler] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260406105711_AcademicStructureRefactor', N'9.0.9');

ALTER TABLE [Ogretmenler] ADD [AcikAdres] nvarchar(500) NULL;

ALTER TABLE [Ogretmenler] ADD [AdresIl] nvarchar(50) NULL;

ALTER TABLE [Ogretmenler] ADD [AdresIlce] nvarchar(100) NULL;

ALTER TABLE [Ogretmenler] ADD [AdresMahalle] nvarchar(150) NULL;

ALTER TABLE [Ogretmenler] ADD [AdresSemt] nvarchar(100) NULL;

ALTER TABLE [Ogretmenler] ADD [Cinsiyet] nvarchar(20) NULL;

ALTER TABLE [Ogretmenler] ADD [DogumTarihi] datetime2 NULL;

ALTER TABLE [Ogretmenler] ADD [DogumYeri] nvarchar(100) NULL;

ALTER TABLE [Ogretmenler] ADD [KanGrubu] nvarchar(10) NULL;

ALTER TABLE [Ogretmenler] ADD [MedeniDurum] nvarchar(20) NULL;

ALTER TABLE [Ogretmenler] ADD [MezunUniversite] nvarchar(150) NULL;

ALTER TABLE [Ogretmenler] ADD [PostaKodu] nvarchar(10) NULL;

ALTER TABLE [Ogretmenler] ADD [TcKimlikNo] nvarchar(11) NULL;

ALTER TABLE [Ogretmenler] ADD [Unvan] nvarchar(30) NULL;

ALTER TABLE [Ogrenciler] ADD [AcikAdres] nvarchar(500) NULL;

ALTER TABLE [Ogrenciler] ADD [AdresIl] nvarchar(50) NULL;

ALTER TABLE [Ogrenciler] ADD [AdresIlce] nvarchar(100) NULL;

ALTER TABLE [Ogrenciler] ADD [AdresMahalle] nvarchar(150) NULL;

ALTER TABLE [Ogrenciler] ADD [AdresSemt] nvarchar(100) NULL;

ALTER TABLE [Ogrenciler] ADD [Cinsiyet] nvarchar(20) NULL;

ALTER TABLE [Ogrenciler] ADD [DogumTarihi] datetime2 NULL;

ALTER TABLE [Ogrenciler] ADD [DogumYeri] nvarchar(100) NULL;

ALTER TABLE [Ogrenciler] ADD [KanGrubu] nvarchar(10) NULL;

ALTER TABLE [Ogrenciler] ADD [MedeniDurum] nvarchar(20) NULL;

ALTER TABLE [Ogrenciler] ADD [PostaKodu] nvarchar(10) NULL;

ALTER TABLE [Ogrenciler] ADD [TcKimlikNo] nvarchar(11) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260408110015_AddPersonalInfoAndAddressFields', N'9.0.9');

CREATE TABLE [HaftalikDersNotlari] (
    [Id] int NOT NULL IDENTITY,
    [KullaniciId] int NOT NULL,
    [DersAcilimiId] int NOT NULL,
    [HaftaNo] int NOT NULL,
    [Konu] nvarchar(150) NOT NULL,
    [Aciklama] nvarchar(500) NULL,
    [DosyaAdi] nvarchar(255) NOT NULL,
    [DosyaYolu] nvarchar(500) NOT NULL,
    [OlusturmaTarihi] datetime2 NOT NULL,
    [GuncellenmeTarihi] datetime2 NULL,
    CONSTRAINT [PK_HaftalikDersNotlari] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HaftalikDersNotlari_DersAcilimlari_DersAcilimiId] FOREIGN KEY ([DersAcilimiId]) REFERENCES [DersAcilimlari] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_HaftalikDersNotlari_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_HaftalikDersNotlari_DersAcilimiId] ON [HaftalikDersNotlari] ([DersAcilimiId]);

CREATE UNIQUE INDEX [IX_HaftalikDersNotlari_KullaniciId_DersAcilimiId_HaftaNo] ON [HaftalikDersNotlari] ([KullaniciId], [DersAcilimiId], [HaftaNo]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260409085302_AddHaftalikDersNotuModule', N'9.0.9');

CREATE TABLE [PasswordResetTokens] (
    [Id] int NOT NULL IDENTITY,
    [KullaniciId] int NOT NULL,
    [TokenHash] nvarchar(128) NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [ExpiresAtUtc] datetime2 NOT NULL,
    [UsedAtUtc] datetime2 NULL,
    CONSTRAINT [PK_PasswordResetTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PasswordResetTokens_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_PasswordResetTokens_KullaniciId_ExpiresAtUtc] ON [PasswordResetTokens] ([KullaniciId], [ExpiresAtUtc]);

CREATE UNIQUE INDEX [IX_PasswordResetTokens_TokenHash] ON [PasswordResetTokens] ([TokenHash]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260427114810_AddPasswordResetTokens', N'9.0.9');

COMMIT;
GO

