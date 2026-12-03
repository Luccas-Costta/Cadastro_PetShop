using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CadastroPet
{
    internal class DaoEspecies : Dao
    {
        protected SqlConnection cnn;

        public DaoEspecies()
        {
        }

        public override string Salvar(object obj)
        {
            Especies aEspecie = (Especies)obj;
            using (cnn = Banco.Banco.AbrirBD())
            using (SqlTransaction tx = cnn.BeginTransaction())
            {
                try
                {
                    int codigo;
                    if (aEspecie.Codigo == 0)
                    {
                        const string sql =
                            "INSERT INTO Especies(Nome, Domestico, DataCad, UltAlt, CodUsu) " +
                            "OUTPUT INSERTED.IDEspecies " +
                            "VALUES(@nome, @domestico, GETDATE(), GETDATE(), @codusu)";
                        using (SqlCommand cmd = new SqlCommand(sql, cnn, tx))
                        {
                            AdicionarParametros(cmd, aEspecie);
                            codigo = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    else
                    {
                        const string sql =
                            "UPDATE Especies SET Nome = @nome, Domestico = @domestico, " +
                            "UltAlt = GETDATE(), CodUsu = @codusu WHERE IDEspecies = @codigo";
                        using (SqlCommand cmd = new SqlCommand(sql, cnn, tx))
                        {
                            AdicionarParametros(cmd, aEspecie);
                            cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = aEspecie.Codigo;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception("Nenhum registro foi atualizado");
                            }
                            codigo = aEspecie.Codigo;
                        }
                    }
                    tx.Commit();
                    aEspecie.Codigo = codigo;
                    return codigo.ToString();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static void AdicionarParametros(SqlCommand cmd, Especies aEspecie)
        {
            cmd.Parameters.Add("@nome", SqlDbType.VarChar, 50).Value = aEspecie.NomeEspecie;
            cmd.Parameters.Add("@domestico", SqlDbType.Bit).Value = aEspecie.Domestico;
            cmd.Parameters.Add("@codusu", SqlDbType.Int).Value = aEspecie.CodigoUsuario;
        }

        public override string Excluir(object obj)
        {
            Especies aEspecie = (Especies)obj;
            try
            {
                using (SqlConnection cnn = Banco.Banco.AbrirBD())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Especies WHERE IDEspecies = @codigo", cnn))
                {
                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = aEspecie.Codigo;
                    cmd.ExecuteNonQuery();
                }
                return null;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "Não é possível excluir: existem categorias vinculadas a esta espécie.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public override string CarregaObj(object obj)
        {
            Especies aEspecie = (Especies)obj;

            const string sql =
                "SELECT IDEspecies, Nome, Domestico, DataCad, UltAlt, CodUsu " +
                "FROM Especies WHERE IDEspecies = @codigo";
            try
            {
                using (SqlConnection cnn = Banco.Banco.AbrirBD())
                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                {
                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = aEspecie.Codigo;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return "Código de Espécie não encontrado";

                        aEspecie.Codigo = dr.GetInt32(dr.GetOrdinal("IDEspecies"));
                        aEspecie.NomeEspecie = dr.GetString(dr.GetOrdinal("Nome"));
                        aEspecie.Domestico = dr.GetBoolean(dr.GetOrdinal("Domestico"));
                        aEspecie.DataCadastro = dr.GetDateTime(dr.GetOrdinal("DataCad"));
                        aEspecie.UltimaAtualizacao = dr.GetDateTime(dr.GetOrdinal("UltAlt"));
                        aEspecie.CodigoUsuario = dr.GetInt32(dr.GetOrdinal("CodUsu"));
                    }
                }
                return "";
            }
            catch (SqlException ex)
            {
                return "Erro de banco de dados: " + ex.Message;
            }
        }

        public override List<Object> Pesquisar(object obj)
        {
            const string sql =
                "SELECT IDEspecies, Nome, Domestico " +
                "FROM Especies ORDER BY Nome";
            var lista = new List<Object>();

            using (SqlConnection cnn = Banco.Banco.AbrirBD())
            using (SqlCommand cmd = new SqlCommand(sql, cnn))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    Especies aEspecie = new Especies();
                    aEspecie.Codigo = Convert.ToInt32(dr["IDEspecies"]);
                    aEspecie.NomeEspecie = dr["Nome"].ToString();
                    aEspecie.Domestico = Convert.ToBoolean(dr["Domestico"]);
                    lista.Add(aEspecie);
                }
            }
            return lista;
        }
    }
}