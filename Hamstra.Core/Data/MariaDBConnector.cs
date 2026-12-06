using System.Data;
using MySqlConnector;

/*
 	NOTE TO SELF!!!
		Do not read environemnt variables in here, ever.
		The connector shouldn't know how to get the password, that's the applications job.
*/

namespace Hamstra.Core.Data;

public class MariaDBConnector(string server, string port, string user, string password, string database)
{
	readonly string _connectionString =
	$"""
		Server = {server};
		Port = {port};
		User = {user};
		Password = {password};
		Database = {database};
	""";

	/// <summary>
	/// Opens a temporary connection to the MariaDB server.
	/// </summary>
	/// <remarks>
	/// Do not keep the connection alive. Wrap it in a <c>using</c> statement.
	/// </remarks>
	public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
}