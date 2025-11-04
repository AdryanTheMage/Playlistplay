using Playlistplay.Services;
using Playlistplay.Models;
using System;
using System.Collections.Generic;

namespace Playlistplay.Menu
{
    public class Menu
    {
        private UsuarioService usuarioService = new UsuarioService();
        private MusicaService musicaService = new MusicaService();
        private PlaylistService playlistService = new PlaylistService();

        public Menu()
        {
            int opcao = -1;
            while (opcao != 0)
            {
                Console.Clear();
                Console.WriteLine(" MENU PRINCIPAL ");
                Console.WriteLine("----------------------");
                Console.WriteLine("1 - Cadastrar usuário");
                Console.WriteLine("2 - Listar usuários");
                Console.WriteLine("3 - Cadastrar música");
                Console.WriteLine("4 - Listar músicas");
                Console.WriteLine("5 - Criar playlist");
                Console.WriteLine("6 - Adicionar música à playlist");
                Console.WriteLine("7 - Buscar playlists por humor");
                Console.WriteLine("8 - Ver duração total da playlist");
                Console.WriteLine("9 - Mostrar top 3 músicas mais adicionadas");
                Console.WriteLine("10 - Remover música da playlist");
                Console.WriteLine("11 - Ver detalhes de uma playlist");
                Console.WriteLine("0 - Sair");
                Console.Write("\nEscolha: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine(" Opção inválida!");
                    Console.ReadKey();
                    continue;
                }

                switch (opcao)
                {
                    case 1: CadastrarUsuario(); break;
                    case 2: ListarUsuarios(); break;
                    case 3: CadastrarMusica(); break;
                    case 4: ListarMusicas(); break;
                    case 5: CriarPlaylist(); break;
                    case 6: AdicionarMusicaNaPlaylist(); break;
                    case 7: BuscarPlaylistsPorHumor(); break;
                    case 8: VerDuracaoTotalPlaylist(); break;
                    case 9: MostrarTop3Musicas(); break;
                    case 10: RemoverMusicaDaPlaylist(); break;
                    case 11: VerDetalhesPlaylist(); break;
                    case 0:
                        Console.WriteLine(" Saindo...");
                        break;
                    default:
                        Console.WriteLine(" Opção inválida!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // 1️⃣ Cadastrar usuário
        private void CadastrarUsuario()
        {
            Console.Clear();
            Console.Write("Nome: ");
            string nome = Console.ReadLine();
            Console.Write("Humor atual: ");
            string humor = Console.ReadLine();

            usuarioService.CadastrarUsuario(new Usuario { Nome = nome, HumorAtual = humor });
            Console.WriteLine(" Usuário cadastrado com sucesso!");
            Console.ReadKey();
        }

        // 2️⃣ Listar usuários
        private void ListarUsuarios()
        {
            Console.Clear();
            var lista = usuarioService.ListarUsuarios();

            if (lista.Count == 0)
                Console.WriteLine(" Nenhum usuário cadastrado ainda.");
            else
            {
                Console.WriteLine("---  Usuários cadastrados ---\n");
                foreach (var u in lista)
                    Console.WriteLine($"ID: {u.Id} | Nome: {u.Nome} | Humor atual: {u.HumorAtual}");
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
        }






        // 3️⃣ Cadastrar música
        private void CadastrarMusica()
        {
            Console.Clear();
            Console.Write("Título: ");
            string titulo = Console.ReadLine();
            Console.Write("Artista: ");
            string artista = Console.ReadLine();
            Console.Write("Gênero: ");
            string genero = Console.ReadLine();
            Console.Write("Duração (min): ");
            double duracao = double.Parse(Console.ReadLine());

            musicaService.CadastrarMusica(new Musica { Titulo = titulo, Artista = artista, Genero = genero, Duracao = duracao });
            Console.WriteLine("✅ Música cadastrada!");
            Console.ReadKey();
        }




        // 4️⃣ Listar músicas (mostra ID)
        private void ListarMusicas()
        {
            Console.Clear();
            var lista = musicaService.ListarMusicas();

            if (lista.Count == 0)
                Console.WriteLine(" Nenhuma música cadastrada.");
            else
            {
                Console.WriteLine("---  Músicas cadastradas ---\n");
                foreach (var m in lista)
                    Console.WriteLine($"ID: {m.Id} | {m.Titulo} - {m.Artista} ({m.Genero}) [{m.Duracao} min]");
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
        }







        // 5️⃣ Criar playlist
        private void CriarPlaylist()
        {
            Console.Clear();
            Console.Write("ID do usuário (criador): ");
            int idUsuario = int.Parse(Console.ReadLine());
            Console.Write("Nome da playlist: ");
            string nome = Console.ReadLine();
            Console.Write("Humor relacionado: ");
            string humor = Console.ReadLine();

            playlistService.CriarPlaylist(new Playlist { IdUsuario = idUsuario, Nome = nome, HumorRelacionado = humor });
            Console.WriteLine(" Playlist criada com sucesso!");
            Console.ReadKey();
        }





        // 6️⃣ Adicionar música à playlist
        private void AdicionarMusicaNaPlaylist()
        {
            Console.Clear();
            Console.Write("ID da playlist: ");
            int idPlaylist = int.Parse(Console.ReadLine());
            Console.Write("ID da música: ");
            int idMusica = int.Parse(Console.ReadLine());

            playlistService.AdicionarMusica(idPlaylist, idMusica);
            Console.WriteLine(" Música adicionada à playlist!");
            Console.ReadKey();
        }








        // 7️⃣ Buscar playlists por humor
        // 7️⃣ Buscar playlists por humor (agora mostra os humores disponíveis)
        private void BuscarPlaylistsPorHumor()
        {
            Console.Clear();

            var humores = playlistService.ListarHumoresDisponiveis();

            if (humores.Count == 0)
            {
                Console.WriteLine(" Nenhuma playlist cadastrada ainda para sugerir humores.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine(" Humores disponíveis:");
            foreach (var h in humores)
                Console.WriteLine($"- {h}");

            Console.Write("\nDigite o humor desejado: ");
            string humor = Console.ReadLine();

            var listas = playlistService.BuscarPorHumor(humor);

            Console.WriteLine($"\n Playlists com humor '{humor}':\n");

            if (listas.Count == 0)
            {
                Console.WriteLine("Nenhuma playlist encontrada para esse humor.");
            }
            else
            {
                foreach (var p in listas)
                {
                    Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Usuário: {p.IdUsuario}");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
        }





        // 8️⃣ Ver duração total da playlist
        private void VerDuracaoTotalPlaylist()
        {
            Console.Clear();
            Console.Write("ID da playlist: ");
            int id = int.Parse(Console.ReadLine());
            double duracao = playlistService.CalcularDuracaoTotal(id);
            Console.WriteLine($"🎵 Duração total da playlist: {duracao} minutos");
            Console.ReadKey();
        }





        // 9️⃣ Mostrar top 3 músicas mais adicionadas
        private void MostrarTop3Musicas()
        {
            Console.Clear();
            var top = playlistService.Top3MusicasMaisAdicionadas();
            Console.WriteLine(" Top 3 músicas mais adicionadas:");
            foreach (var (titulo, qtd) in top)
                Console.WriteLine($"{titulo} — adicionada {qtd}x");
            Console.ReadKey();
        }






        // 🔟 Remover música da playlist
        private void RemoverMusicaDaPlaylist()
        {
            Console.Clear();
            Console.Write("ID da playlist: ");
            int idPlaylist = int.Parse(Console.ReadLine());
            Console.Write("ID da música: ");
            int idMusica = int.Parse(Console.ReadLine());

            playlistService.RemoverMusicaDaPlaylist(idPlaylist, idMusica);
            Console.WriteLine(" Música removida da playlist!");
            Console.ReadKey();
        }





        // 1️⃣1️⃣ Ver detalhes da playlist (criador + músicas)
        private void VerDetalhesPlaylist()
        {
            Console.Clear();
            Console.Write("ID da playlist: ");
            int idPlaylist = int.Parse(Console.ReadLine());

            var detalhes = playlistService.ObterDetalhesPlaylist(idPlaylist);

            if (detalhes == null)
            {
                Console.WriteLine(" Playlist não encontrada!");
            }
            else
            {
                Console.WriteLine($"\n Playlist: {detalhes.Nome}");
                Console.WriteLine($"Criada por: {detalhes.NomeUsuario}");
                Console.WriteLine($"Humor relacionado: {detalhes.HumorRelacionado}");
                Console.WriteLine("\n--- Músicas ---");
                if (detalhes.Musicas.Count == 0)
                    Console.WriteLine("Sem músicas ainda!");
                else
                {
                    foreach (var m in detalhes.Musicas)
                        Console.WriteLine($"ID: {m.Id} | {m.Titulo} - {m.Artista} [{m.Genero}] ({m.Duracao} min)");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
        }
    }
}
