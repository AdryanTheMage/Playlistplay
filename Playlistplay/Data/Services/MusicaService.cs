using MySql.Data.MySqlClient;
using Playlistplay.Models;




namespace Playlistplay.Services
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



    public class MusicaService
    {

        public void CadastrarMusica(Musica musica)
        {
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("INSERT INTO musicas (titulo, artista, genero, duracao) VALUES (@titulo, @artista, @genero, @duracao)", conn);
                cmd.Parameters.AddWithValue("@titulo", musica.Titulo);
                cmd.Parameters.AddWithValue("@artista", musica.Artista);
                cmd.Parameters.AddWithValue("@genero", musica.Genero);
                cmd.Parameters.AddWithValue("@duracao", musica.Duracao);
                cmd.ExecuteNonQuery();
            }
        }




        public List<Musica> ListarMusicas()
        {
            var lista = new List<Musica>();
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("SELECT * FROM musicas", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Musica
                    {
                        Id = reader.GetInt32("id"),
                        Titulo = reader.GetString("titulo"),
                        Artista = reader.GetString("artista"),
                        Genero = reader.GetString("genero"),
                        Duracao = reader.GetDouble("duracao")
                    });
                }
            }
            return lista;
        }
    }
}
