using System;
using System.Data;
using System.Data.SqlClient;
using ToyStore.Models;

namespace ToyStore
{
    /// <summary>Общий контекст EDMX и подключение к существующей базе SQL Server.</summary>
    public static class Core
    {
        private static readonly Lazy<ToyStoreEntities> context =
            new Lazy<ToyStoreEntities>(() => new ToyStoreEntities());

        public static ToyStoreEntities Context => context.Value;

        internal static void WithConnection(Action<SqlConnection> action)
        {
            var connection = (SqlConnection)Context.Database.Connection;
            bool openHere = connection.State != ConnectionState.Open;
            try
            {
                if (openHere)
                    connection.Open();
                action(connection);
            }
            finally
            {
                if (openHere)
                    connection.Close();
            }
        }

        internal static void Dispose()
        {
            if (context.IsValueCreated)
                Context.Dispose();
        }
    }
}
