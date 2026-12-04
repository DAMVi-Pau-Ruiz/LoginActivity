
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using System.Numerics;
using System.Globalization;

public class ClickerDatabaseManager : MonoBehaviour
{
    private string dbUrl;

    private void Awake()
    {
        dbUrl = "URI=file:" + Application.persistentDataPath + "/UsersDatabase.sqlite";

        CreateScoreTable();
    }

    private void CreateScoreTable()
    {
        using (IDbConnection dbConnection = new SqliteConnection(dbUrl))
        {
            dbConnection.Open();

            using (IDbCommand dbCommand = dbConnection.CreateCommand())
            {
                dbCommand.CommandText = "PRAGMA foreign_keys = ON;";
                dbCommand.ExecuteNonQuery();
            }

            using (IDbCommand dbCommand = dbConnection.CreateCommand())
            {
                dbCommand.CommandText =
                    "CREATE TABLE IF NOT EXISTS UserScores (" +
                    "UserID INTEGER PRIMARY KEY, " +
                    "Score TEXT NOT NULL DEFAULT '0', " +
                    "ClickMultiplier TEXT NOT NULL DEFAULT '1', " +
                    "UpgradeLevel INTEGER NOT NULL DEFAULT 0, " +
                    "FOREIGN KEY(UserID) REFERENCES Users(UserID)" +
                    ");";

                dbCommand.ExecuteNonQuery();
            }

            string scoreType = "";
            string multiplierType = "";
            bool upgradeLevelExists = false;

            using (IDbCommand dbCommand = dbConnection.CreateCommand())
            {
                dbCommand.CommandText = "PRAGMA table_info(UserScores);";

                using (IDataReader reader = dbCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"].ToString();
                        string columnType = reader["type"].ToString();

                        if (columnName == "Score")
                            scoreType = columnType;

                        else if (columnName == "ClickMultiplier")
                            multiplierType = columnType;

                        else if (columnName == "UpgradeLevel")
                            upgradeLevelExists = true;
                    }
                }
            }

            bool resetProgress = !upgradeLevelExists;

            if (multiplierType == "")
            {
                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText =
                        "ALTER TABLE UserScores " +
                        "ADD COLUMN ClickMultiplier INTEGER NOT NULL DEFAULT 1;";

                    dbCommand.ExecuteNonQuery();
                }

                multiplierType = "INTEGER";
            }

            if (scoreType != "TEXT" || multiplierType != "TEXT")
            {
                string upgradeLevelValue = upgradeLevelExists ? "UpgradeLevel" : "0";

                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText =
                        "CREATE TABLE UserScores_New (" +
                        "UserID INTEGER PRIMARY KEY, " +
                        "Score TEXT NOT NULL DEFAULT '0', " +
                        "ClickMultiplier TEXT NOT NULL DEFAULT '1', " +
                        "UpgradeLevel INTEGER NOT NULL DEFAULT 0, " +
                        "FOREIGN KEY(UserID) REFERENCES Users(UserID)" +
                        ");";

                    dbCommand.ExecuteNonQuery();
                }

                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText =
                        "INSERT INTO UserScores_New " +
                        "(UserID, Score, ClickMultiplier, UpgradeLevel) " +
                        "SELECT UserID, CAST(Score AS TEXT), " +
                        "CAST(ClickMultiplier AS TEXT), " +
                        upgradeLevelValue +
                        " FROM UserScores;";

