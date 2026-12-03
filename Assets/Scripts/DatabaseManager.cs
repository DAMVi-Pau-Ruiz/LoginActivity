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

    public string RegisterUser(string username, string password)
    {

        if (string.IsNullOrWhiteSpace(username))
        {
            return "Username cannot be empty.";
        }

        if (password.Length < 8 || string.IsNullOrWhiteSpace(password))
        {
            return "Password must be at least 8 characters long and don't use special characters.";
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
                    return "Username already exists.";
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
                    return "Registration completed successfully!";
                }
                catch (System.Exception e)
                {
                    Debug.Log("Error al crear usuario");
                    return "An unexcepted database error ocurred.";
                }
            }
        }
    }

    public string LoginUser(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return "Username cannot be empty.";
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return "Password cannot be empty.";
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
                    return "Username not found.";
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
                    return "Incorrect password.";
                }
            }
        }
        return "Login successful!";
    }

}
