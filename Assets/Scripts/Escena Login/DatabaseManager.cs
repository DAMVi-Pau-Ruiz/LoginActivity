using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;

public class DatabaseManager : MonoBehaviour
{
    private void Start()
    {
        CreateAndOpenDatabase();
    }

    private IDbConnection CreateAndOpenDatabase()
    {
        string dbUrl = "URI=file:" + Application.persistentDataPath + "/UsersDatabase.sqlite";

        IDbConnection dbConnection = new SqliteConnection(dbUrl);

        dbConnection.Open();

        IDbCommand dbCommandCreateTable = dbConnection.CreateCommand();

        dbCommandCreateTable.CommandText =
            "CREATE TABLE IF NOT EXISTS Users (" +
            "UserID INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "Username TEXT UNIQUE NOT NULL, " +
            "Password TEXT NOT NULL CHECK(length(Password) >= 8)" +
            ");";

        dbCommandCreateTable.ExecuteNonQuery();
        dbCommandCreateTable.Dispose();

        Debug.Log("Base de datos y tabla usuarios creada correctamente.");

        return dbConnection;
    }

    public bool RegisterUser(string username, string password, out string feedback)
    {

        if (string.IsNullOrWhiteSpace(username))
        {
            feedback = "Username cannot be empty.";
            return false;
        }

        if (password.Length < 8 || string.IsNullOrWhiteSpace(password))
        {
            feedback = "Password must be at least 8 characters long and don't use special characters.";
            return false;
        }

        using (IDbConnection dbConnection = CreateAndOpenDatabase())
        {
            using (IDbCommand dbCommandCheckUser = dbConnection.CreateCommand())
            {
                dbCommandCheckUser.CommandText =
                    "SELECT COUNT(*) FROM Users WHERE Username = @Username";

                IDbDataParameter usernameParameter = dbCommandCheckUser.CreateParameter();
                usernameParameter.ParameterName = "@Username";
                usernameParameter.Value = username;
                dbCommandCheckUser.Parameters.Add(usernameParameter);

                int userCount = System.Convert.ToInt32(dbCommandCheckUser.ExecuteScalar());

                if (userCount > 0)
                {
                    feedback = "Username already exists.";
                    return false;
                }
            }

            using (IDbCommand dbCommandInsertUser = dbConnection.CreateCommand())
            {
                dbCommandInsertUser.CommandText =
                    "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";

                IDbDataParameter usernameParameter = dbCommandInsertUser.CreateParameter();
                usernameParameter.ParameterName = "@Username";
                usernameParameter.Value = username;
                dbCommandInsertUser.Parameters.Add(usernameParameter);



                IDbDataParameter passwordParameter = dbCommandInsertUser.CreateParameter();
                passwordParameter.ParameterName = "@Password";
                passwordParameter.Value = password;
                dbCommandInsertUser.Parameters.Add(passwordParameter);

                try
                {
                    dbCommandInsertUser.ExecuteNonQuery();

                    Debug.Log("Usuario registrado correctamente");
                    feedback = "Registration completed successfully!";
                    return true;
                }
                catch (System.Exception)
                {
                    Debug.Log("Error al crear usuario");
                    feedback = "An unexcepted database error ocurred.";
                    return false;
                }
            }
        }
    }

    public bool LoginUser(string username, string password, out string feedback, out int userID)
    {
        userID = -1;

        if (string.IsNullOrWhiteSpace(username))
        {
            feedback = "Username cannot be empty.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            feedback = "Password cannot be empty.";
            return false;
        }

        using (IDbConnection dbConnection = CreateAndOpenDatabase())
        {
            using (IDbCommand dbCommandCheckUser = dbConnection.CreateCommand())
            {
                dbCommandCheckUser.CommandText =
                    "SELECT COUNT(*) FROM Users WHERE Username = @Username";

                IDbDataParameter usernameParameter = dbCommandCheckUser.CreateParameter();
                usernameParameter.ParameterName = "@Username";
                usernameParameter.Value = username;
                dbCommandCheckUser.Parameters.Add(usernameParameter);

                int userCount = System.Convert.ToInt32(dbCommandCheckUser.ExecuteScalar());

                if (userCount == 0)
                {
                    feedback = "Username not found.";
                    return false;
                }
            }

            using (IDbCommand dbCommandCheckPassword = dbConnection.CreateCommand())
            {
                dbCommandCheckPassword.CommandText =
                    "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";

                IDbDataParameter usernameParameter = dbCommandCheckPassword.CreateParameter();
                usernameParameter.ParameterName = "@Username";
                usernameParameter.Value = username;
                dbCommandCheckPassword.Parameters.Add(usernameParameter);

                IDbDataParameter passwordParameter = dbCommandCheckPassword.CreateParameter();
                passwordParameter.ParameterName = "@Password";
                passwordParameter.Value = password;
                dbCommandCheckPassword.Parameters.Add(passwordParameter);

                int passwordCount = System.Convert.ToInt32(dbCommandCheckPassword.ExecuteScalar());

                if (passwordCount == 0)
                {
                    feedback = "Incorrect password.";
                    return false;
                }
            }

            using (IDbCommand dbCommandGetUserID = dbConnection.CreateCommand())
            {
                dbCommandGetUserID.CommandText =
                    "SELECT UserID FROM Users WHERE Username = @Username";

                IDbDataParameter usernameParameter = dbCommandGetUserID.CreateParameter();
                usernameParameter.ParameterName = "@Username";
                usernameParameter.Value = username;
                dbCommandGetUserID.Parameters.Add(usernameParameter);

                userID = System.Convert.ToInt32(dbCommandGetUserID.ExecuteScalar());
            }


        }
        feedback = "Login successful!";
        return true;
    }

}
