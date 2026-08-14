using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BetterLog.Persistence
{
    internal sealed class BetterLogDatabase : IBetterLogRepository
    {
        private const int CurrentSchemaVersion = 1;
        private static readonly object SqliteInitializationLock = new object();
        private static bool sqliteInitialized;
        private readonly object sync = new object();
        private bool initialized;

        public BetterLogDatabase(string databasePath)
        {
            if (string.IsNullOrWhiteSpace(databasePath))
            {
                throw new ArgumentException("A database path is required.", nameof(databasePath));
            }

            DatabasePath = Path.GetFullPath(databasePath);
        }

        public string DatabasePath { get; }
        public int SchemaVersion { get; private set; }

        public void Initialize()
        {
            lock (sync)
            {
                if (initialized)
                {
                    return;
                }

                InitializeSqlite();
                string directory = Path.GetDirectoryName(DatabasePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (SqliteConnection connection = OpenConnection())
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    Execute(connection, transaction,
                        "CREATE TABLE IF NOT EXISTS schema_version (version INTEGER NOT NULL);");
                    object value = Scalar(connection, transaction,
                        "SELECT version FROM schema_version LIMIT 1;");
                    int version = value == null || value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(value, CultureInfo.InvariantCulture);
                    if (version > CurrentSchemaVersion)
                    {
                        throw new InvalidOperationException(
                            "BetterLog database schema " + version +
                            " is newer than supported schema " + CurrentSchemaVersion + ".");
                    }

                    if (version == 0)
                    {
                        ApplyVersionOne(connection, transaction);
                        Execute(connection, transaction,
                            "DELETE FROM schema_version; INSERT INTO schema_version(version) VALUES (1);");
                        version = 1;
                    }

                    transaction.Commit();
                    SchemaVersion = version;
                    initialized = true;
                }
            }
        }

        public void ApplyCheckpoint(RunCheckpoint checkpoint)
        {
            if (checkpoint == null)
            {
                throw new ArgumentNullException(nameof(checkpoint));
            }

            EnsureInitialized();
            lock (sync)
            using (SqliteConnection connection = OpenConnection())
            using (SqliteTransaction transaction = connection.BeginTransaction())
            {
                UpsertProfile(connection, transaction, checkpoint);
                int previousSequence = GetPreviousSequence(connection, transaction, checkpoint);
                if (previousSequence >= checkpoint.Sequence)
                {
                    transaction.Commit();
                    return;
                }

                UpsertRun(connection, transaction, checkpoint);
                ApplyItems(connection, transaction, checkpoint);
                ApplyEquipment(connection, transaction, checkpoint);
                transaction.Commit();
            }
        }

        public ItemPersonalStats GetItemStats(string profileKey, string itemName)
        {
            EnsureInitialized();
            lock (sync)
            using (SqliteConnection connection = OpenConnection())
            {
                long copies = 0;
                long kills = 0;
                long wins = 0;
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT copies, kills_while_held, wins_while_held " +
                        "FROM item_totals WHERE profile_key = $profile AND item_name = $name;";
                    command.Parameters.AddWithValue("$profile", profileKey);
                    command.Parameters.AddWithValue("$name", itemName);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            copies = reader.GetInt64(0);
                            kills = reader.GetInt64(1);
                            wins = reader.GetInt64(2);
                        }
                    }
                }

                long completedRuns = Convert.ToInt64(
                    Scalar(connection, null,
                        "SELECT COUNT(*) FROM runs WHERE profile_key = $profile " +
                        "AND completed_at IS NOT NULL;",
                        ("$profile", (object)profileKey)),
                    CultureInfo.InvariantCulture);
                double average = completedRuns == 0 ? 0d : (double)copies / completedRuns;
                return new ItemPersonalStats(
                    copies, kills, wins, average,
                    ReadTopSurvivors(connection, "item_survivors", "item_name", profileKey, itemName));
            }
        }

        public EquipmentPersonalStats GetEquipmentStats(string profileKey, string equipmentName)
        {
            EnsureInitialized();
            lock (sync)
            using (SqliteConnection connection = OpenConnection())
            {
                long activations = 0;
                long wins = 0;
                using (SqliteCommand command = connection.CreateCommand())
                {
                    command.CommandText =
                        "SELECT activations, wins_while_held FROM equipment_totals " +
                        "WHERE profile_key = $profile AND equipment_name = $name;";
                    command.Parameters.AddWithValue("$profile", profileKey);
                    command.Parameters.AddWithValue("$name", equipmentName);
                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            activations = reader.GetInt64(0);
                            wins = reader.GetInt64(1);
                        }
                    }
                }

                return new EquipmentPersonalStats(
                    activations, wins,
                    ReadTopSurvivors(
                        connection, "equipment_survivors", "equipment_name",
                        profileKey, equipmentName));
            }
        }

        internal IReadOnlyList<string> GetTableNamesForDiagnostics()
        {
            EnsureInitialized();
            List<string> names = new List<string>();
            lock (sync)
            using (SqliteConnection connection = OpenConnection())
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT name FROM sqlite_master WHERE type = 'table' " +
                    "AND name NOT LIKE 'sqlite_%' ORDER BY name;";
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }

            return names;
        }

        public void Dispose()
        {
        }

        private static void InitializeSqlite()
        {
            lock (SqliteInitializationLock)
            {
                if (sqliteInitialized)
                {
                    return;
                }

                SQLitePCL.Batteries_V2.Init();
                sqliteInitialized = true;
            }
        }

        private SqliteConnection OpenConnection()
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared,
                Pooling = false
            };
            SqliteConnection connection = new SqliteConnection(builder.ToString());
            connection.Open();
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
                command.ExecuteNonQuery();
            }

            return connection;
        }

        private static void ApplyVersionOne(
            SqliteConnection connection,
            SqliteTransaction transaction)
        {
            Execute(connection, transaction, @"
CREATE TABLE profiles (
    profile_key TEXT PRIMARY KEY,
    display_name TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
CREATE TABLE runs (
    id TEXT PRIMARY KEY,
    profile_key TEXT NOT NULL REFERENCES profiles(profile_key) ON DELETE CASCADE,
    survivor_name TEXT NOT NULL,
    started_at TEXT NOT NULL,
    completed_at TEXT NULL,
    won INTEGER NOT NULL DEFAULT 0,
    last_checkpoint INTEGER NOT NULL DEFAULT 0
);
CREATE INDEX runs_profile_completed ON runs(profile_key, completed_at);
CREATE TABLE item_totals (
    profile_key TEXT NOT NULL REFERENCES profiles(profile_key) ON DELETE CASCADE,
    item_name TEXT NOT NULL,
    copies INTEGER NOT NULL DEFAULT 0,
    kills_while_held INTEGER NOT NULL DEFAULT 0,
    wins_while_held INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY(profile_key, item_name)
);
CREATE TABLE item_survivors (
    profile_key TEXT NOT NULL REFERENCES profiles(profile_key) ON DELETE CASCADE,
    item_name TEXT NOT NULL,
    survivor_name TEXT NOT NULL,
    copies INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY(profile_key, item_name, survivor_name)
);
CREATE INDEX item_survivors_ranking ON item_survivors(profile_key, item_name, copies DESC);
CREATE TABLE equipment_totals (
    profile_key TEXT NOT NULL REFERENCES profiles(profile_key) ON DELETE CASCADE,
    equipment_name TEXT NOT NULL,
    activations INTEGER NOT NULL DEFAULT 0,
    wins_while_held INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY(profile_key, equipment_name)
);
CREATE TABLE equipment_survivors (
    profile_key TEXT NOT NULL REFERENCES profiles(profile_key) ON DELETE CASCADE,
    equipment_name TEXT NOT NULL,
    survivor_name TEXT NOT NULL,
    activations INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY(profile_key, equipment_name, survivor_name)
);
CREATE INDEX equipment_survivors_ranking ON equipment_survivors(profile_key, equipment_name, activations DESC);
");
        }

        private static void UpsertProfile(
            SqliteConnection connection,
            SqliteTransaction transaction,
            RunCheckpoint checkpoint)
        {
            string now = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);
            Execute(connection, transaction,
                "INSERT INTO profiles(profile_key, display_name, created_at, updated_at) " +
                "VALUES ($profile, $display, $now, $now) " +
                "ON CONFLICT(profile_key) DO UPDATE SET " +
                "display_name = excluded.display_name, updated_at = excluded.updated_at;",
                ("$profile", (object)checkpoint.ProfileKey),
                ("$display", checkpoint.ProfileDisplayName),
                ("$now", now));
        }

        private static int GetPreviousSequence(
            SqliteConnection connection,
            SqliteTransaction transaction,
            RunCheckpoint checkpoint)
        {
            object value = Scalar(connection, transaction,
                "SELECT last_checkpoint FROM runs WHERE id = $id;",
                ("$id", (object)checkpoint.RunId.ToString("D")));
            return value == null || value == DBNull.Value
                ? -1
                : Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        private static void UpsertRun(
            SqliteConnection connection,
            SqliteTransaction transaction,
            RunCheckpoint checkpoint)
        {
            Execute(connection, transaction,
                "INSERT INTO runs(id, profile_key, survivor_name, started_at, completed_at, won, last_checkpoint) " +
                "VALUES ($id, $profile, $survivor, $started, $completed, $won, $sequence) " +
                "ON CONFLICT(id) DO UPDATE SET " +
                "completed_at = COALESCE(excluded.completed_at, runs.completed_at), " +
                "won = MAX(runs.won, excluded.won), last_checkpoint = excluded.last_checkpoint;",
                ("$id", (object)checkpoint.RunId.ToString("D")),
                ("$profile", checkpoint.ProfileKey),
                ("$survivor", checkpoint.SurvivorName),
                ("$started", checkpoint.StartedAtUtc.ToString("O", CultureInfo.InvariantCulture)),
                ("$completed", checkpoint.CompletedAtUtc.HasValue
                    ? (object)checkpoint.CompletedAtUtc.Value.ToString("O", CultureInfo.InvariantCulture)
                    : DBNull.Value),
                ("$won", checkpoint.Won ? 1 : 0),
                ("$sequence", checkpoint.Sequence));
        }

        private static void ApplyItems(
            SqliteConnection connection,
            SqliteTransaction transaction,
            RunCheckpoint checkpoint)
        {
            foreach (KeyValuePair<string, ItemRunDelta> pair in checkpoint.Items)
            {
                ItemRunDelta delta = pair.Value;
                Execute(connection, transaction,
                    "INSERT INTO item_totals(profile_key, item_name, copies, kills_while_held, wins_while_held) " +
                    "VALUES ($profile, $name, $copies, $kills, $wins) " +
                    "ON CONFLICT(profile_key, item_name) DO UPDATE SET " +
                    "copies = copies + excluded.copies, " +
                    "kills_while_held = kills_while_held + excluded.kills_while_held, " +
                    "wins_while_held = wins_while_held + excluded.wins_while_held;",
                    ("$profile", (object)checkpoint.ProfileKey), ("$name", pair.Key),
                    ("$copies", delta.Copies), ("$kills", delta.KillsWhileHeld),
                    ("$wins", delta.WinsWhileHeld));
                if (delta.Copies > 0)
                {
                    Execute(connection, transaction,
                        "INSERT INTO item_survivors(profile_key, item_name, survivor_name, copies) " +
                        "VALUES ($profile, $name, $survivor, $copies) " +
                        "ON CONFLICT(profile_key, item_name, survivor_name) DO UPDATE SET " +
                        "copies = copies + excluded.copies;",
                        ("$profile", (object)checkpoint.ProfileKey), ("$name", pair.Key),
                        ("$survivor", checkpoint.SurvivorName), ("$copies", delta.Copies));
                }
            }
        }

        private static void ApplyEquipment(
            SqliteConnection connection,
            SqliteTransaction transaction,
            RunCheckpoint checkpoint)
        {
            foreach (KeyValuePair<string, EquipmentRunDelta> pair in checkpoint.Equipment)
            {
                EquipmentRunDelta delta = pair.Value;
                Execute(connection, transaction,
                    "INSERT INTO equipment_totals(profile_key, equipment_name, activations, wins_while_held) " +
                    "VALUES ($profile, $name, $activations, $wins) " +
                    "ON CONFLICT(profile_key, equipment_name) DO UPDATE SET " +
                    "activations = activations + excluded.activations, " +
                    "wins_while_held = wins_while_held + excluded.wins_while_held;",
                    ("$profile", (object)checkpoint.ProfileKey), ("$name", pair.Key),
                    ("$activations", delta.Activations), ("$wins", delta.WinsWhileHeld));
                if (delta.Activations > 0)
                {
                    Execute(connection, transaction,
                        "INSERT INTO equipment_survivors(profile_key, equipment_name, survivor_name, activations) " +
                        "VALUES ($profile, $name, $survivor, $activations) " +
                        "ON CONFLICT(profile_key, equipment_name, survivor_name) DO UPDATE SET " +
                        "activations = activations + excluded.activations;",
                        ("$profile", (object)checkpoint.ProfileKey), ("$name", pair.Key),
                        ("$survivor", checkpoint.SurvivorName),
                        ("$activations", delta.Activations));
                }
            }
        }

        private static IReadOnlyList<SurvivorUsage> ReadTopSurvivors(
            SqliteConnection connection,
            string table,
            string nameColumn,
            string profileKey,
            string catalogName)
        {
            string countColumn = table == "item_survivors" ? "copies" : "activations";
            List<SurvivorUsage> result = new List<SurvivorUsage>();
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT survivor_name, " + countColumn + " FROM " + table +
                                      " WHERE profile_key = $profile AND " + nameColumn + " = $name " +
                                      "ORDER BY " + countColumn + " DESC, survivor_name ASC LIMIT 3;";
                command.Parameters.AddWithValue("$profile", profileKey);
                command.Parameters.AddWithValue("$name", catalogName);
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new SurvivorUsage(reader.GetString(0), reader.GetInt64(1)));
                    }
                }
            }

            return result;
        }

        private static void Execute(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string sql,
            params (string Name, object Value)[] parameters)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                foreach ((string name, object value) in parameters)
                {
                    command.Parameters.AddWithValue(name, value ?? DBNull.Value);
                }

                command.ExecuteNonQuery();
            }
        }

        private static object Scalar(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string sql,
            params (string Name, object Value)[] parameters)
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = sql;
                foreach ((string name, object value) in parameters)
                {
                    command.Parameters.AddWithValue(name, value ?? DBNull.Value);
                }

                return command.ExecuteScalar();
            }
        }

        private void EnsureInitialized()
        {
            if (!initialized)
            {
                throw new InvalidOperationException("BetterLog database has not been initialized.");
            }
        }
    }
}
