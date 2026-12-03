using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPet.Banco
{
    internal class Banco
    {
        private static string strcnn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lucas\OneDrive\Documentos\Faculdade\CadastroPet\CadastroPet\Banco\BancoPet.mdf;Integrated Security=True";
        public static SqlConnection AbrirBD()
        {
            SqlConnection cnn = new SqlConnection(strcnn);
            cnn.Open();
            return cnn;
        }
    }
}