                    dbCommand.ExecuteNonQuery();
                }

                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText = "DROP TABLE UserScores;";
                    dbCommand.ExecuteNonQuery();
                }

                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText =
                        "ALTER TABLE UserScores_New RENAME TO UserScores;";

                    dbCommand.ExecuteNonQuery();
                }

                upgradeLevelExists = true;
            }

            if (!upgradeLevelExists)
            {
                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText =
                        "ALTER TABLE UserScores " +
                        "ADD COLUMN UpgradeLevel INTEGER NOT NULL DEFAULT 0;";

                    dbCommand.ExecuteNonQuery();
                }
            }

            if (resetProgress)
            {
                using (IDbCommand dbCommand = dbConnection.CreateCommand())
                {
                    dbCommand.CommandText =
                        "UPDATE UserScores SET " +
                        "Score = '0', " +
                        "ClickMultiplier = '1', " +
                        "UpgradeLevel = 0;";

                    dbCommand.ExecuteNonQuery();
                }

                Debug.Log("Progreso anterior reiniciado.");
            }
        }

        Debug.Log("Tabla UserScores preparada correctamente.");
    }

    public void GetScore(
        out BigInteger score,
        out BigInteger scoreMultiplier,
        out int upgradeLevel)
    {
        int userID = UserSession.Instance.UserID;

        score = BigInteger.Zero;
        scoreMultiplier = BigInteger.One;
        upgradeLevel = 0;

        using (IDbConnection dbConnection = new SqliteConnection(dbUrl))
        {
            dbConnection.Open();

            using (IDbCommand dbCommand = dbConnection.CreateCommand())
            {
                dbCommand.CommandText =
                    "SELECT Score, ClickMultiplier, UpgradeLevel " +
                    "FROM UserScores WHERE UserID = @UserID";

                IDbDataParameter userIDParameter = dbCommand.CreateParameter();
                userIDParameter.ParameterName = "@UserID";
                userIDParameter.Value = userID;
                dbCommand.Parameters.Add(userIDParameter);

                using (IDataReader reader = dbCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        score = BigInteger.Parse(
                            reader["Score"].ToString(),
                            CultureInfo.InvariantCulture
                        );

                        scoreMultiplier = BigInteger.Parse(
                            reader["ClickMultiplier"].ToString(),
                            CultureInfo.InvariantCulture
                        );

                        upgradeLevel = int.Parse(
                            reader["UpgradeLevel"].ToString(),
                            CultureInfo.InvariantCulture
                        );
                    }
                }
            }
        }
    }

    public void SaveScore(
        BigInteger score,
        BigInteger scoreMultiplier,
        int upgradeLevel)
    {
        int userID = UserSession.Instance.UserID;

        using (IDbConnection dbConnection = new SqliteConnection(dbUrl))
        {
            dbConnection.Open();

            using (IDbCommand dbCommand = dbConnection.CreateCommand())
            {
                dbCommand.CommandText =
                    "INSERT INTO UserScores " +
                    "(UserID, Score, ClickMultiplier, UpgradeLevel) " +
                    "VALUES (@UserID, @Score, @ClickMultiplier, @UpgradeLevel) " +
                    "ON CONFLICT(UserID) DO UPDATE SET " +
                    "Score = @Score, " +
                    "ClickMultiplier = @ClickMultiplier, " +
                    "UpgradeLevel = @UpgradeLevel;";

                IDbDataParameter userIDParameter = dbCommand.CreateParameter();
                userIDParameter.ParameterName = "@UserID";
                userIDParameter.Value = userID;
                dbCommand.Parameters.Add(userIDParameter);

                IDbDataParameter scoreParameter = dbCommand.CreateParameter();
                scoreParameter.ParameterName = "@Score";
                scoreParameter.Value = score.ToString(CultureInfo.InvariantCulture);
                dbCommand.Parameters.Add(scoreParameter);

                IDbDataParameter multiplierParameter = dbCommand.CreateParameter();
                multiplierParameter.ParameterName = "@ClickMultiplier";
                multiplierParameter.Value = scoreMultiplier.ToString(CultureInfo.InvariantCulture);
                dbCommand.Parameters.Add(multiplierParameter);

                IDbDataParameter upgradeLevelParameter = dbCommand.CreateParameter();
                upgradeLevelParameter.ParameterName = "@UpgradeLevel";
                upgradeLevelParameter.Value = upgradeLevel;
                dbCommand.Parameters.Add(upgradeLevelParameter);

                dbCommand.ExecuteNonQuery();
            }
        }

        Debug.Log(
            "Progreso guardado: " +
            score + " | x" + scoreMultiplier +
            " | Nivel: " + upgradeLevel
        );
    }
}
