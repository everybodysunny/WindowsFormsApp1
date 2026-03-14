using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;

namespace WindowsFormsApp1
{
    /// <summary>
    /// SQLite 数据库管理类
    /// </summary>
    public class DataManager
    {
        private string dbPath;
        private string connectionString;

        public DataManager()
        {
            // 数据库文件路径
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            dbPath = Path.Combine(dataFolder, "AppData.db");
            connectionString = $"Data Source={dbPath};Version=3;";

            // 初始化数据库
            InitializeDatabase();
        }

        /// <summary>
        /// 初始化数据库，创建表结构（如果不存在）
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // 检查表是否存在
                    string checkTableSql = "SELECT name FROM sqlite_master WHERE type='table' AND name='ProductData'";
                    bool tableExists = false;
                    using (var command = new SQLiteCommand(checkTableSql, connection))
                    {
                        var result = command.ExecuteScalar();
                        tableExists = (result != null);
                    }

                    if (tableExists)
                    {
                        // 检查是否需要迁移（是否存在旧字段ProductClearance或TestResult）
                        string checkColumnSql = "PRAGMA table_info(ProductData)";
                        bool hasOldColumns = false;
                        
                        using (var command = new SQLiteCommand(checkColumnSql, connection))
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string colName = reader["name"].ToString();
                                    if (colName == "ProductClearance" || colName == "TestResult")
                                    {
                                        hasOldColumns = true;
                                        break;
                                    }
                                }
                            }
                        }

                        // 如果有旧字段，删除表并重建
                        if (hasOldColumns)
                        {
                            string dropTableSql = "DROP TABLE ProductData";
                            using (var command = new SQLiteCommand(dropTableSql, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                            tableExists = false;
                        }
                    }

                    if (!tableExists)
                    {
                        // 创建新表（包含PLC数据字段）
                        string createTableSql = @"
                            CREATE TABLE ProductData (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                QRCode TEXT NOT NULL,
                                ProductName TEXT,
                                PLCData REAL DEFAULT -1,
                                TestDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                                Remarks TEXT
                            );
                        ";

                        using (var command = new SQLiteCommand(createTableSql, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // 检查是否存在PLCData字段，如果不存在则添加
                        string checkColumnSql = "PRAGMA table_info(ProductData)";
                        bool hasPLCDataColumn = false;
                        
                        using (var command = new SQLiteCommand(checkColumnSql, connection))
                        {
                            using (var reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string colName = reader["name"].ToString();
                                    if (colName == "PLCData")
                                    {
                                        hasPLCDataColumn = true;
                                        break;
                                    }
                                }
                            }
                        }

                        // 如果没有PLCData字段，添加它
                        if (!hasPLCDataColumn)
                        {
                            string addColumnSql = "ALTER TABLE ProductData ADD COLUMN PLCData REAL DEFAULT -1";
                            using (var command = new SQLiteCommand(addColumnSql, connection))
                            {
                                command.ExecuteNonQuery();
                            }
                        }
                    }

                    // 创建索引（如果不存在）
                    string createIndexSql = @"
                        CREATE INDEX IF NOT EXISTS idx_qrcode ON ProductData(QRCode);
                        CREATE INDEX IF NOT EXISTS idx_testdate ON ProductData(TestDate);
                    ";

                    using (var command = new SQLiteCommand(createIndexSql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"初始化数据库失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 插入数据（包含PLC数据）
        /// </summary>
        /// <param name="qrCode">二维码</param>
        /// <param name="productName">产品名称</param>
        /// <param name="plcData">PLC数据（默认-1表示未校验）</param>
        /// <param name="remarks">备注</param>
        public bool InsertData(string qrCode, string productName, double plcData = -1, string remarks = "")
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string insertSql = @"
                        INSERT INTO ProductData (QRCode, ProductName, PLCData, TestDate, Remarks)
                        VALUES (@QRCode, @ProductName, @PLCData, @TestDate, @Remarks)
                    ";

                    using (var command = new SQLiteCommand(insertSql, connection))
                    {
                        command.Parameters.AddWithValue("@QRCode", qrCode);
                        command.Parameters.AddWithValue("@ProductName", productName ?? "");
                        command.Parameters.AddWithValue("@PLCData", plcData);
                        command.Parameters.AddWithValue("@TestDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        command.Parameters.AddWithValue("@Remarks", remarks ?? "");

                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"插入数据失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 查询所有数据
        /// </summary>
        public DataTable GetAllData()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM ProductData ORDER BY TestDate DESC";
                    using (var adapter = new SQLiteDataAdapter(sql, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"查询数据失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 按条件查询数据（通用搜索）
        /// </summary>
        public DataTable SearchData(string keyword)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"SELECT * FROM ProductData 
                                  WHERE QRCode LIKE @keyword 
                                     OR ProductName LIKE @keyword
                                  ORDER BY TestDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@keyword", $"%{keyword}%");

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"搜索数据失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 按二维码查询
        /// </summary>
        public DataTable SearchByQRCode(string qrCode)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"SELECT * FROM ProductData 
                                  WHERE QRCode LIKE @qrCode
                                  ORDER BY TestDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@qrCode", $"%{qrCode}%");

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"按二维码搜索失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 按产品名称查询
        /// </summary>
        public DataTable SearchByProductName(string productName)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"SELECT * FROM ProductData 
                                  WHERE ProductName LIKE @productName
                                  ORDER BY TestDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@productName", $"%{productName}%");

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"按产品名称搜索失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 按时间范围查询
        /// </summary>
        public DataTable SearchByDateRange(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"SELECT * FROM ProductData 
                                  WHERE DATE(TestDate) BETWEEN DATE(@startDate) AND DATE(@endDate)
                                  ORDER BY TestDate DESC";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@startDate", startDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@endDate", endDate.ToString("yyyy-MM-dd"));

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"按时间范围搜索失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 更新数据（包含PLC数据）
        /// </summary>
        public bool UpdateData(int id, string qrCode, string productName, double plcData = -1, string remarks = "")
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"UPDATE ProductData 
                                  SET QRCode = @QRCode, 
                                      ProductName = @ProductName, 
                                      PLCData = @PLCData,
                                      Remarks = @Remarks 
                                  WHERE Id = @Id";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@QRCode", qrCode);
                        command.Parameters.AddWithValue("@ProductName", productName ?? "");
                        command.Parameters.AddWithValue("@PLCData", plcData);
                        command.Parameters.AddWithValue("@Remarks", remarks ?? "");

                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"更新数据失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        public bool DeleteData(int id)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM ProductData WHERE Id = @Id";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"删除数据失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 获取数据统计信息
        /// </summary>
        public (int totalCount, int todayCount) GetStatistics()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // 总数
                    string totalSql = "SELECT COUNT(*) FROM ProductData";
                    int totalCount = 0;
                    using (var command = new SQLiteCommand(totalSql, connection))
                    {
                        totalCount = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // 今日数据
                    string todaySql = "SELECT COUNT(*) FROM ProductData WHERE DATE(TestDate) = DATE('now')";
                    int todayCount = 0;
                    using (var command = new SQLiteCommand(todaySql, connection))
                    {
                        todayCount = Convert.ToInt32(command.ExecuteScalar());
                    }

                    return (totalCount, todayCount);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取统计信息失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 清空所有数据
        /// </summary>
        public bool ClearAllData()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM ProductData";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"清空数据失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 综合查询：支持时间范围、关键字的组合查询
        /// 关键字为空时：按时间范围查询所有数据
        /// 关键字不为空时：按时间范围+关键字（匹配二维码或产品名称）查询
        /// </summary>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <param name="keyword">关键字（可选，匹配二维码或产品名称）</param>
        /// <returns>查询结果</returns>
        public DataTable SearchDataAdvanced(DateTime? startDate, DateTime? endDate, string keyword)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    StringBuilder sqlBuilder = new StringBuilder("SELECT * FROM ProductData WHERE 1=1");
                    List<SQLiteParameter> parameters = new List<SQLiteParameter>();

                    // 添加时间范围条件
                    if (startDate.HasValue && endDate.HasValue)
                    {
                        sqlBuilder.Append(" AND DATE(TestDate) BETWEEN DATE(@startDate) AND DATE(@endDate)");
                        parameters.Add(new SQLiteParameter("@startDate", startDate.Value.ToString("yyyy-MM-dd")));
                        parameters.Add(new SQLiteParameter("@endDate", endDate.Value.ToString("yyyy-MM-dd")));
                    }

                    // 添加关键字条件（使用OR逻辑：匹配二维码或产品名称）
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        sqlBuilder.Append(" AND (QRCode LIKE @keyword OR ProductName LIKE @keyword)");
                        parameters.Add(new SQLiteParameter("@keyword", $"%{keyword.Trim()}%"));
                    }

                    sqlBuilder.Append(" ORDER BY TestDate DESC");

                    using (var command = new SQLiteCommand(sqlBuilder.ToString(), connection))
                    {
                        command.Parameters.AddRange(parameters.ToArray());

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"综合查询失败：{ex.Message}");
            }
        }
    }
}
