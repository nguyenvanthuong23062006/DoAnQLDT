using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDaoTao
{
    
    internal class CSDLMYSQL
    {
        public static string chuoiKetNoi = "Server=localhost;Database=quanlydt;Uid=root;Pwd=;";
        public static MySqlConnection getKetNoi()
        {
            MySqlConnection conn = new MySqlConnection(chuoiKetNoi);
            
            return conn;
        }
    }
}
