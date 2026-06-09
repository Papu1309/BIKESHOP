using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIKESHOP.Model
{
    internal class ConnectionString
    {
        private static DEMO22KABEntities _db;

        public static DEMO22KABEntities db
        {
            get
            {
                if (_db == null)
                {
                    try
                    {
                        _db = new DEMO22KABEntities();
                        // Проверяем, что БД отвечает
                        _db.Database.Connection.Open();
                        _db.Database.Connection.Close();
                    }
                    catch (Exception ex)
                    {
                        System.Windows.MessageBox.Show($"Ошибка подключения к БД: {ex.Message}\nПроверьте строку подключения в App.config");
                        throw;
                    }
                }
                return _db;
            }
        }
    }
}
