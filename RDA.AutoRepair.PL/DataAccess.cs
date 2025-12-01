using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Serialization;

namespace RDA.AutoRepair.PL
{
    public static class DataAccess
    {
        private static SqlConnection? connection = null;


        public static string XmlFilepath { get; set; } = "";

        public static string ConnectionString { get; set; } = "";

        public static void SaveXml(object objectToSave, Type type)
        {
            if (XmlFilepath == null || XmlFilepath.Length == 0)
            {
                throw new FormatException("Xml Filepath need to be set prior to saving.");
            }

            XmlSerializer serializer = new XmlSerializer(type);
            StreamWriter writer = new StreamWriter(XmlFilepath);
            serializer.Serialize(writer, objectToSave);
            writer.Close();
        }

        public static object? LoadXml (Type type)
        {
            if (XmlFilepath == null || XmlFilepath.Length == 0)
            {
                throw new FormatException("Xml Filepath need to be set prior to saving.");
            }

            XmlSerializer serializer = new XmlSerializer(type);
            StreamReader reader = new StreamReader(XmlFilepath);
            object? temp = serializer.Deserialize(reader);
            reader.Close();
            return temp;
        }

        private static void Connect()
        {
            if (ConnectionString == null || ConnectionString.Length == 0)
            {
                throw new Exception("Connection string was not set.");
            }

            if (connection == null)
            {
                connection = new SqlConnection(ConnectionString);
            }

            if (connection.State == ConnectionState.Open) return;

            connection.Open();
        }

        public static DataTable SelectFromDB(string sql,
            List<SqlParameter>? parameters = null, bool closeConnection = true)
        {
            Connect();

            SqlCommand command = new SqlCommand(sql, connection);

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters.ToArray());
            }

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (closeConnection) connection?.Close();

            return table;
        }
    }
}
