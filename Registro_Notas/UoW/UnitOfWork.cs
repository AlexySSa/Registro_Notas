using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Registro_Notas.UoW
{
    public class UnitOfWork : IDisposable
    {
        public SqlConnection Connection { get; }
        public SqlTransaction Transaction { get; private set; }

        public UnitOfWork()
        {
            var cs = ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            Connection = new SqlConnection(cs);
            Connection.Open();
        }

        public void Begin()
        {
            Transaction = Connection.BeginTransaction(IsolationLevel.ReadCommitted);
        }

        public void Commit()
        {
            Transaction?.Commit();
            Transaction = null;
        }

        public void Rollback()
        {
            Transaction?.Rollback();
            Transaction = null;
        }

        public void Dispose()
        {
            try
            {
                Transaction?.Dispose();
            }
            catch { }

            if (Connection.State != ConnectionState.Closed)
                Connection.Close();

            Connection.Dispose();
        }
    }
}
