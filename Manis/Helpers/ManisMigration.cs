using System.Collections.Frozen;
using Nestor.Db.Models;

namespace Manis.Helpers;

public static class ManisMigration
{
    public static readonly FrozenDictionary<string, SqlQuery> Migrations;

    static ManisMigration()
    {
        Migrations = new Dictionary<string, SqlQuery>
        {
            {
                "0000_00_00_03_01",
                @"
CREATE TABLE IF NOT EXISTS Users (
    Id TEXT PRIMARY KEY NOT NULL,
    Login TEXT NOT NULL CHECK(length(Login) <= 255),
    Email TEXT NOT NULL CHECK(length(Email) <= 255),
    PasswordHash TEXT NOT NULL CHECK(length(PasswordHash) <= 512),
    PasswordHashMethod TEXT NOT NULL,
    PasswordSalt TEXT NOT NULL CHECK(length(PasswordSalt) <= 128),
    IsActivated INTEGER NOT NULL CHECK (IsActivated IN (0, 1)),
    ActivationCode TEXT NOT NULL CHECK(length(Login) <= 255)
);
"
            },
            {
                "0000_00_00_03_02",
                "ALTER TABLE Users ADD COLUMN NormalizeEmail TEXT NOT NULL CHECK(length(NormalizeEmail) <= 255) DEFAULT '';"
            },
            {
                "0000_00_00_03_03",
                "ALTER TABLE Users ADD COLUMN NormalizeLogin TEXT NOT NULL CHECK(length(NormalizeLogin) <= 255) DEFAULT '';"
            },
            { "0000_00_00_03_04", "UPDATE Users SET NormalizeEmail = UPPER(Email);" },
            { "0000_00_00_03_05", "UPDATE Users SET NormalizeLogin = UPPER(Login);" },
            { "0000_00_00_03_06", "CREATE UNIQUE INDEX idx_users_login ON Users(Login);" },
            { "0000_00_00_03_07", "CREATE UNIQUE INDEX idx_users_email ON Users(Email);" },
        }.ToFrozenDictionary();
    }
}
