using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace BEMS
{
    class koneksisql
    {
        public SqlConnection GetConn()
        {
            SqlConnection Conn = new SqlConnection();
            Conn.ConnectionString = "Data Source = LAPTOP-C97625SH; initial catalog=db_pegawai; integrated security=true";
            return Conn;
        }
    }
}
