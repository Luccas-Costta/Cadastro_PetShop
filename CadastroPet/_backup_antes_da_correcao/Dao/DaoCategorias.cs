using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CadastroPet
{
    internal class DaoCategoria : Dao
    {
        protected SqlConnection cnn;

        public DaoCategoria()
        {
        }

        public override string Salvar(object obj)
        {
            Categoria aCategoria = (Categoria)obj;
            using (cnn = Banco.Banco.AbrirBD())
            using (SqlTransaction tx = cnn.BeginTransaction())
            {
                try
                {
                    int codigo;
                    if (aCategoria.Codigo == 0)
                    {
                        const string sql =
                            "INSERT INTO Categoria(IDEspecie, Nome, PesoMedio, AlturaMedia, DataCad, UltAlt, CodUsu) " +
                            "OUTPUT INSERTED.IDCategoria " +
                            "VALUES(@idespecie, @nome, @pesomedio, @alturamedia, GETDATE(), GETDATE(), @codusu)";
                        using (SqlCommand cmd = new SqlCommand(sql, cnn, tx))
                        {
                            AdicionarParametros(cmd, aCategoria);
                            codigo = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    else
                    {
                        const string sql =
                            "UPDATE Categoria SET IDEspecie = @idespecie, Nome = @nome, " +
                            "PesoMedio = @pesomedio, AlturaMedia = @alturamedia, " +
                            "UltAlt = GETDATE(), CodUsu = @codusu WHERE IDCategoria = @codigo";
                        using (SqlCommand cmd = new SqlCommand(sql, cnn, tx))
                        {
                            AdicionarParametros(cmd, aCategoria);
                            cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = aCategoria.Codigo;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception("Nenhum registro foi atualizado");
                            }
                            codigo = aCategoria.Codigo;
                        }
                    }
                    tx.Commit();
                    aCategoria.Codigo = codigo;
                    return codigo.ToString();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static void AdicionarParametros(SqlCommand cmd, Categoria aCategoria)
        {
            cmd.Parameters.Add("@idespecie", SqlDbType.Int).Value = aCategoria.AEspecie.Codigo;
            cmd.Parameters.Add("@nome", SqlDbType.VarChar, 50).Value = aCategoria.NomeCategoria;

            SqlParameter peso = cmd.Parameters.Add("@pesomedio", SqlDbType.Decimal);
            peso.Precision = 6;
            peso.Scale = 2;
            peso.Value = Convert.ToDecimal(aCategoria.PesoMedio);

            SqlParameter altura = cmd.Parameters.Add("@alturamedia", SqlDbType.Decimal);
            altura.Precision = 5;
            altura.Scale = 2;
            altura.Value = Convert.ToDecimal(aCategoria.AlturaMedia);

            cmd.Parameters.Add("@codusu", SqlDbType.Int).Value = aCategoria.CodigoUsuario;
        }

        public override string Excluir(object obj)
        {
            Categoria aCategoria = (Categoria)obj;
            try
            {
                using (SqlConnection cnn = Banco.Banco.AbrirBD())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Categoria WHERE IDCategoria = @codigo", cnn))
                {
                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = aCategoria.Codigo;
                    cmd.ExecuteNonQuery();
                }
                return null;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "Não é possível excluir: existem pets vinculados a esta categoria.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public override string CarregaObj(object obj)
        {
            Categoria aCategoria = (Categoria)obj;

            const string sql =
                "SELECT c.IDCategoria, c.IDEspecie, c.Nome, c.PesoMedio, c.AlturaMedia, " +
                "       c.DataCad, c.UltAlt, c.CodUsu, e.Nome AS NomeEspecie " +
                "FROM Categoria AS c " +
                "INNER JOIN Especies AS e ON e.IDEspecies = c.IDEspecie " +
                "WHERE c.IDCategoria = @codigo";
            try
            {
                using (SqlConnection cnn = Banco.Banco.AbrirBD())
                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                {
                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = aCategoria.Codigo;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return "Código de Categoria não encontrado";

                        aCategoria.Codigo = dr.GetInt32(dr.GetOrdinal("IDCategoria"));
                        aCategoria.NomeCategoria = dr.GetString(dr.GetOrdinal("Nome"));
                        aCategoria.PesoMedio = (float)dr.GetDecimal(dr.GetOrdinal("PesoMedio"));
                        aCategoria.AlturaMedia = (float)dr.GetDecimal(dr.GetOrdinal("AlturaMedia"));
                        aCategoria.DataCadastro = dr.GetDateTime(dr.GetOrdinal("DataCad"));
                        aCategoria.UltimaAtualizacao = dr.GetDateTime(dr.GetOrdinal("UltAlt"));
                        aCategoria.CodigoUsuario = dr.GetInt32(dr.GetOrdinal("CodUsu"));

                        aCategoria.AEspecie = new Especies();
                        aCategoria.AEspecie.Codigo = dr.GetInt32(dr.GetOrdinal("IDEspecie"));
                        aCategoria.AEspecie.NomeEspecie = dr.GetString(dr.GetOrdinal("NomeEspecie"));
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
                "SELECT c.IDCategoria, c.IDEspecie, c.Nome, c.PesoMedio, c.AlturaMedia, e.Nome AS NomeEspecie " +
                "FROM Categoria AS c " +
                "INNER JOIN Especies AS e ON e.IDEspecies = c.IDEspecie " +
                "ORDER BY c.Nome";
            var lista = new List<Object>();

            using (SqlConnection cnn = Banco.Banco.AbrirBD())
            using (SqlCommand cmd = new SqlCommand(sql, cnn))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    Categoria aCategoria = new Categoria();
                    aCategoria.Codigo = Convert.ToInt32(dr["IDCategoria"]);
                    aCategoria.NomeCategoria = dr["Nome"].ToString();
                    aCategoria.PesoMedio = Convert.ToSingle(dr["PesoMedio"]);
                    aCategoria.AlturaMedia = Convert.ToSingle(dr["AlturaMedia"]);


                    aCategoria.AEspecie = new Especies();
                    aCategoria.AEspecie.Codigo = Convert.ToInt32(dr["IDEspecie"]);
                    aCategoria.AEspecie.NomeEspecie = dr["NomeEspecie"].ToString();

                    lista.Add(aCategoria);
                }
            }
            return lista;
        }
    }
}