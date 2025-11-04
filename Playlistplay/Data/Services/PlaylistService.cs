using MySql.Data.MySqlClient;
using Playlistplay.Models;
using System;
using System.Collections.Generic;

namespace Playlistplay.Services
{


    public class PlaylistService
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



  
        public void CriarPlaylist(Playlist playlist)
        {
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand(
                    "INSERT INTO playlists (id_usuario, nome, humor_relacionado) VALUES (@user, @nome, @humor)", conn);
                cmd.Parameters.AddWithValue("@user", playlist.IdUsuario);
                cmd.Parameters.AddWithValue("@nome", playlist.Nome);
                cmd.Parameters.AddWithValue("@humor", playlist.HumorRelacionado);
                cmd.ExecuteNonQuery();
            }
        }





        public void AdicionarMusica(int idPlaylist, int idMusica)
        {
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand(
                    "INSERT INTO playlist_musicas (id_playlist, id_musica) VALUES (@p, @m)", conn);
                cmd.Parameters.AddWithValue("@p", idPlaylist);
                cmd.Parameters.AddWithValue("@m", idMusica);
                cmd.ExecuteNonQuery();
            }
        }





        public List<Playlist> BuscarPorHumor(string humor)
        {
            var lista = new List<Playlist>();
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("SELECT * FROM playlists WHERE humor_relacionado = @h", conn);
                cmd.Parameters.AddWithValue("@h", humor);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Playlist
                    {
                        Id = reader.GetInt32("id"),
                        IdUsuario = reader.GetInt32("id_usuario"),
                        Nome = reader.GetString("nome"),
                        HumorRelacionado = reader.GetString("humor_relacionado")
                    });
                }
            }
            return lista;
        }






        public double CalcularDuracaoTotal(int idPlaylist)
        {
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand(
                    @"SELECT SUM(m.duracao) AS total 
                      FROM playlist_musicas pm 
                      JOIN musicas m ON m.id = pm.id_musica 
                      WHERE pm.id_playlist = @id", conn);
                cmd.Parameters.AddWithValue("@id", idPlaylist);
                var result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDouble(result) : 0;
            }
        }






        public List<(string Titulo, int Quantidade)> Top3MusicasMaisAdicionadas()
        {
            var lista = new List<(string, int)>();
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand(@"
                    SELECT m.titulo, COUNT(pm.id_musica) AS qtd
                    FROM playlist_musicas pm
                    JOIN musicas m ON m.id = pm.id_musica
                    GROUP BY pm.id_musica
                    ORDER BY qtd DESC
                    LIMIT 3;", conn);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add((reader.GetString("titulo"), reader.GetInt32("qtd")));
                }
            }
            return lista;
        }





        public void RemoverMusicaDaPlaylist(int idPlaylist, int idMusica)
        {
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand(
                    "DELETE FROM playlist_musicas WHERE id_playlist = @p AND id_musica = @m", conn);
                cmd.Parameters.AddWithValue("@p", idPlaylist);
                cmd.Parameters.AddWithValue("@m", idMusica);
                cmd.ExecuteNonQuery();
            }
        }
        public class PlaylistDetalhes
        {
            public string Nome { get; set; }
            public string NomeUsuario { get; set; }
            public string HumorRelacionado { get; set; }
            public List<Musica> Musicas { get; set; } = new List<Musica>();
        }

        public PlaylistDetalhes ObterDetalhesPlaylist(int idPlaylist)
        {
            PlaylistDetalhes detalhes = null;

            using (var conn = Conexao.Conectar())
            {
                // Busca playlist + nome do usuário criador
                var cmd = new MySqlCommand(@"
            SELECT p.nome AS playlist_nome, u.nome AS usuario_nome, p.humor_relacionado
            FROM playlists p
            JOIN usuarios u ON u.id = p.id_usuario
            WHERE p.id = @id", conn);
                cmd.Parameters.AddWithValue("@id", idPlaylist);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    detalhes = new PlaylistDetalhes
                    {
                        Nome = reader.GetString("playlist_nome"),
                        NomeUsuario = reader.GetString("usuario_nome"),
                        HumorRelacionado = reader.GetString("humor_relacionado")
                    };
                }

                reader.Close();

                if (detalhes != null)
                {
                    // Busca músicas dessa playlist
                    var cmdMusicas = new MySqlCommand(@"
                SELECT m.id, m.titulo, m.artista, m.genero, m.duracao
                FROM playlist_musicas pm
                JOIN musicas m ON m.id = pm.id_musica
                WHERE pm.id_playlist = @id", conn);
                    cmdMusicas.Parameters.AddWithValue("@id", idPlaylist);

                    var readerMusicas = cmdMusicas.ExecuteReader();
                    while (readerMusicas.Read())
                    {
                        detalhes.Musicas.Add(new Musica
                        {
                            Id = readerMusicas.GetInt32("id"),
                            Titulo = readerMusicas.GetString("titulo"),
                            Artista = readerMusicas.GetString("artista"),
                            Genero = readerMusicas.GetString("genero"),
                            Duracao = readerMusicas.GetDouble("duracao")
                        });
                    }
                    readerMusicas.Close();
                }
            }

            return detalhes;
        }

        public List<string> ListarHumoresDisponiveis()
        {
            var humores = new List<string>();

            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("SELECT DISTINCT humor_relacionado FROM playlists WHERE humor_relacionado IS NOT NULL AND humor_relacionado <> ''", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    humores.Add(reader.GetString("humor_relacionado"));
                }
            }

            return humores;
        }



        // (Extra) Listar playlists existentes
        public List<Playlist> ListarPlaylists()
        {
            var lista = new List<Playlist>();
            using (var conn = Conexao.Conectar())
            {
                var cmd = new MySqlCommand("SELECT * FROM playlists", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new Playlist
                    {
                        Id = reader.GetInt32("id"),
                        IdUsuario = reader.GetInt32("id_usuario"),
                        Nome = reader.GetString("nome"),
                        HumorRelacionado = reader.GetString("humor_relacionado")
                    });
                }
            }
            return lista;
        }
    }
}
