using MySql.Data.MySqlClient;
using Playlistplay.Models;

namespace Playlistplay.Services
{
    public class UsuarioService
    {
        public class Conexao
        {
            private static readonly string _conexao =
     "Server=localhost;Port=3306;Database=playlistdb;User ID=root;Password=;AllowPublicKeyRetrieval=True";

            public static MySqlConnection Conectar()
            {
                var conexao = new MySqlConnection(_conexao);
                conexao.Open();
                return conexao;
            }
        }
        public void CadastrarUsuario(Usuario usuario)
        {
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("INSERT INTO usuarios (nome, humor_atual) VALUES (@nome, @humor)", conn);
                cmd.Parameters.AddWithValue("@nome", usuario.Nome);
                cmd.Parameters.AddWithValue("@humor", usuario.HumorAtual);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ListarUsuarios()
        {
            var lista = new List<Usuario>();
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("SELECT * FROM usuarios", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Usuario
                    {
                        Id = reader.GetInt32("id"),
                        Nome = reader.GetString("nome"),
                        HumorAtual = reader.GetString("humor_atual")
                    });
                }
            }
            return lista;
        }
    }
}
