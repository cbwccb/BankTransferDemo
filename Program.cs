using System;
using System.Data.SqlClient;

namespace Demo
{
    internal class Program
    {
        static string URL = "server=.;database = Bank_Demo;uid = sa;pwd = 123456";
        static void Main(string[] args)
        {
            bool res = Transfer(1, 2, 200);
            Console.WriteLine(res? "转账成功" : "转账失败，执行回滚");
        }
        public static bool Transfer(int fromId, int toId, decimal money)
        {
            using (SqlConnection connection = new SqlConnection(URL))
            {
                connection.Open();
                SqlTransaction tran = connection.BeginTransaction();
                try
                {

                    using (SqlCommand cmd = new SqlCommand("",connection))
                    {
                        cmd.Transaction = tran;
                        cmd.CommandText = "update Account set Balance = Balance -  @money where Id = @fromId";
                        cmd.Parameters.AddWithValue("@money", money);
                        cmd.Parameters.AddWithValue("@fromId", fromId);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                        cmd.CommandText = "update Account set Balance = Balance +  @money where Id = @toId";
                        cmd.Parameters.AddWithValue("@money", money);
                        cmd.Parameters.AddWithValue("@toId", toId);
                        cmd.ExecuteNonQuery();
                        tran.Commit();
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    tran.Rollback();
                    return false;
                }
            }
        }
    }
}
