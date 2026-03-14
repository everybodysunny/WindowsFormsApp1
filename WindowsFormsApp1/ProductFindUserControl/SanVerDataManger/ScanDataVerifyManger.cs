using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.ProductFindUserControl.SanVerDataManger
{
    public class ScanDataVerifyManger
    {
        private  string connectionString;
        public ScanDataVerifyManger()
        {
          string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }
            string dbPath = Path.Combine(dataFolder, "AppData.db");
            //数据库完整路径
            connectionString = $"Data Source={dbPath};Version=3;";
            // 初始化表
            InitializeTable();

        }
         // 初始化表（如果不存在则创建）
        private void InitializeTable()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS ProductVerifyRule (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductName TEXT NOT NULL,
                        StartPosition INTEGER NOT NULL,
                        EndPosition INTEGER NOT NULL,
                        ExpectedValue TEXT NOT NULL,
                        Description TEXT,
                        IsEnabled INTEGER DEFAULT 1,
                        CreateTime DATETIME DEFAULT CURRENT_TIMESTAMP
                    );
                ";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 查询所有校验规则
        /// </summary>
        /// <returns>返回包含所有规则的 DataTable</returns>
        public DataTable GetAllRules()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        Id,
                        ProductName,
                        StartPosition,
                        EndPosition,
                        ExpectedValue,
                        Description,
                        IsEnabled
                    FROM ProductVerifyRule
                    ORDER BY Id DESC
                ";
                using (var adapter = new SQLiteDataAdapter(sql, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        /// <summary>
        /// 根据产品名称搜索校验规则
        /// </summary>
        /// <param name="productName">产品名称（支持模糊搜索）</param>
        /// <returns>返回匹配的规则</returns>
        public DataTable SearchByProductName(string productName)
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        Id,
                        ProductName,
                        StartPosition,
                        EndPosition,
                        ExpectedValue,
                        Description,
                        IsEnabled
                    FROM ProductVerifyRule
                    WHERE ProductName LIKE @ProductName
                    ORDER BY Id DESC
                ";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    // 使用 % 实现模糊搜索
                    cmd.Parameters.AddWithValue("@ProductName", "%" + productName + "%");
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// 插入新的校验规则
        /// </summary>
        public bool InsertRule(string productName, int startPosition, int endPosition, string expectedValue, string description)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO ProductVerifyRule (ProductName, StartPosition, EndPosition, ExpectedValue, Description)
                        VALUES (@ProductName, @StartPosition, @EndPosition, @ExpectedValue, @Description)
                    ";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductName", productName);
                        cmd.Parameters.AddWithValue("@StartPosition", startPosition);
                        cmd.Parameters.AddWithValue("@EndPosition", endPosition);
                        cmd.Parameters.AddWithValue("@ExpectedValue", expectedValue);
                        cmd.Parameters.AddWithValue("@Description", description ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 更新校验规则
        /// </summary>
        public bool UpdateRule(int id, string productName, int startPosition, int endPosition, string expectedValue, string description)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        UPDATE ProductVerifyRule 
                        SET ProductName = @ProductName, 
                            StartPosition = @StartPosition, 
                            EndPosition = @EndPosition, 
                            ExpectedValue = @ExpectedValue, 
                            Description = @Description
                        WHERE Id = @Id
                    ";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@ProductName", productName);
                        cmd.Parameters.AddWithValue("@StartPosition", startPosition);
                        cmd.Parameters.AddWithValue("@EndPosition", endPosition);
                        cmd.Parameters.AddWithValue("@ExpectedValue", expectedValue);
                        cmd.Parameters.AddWithValue("@Description", description ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 删除校验规则
        /// </summary>
        public bool DeleteRule(int id)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM ProductVerifyRule WHERE Id = @Id";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
