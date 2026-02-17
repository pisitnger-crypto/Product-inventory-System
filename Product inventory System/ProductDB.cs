using System.Data.SQLite;

string connectionString = "Data Source=Product.db";

private void CreateDatabase()
{
    using (SQLiteConnection conn = new SQLiteConnection(connectionString))
    {
        conn.Open();
        string sql = @"CREATE TABLE IF NOT EXISTS Products(
                        ProductID TEXT PRIMARY KEY,
                        ProductName TEXT,
                        Category TEXT,
                        UnitPrice REAL,
                        Quantity INTEGER,
                        Supplier TEXT,
                        Status TEXT)";
        SQLiteCommand cmd = new SQLiteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
