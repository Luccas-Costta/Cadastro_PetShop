using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CadastroPet
{
    internal class DaoPets : Dao
    {
        protected SqlConnection cnn;

        public DaoPets()
        {
        }

        public override string Salvar(object obj)
        {
            Pets oPet = (Pets)obj;
            using (cnn = Banco.Banco.AbrirBD())
            using (SqlTransaction tx = cnn.BeginTransaction())
            {
                try
                {
                    int codigo;
                    if (oPet.Codigo == 0)
                    {
                        const string sql =
                            "INSERT INTO Pet(IDCategoria, NomePet, Nascimento, Sexo, Raca, Cor, Peso, Altura, Mae) " +
                            "OUTPUT INSERTED.IDPet " +
                            "VALUES(@idcategoria, @nome, @nascimento, @sexo, @raca, @cor, @peso, @altura, @mae)";
                        using (SqlCommand cmd = new SqlCommand(sql, cnn, tx))
                        {
                            AdicionarParametros(cmd, oPet);
                            codigo = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    else
                    {
                        const string sql =
                            "UPDATE Pet SET IDCategoria = @idcategoria, NomePet = @nome, Nascimento = @nascimento, " +
                            "Sexo = @sexo, Raca = @raca, Cor = @cor, Peso = @peso, Altura = @altura, Mae = @mae " +
                            "WHERE IDPet = @codigo";
                        using (SqlCommand cmd = new SqlCommand(sql, cnn, tx))
                        {
                            AdicionarParametros(cmd, oPet);
                            cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = oPet.Codigo;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception("Nenhum registro foi atualizado");
                            }
                            codigo = oPet.Codigo;
                        }
                    }
                    tx.Commit();
                    oPet.Codigo = codigo;
                    return codigo.ToString();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static void AdicionarParametros(SqlCommand cmd, Pets oPet)
        {
            cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = oPet.ACategoria.Codigo;
            cmd.Parameters.Add("@nome", SqlDbType.VarChar, 50).Value = oPet.NomePet;

            // Nascimento é string na classe; converte para data (ou NULL se vazio/inválido)
            object nasc = DBNull.Value;
            if (DateTime.TryParse(oPet.Nascimento, out DateTime dt))
                nasc = dt;
            cmd.Parameters.Add("@nascimento", SqlDbType.Date).Value = nasc;

            cmd.Parameters.Add("@sexo", SqlDbType.Char, 1).Value = oPet.Sexo.ToString();
            cmd.Parameters.Add("@raca", SqlDbType.VarChar, 50).Value = oPet.Raca ?? "";
            cmd.Parameters.Add("@cor", SqlDbType.VarChar, 30).Value = oPet.Cor ?? "";

            SqlParameter peso = cmd.Parameters.Add("@peso", SqlDbType.Decimal);
            peso.Precision = 6;
            peso.Scale = 2;
            peso.Value = Convert.ToDecimal(oPet.Peso);

            SqlParameter altura = cmd.Parameters.Add("@altura", SqlDbType.Decimal);
            altura.Precision = 5;
            altura.Scale = 2;
            altura.Value = Convert.ToDecimal(oPet.Altura);

            cmd.Parameters.Add("@mae", SqlDbType.VarChar, 50).Value = oPet.Mae ?? "";
        }

        public override string Excluir(object obj)
        {
            Pets oPet = (Pets)obj;
            try
            {
                using (SqlConnection cnn = Banco.Banco.AbrirBD())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Pet WHERE IDPet = @codigo", cnn))
                {
                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = oPet.Codigo;
                    cmd.ExecuteNonQuery();
                }
                return null;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "Não é possível excluir: existem registros vinculados a este pet.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        private const string SqlBase =
            "SELECT p.IDPet, p.IDCategoria, p.NomePet, p.Nascimento, p.Sexo, p.Raca, p.Cor, " +
            "       p.Peso, p.Altura, p.Mae, " +
            "       c.Nome AS NomeCategoria, c.IDEspecie, e.Nome AS NomeEspecie " +
            "FROM Pet AS p " +
            "INNER JOIN Categoria AS c ON c.IDCategoria = p.IDCategoria " +
            "INNER JOIN Especies  AS e ON e.IDEspecies  = c.IDEspecie ";

        public override string CarregaObj(object obj)
        {
            Pets oPet = (Pets)obj;
            try
            {
                using (SqlConnection cnn = Banco.Banco.AbrirBD())
                using (SqlCommand cmd = new SqlCommand(SqlBase + "WHERE p.IDPet = @codigo", cnn))
                {
                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = oPet.Codigo;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return "Código de Pet não encontrado";

                        PreencherPet(oPet, dr);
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
            var lista = new List<Object>();

            using (SqlConnection cnn = Banco.Banco.AbrirBD())
            using (SqlCommand cmd = new SqlCommand(SqlBase + "ORDER BY p.NomePet", cnn))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    Pets oPet = new Pets();
                    PreencherPet(oPet, dr);
                    lista.Add(oPet);
                }
            }
            return lista;
        }

        private static string LerTexto(SqlDataReader dr, string coluna)
        {
            int i = dr.GetOrdinal(coluna);
            return dr.IsDBNull(i) ? "" : dr.GetString(i);
        }

        private static void PreencherPet(Pets oPet, SqlDataReader dr)
        {
            oPet.Codigo = dr.GetInt32(dr.GetOrdinal("IDPet"));
            oPet.NomePet = dr.GetString(dr.GetOrdinal("NomePet"));

            int iNasc = dr.GetOrdinal("Nascimento");
            oPet.Nascimento = dr.IsDBNull(iNasc) ? "" : dr.GetDateTime(iNasc).ToString("dd/MM/yyyy");

            string sexo = LerTexto(dr, "Sexo");
            oPet.Sexo = sexo.Length > 0 ? sexo[0] : ' ';

            oPet.Raca = LerTexto(dr, "Raca");
            oPet.Cor = LerTexto(dr, "Cor");
            oPet.Peso = Convert.ToDouble(dr["Peso"]);
            oPet.Altura = Convert.ToDouble(dr["Altura"]);
            oPet.Mae = LerTexto(dr, "Mae");

            oPet.ACategoria = new Categoria();
            oPet.ACategoria.Codigo = dr.GetInt32(dr.GetOrdinal("IDCategoria"));
            oPet.ACategoria.NomeCategoria = dr.GetString(dr.GetOrdinal("NomeCategoria"));

            oPet.ACategoria.AEspecie = new Especies();
            oPet.ACategoria.AEspecie.Codigo = dr.GetInt32(dr.GetOrdinal("IDEspecie"));
            oPet.ACategoria.AEspecie.NomeEspecie = dr.GetString(dr.GetOrdinal("NomeEspecie"));
        }
    }
}