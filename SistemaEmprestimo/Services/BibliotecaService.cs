using SistemaEmprestimo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEmprestimo.Services
{
    public class BibliotecaService
    {

        private List<Livro> livros = new List<Livro>();
        private List<Usuario> usuarios = new List<Usuario>();
        private List<Emprestimo> empresstimos = new List<Emprestimo>();

        private int livroIdCounter = 1;
        private int usuarioIdCounter = 1;
        private int emprestimoIdCounter = 1;

        public void MenuPrincipal()
        {
            while (true)
            {
                Console.WriteLine("\n ============= Menu biblioteca =============");
                Console.WriteLine("1. Gerenciar livros");
                Console.WriteLine("2. Gerenciar usuários");
                Console.WriteLine("3. Gerenciar empréstimos");
                Console.WriteLine("0. Sair");
                Console.WriteLine("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": MenuLivros(); break;
                    case "2": MenuUsuarios(); break;
                    case "3": MenuEmprestimos(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção valida"); break;
                }

            }
        }

        private void MenuLivros()
        {
            while (true)
            {
                Console.WriteLine("\n ============= Gerenciar livros =============");
                Console.WriteLine("1. Adicionar livro");
                Console.WriteLine("2. Listar livros");
                Console.WriteLine("3. Editar livro");
                Console.WriteLine("4. Excluir livro");
                Console.WriteLine("0. Voltar");
                Console.WriteLine("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarLivro(); break;
                    case "2": ListarLivro(); break;
                    case "3": AtualizarLivro(); break;
                    case "4": RemoverLivro(); break;
                        //case "0": return;
                        //default: Console.WriteLine("Opção valida"); break;
                }

            }
        }

        private void MenuUsuarios()
        {
            while (true)
            {
                Console.WriteLine("\n ============= Gerenciar Usuario =============");
                Console.WriteLine("1. Adicionar Usuarios");
                Console.WriteLine("2. Listar usuarios");
                Console.WriteLine("3. Editar usuario");
                Console.WriteLine("4. Excluir usuarios");
                Console.WriteLine("0. Voltar");
                Console.WriteLine("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarUsuario(); break;
                    case "2": ListarUsuario(); break;
                    case "3": AtualizarUsuario(); break;
                    case "4": RemoverUsuario(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção valida"); break;
                }

            }
        }

        private void MenuEmprestimos()
        {
            while (true)
            {
                Console.WriteLine("\n ============= Gerenciar Empréstimo =============");
                Console.WriteLine("1. Adicionar Epréstimo");
                Console.WriteLine("2. Listar empréstimos");
                Console.WriteLine("3. devolver livro");
                Console.WriteLine("4. Historico de Empréstimos por usuario");
                Console.WriteLine("0. Voltar");
                Console.WriteLine("Escolha: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": AdicionarEmprestimos(); break;
                    case "2": ListarEmprestimosAtivos(); break;
                    case "3": DevolverLivros(); break;
                    case "4": HistoricoEmprestimosUsuario(); break;
                    case "0": return;
                    default: Console.WriteLine("Opção valida"); break;
                }

            }


        }

        private void AdicionarLivro()
        {
            Console.WriteLine("Digite o título do livro: ");
            string titulo = Console.ReadLine();
            Console.WriteLine("Digite o autor do livro: ");
            string autor = Console.ReadLine();
            Livro livro = new Livro
            {
                Id = livroIdCounter++,
                Titulo = titulo,
                Autor = autor
            };
            livros.Add(livro);
            Console.WriteLine("Livro adicionado com sucesso!");

        }

        public void ListarLivro()
        {
            Console.WriteLine("\n ============= Lista de Livros =============");
            foreach (Livro livro in livros)
            {
                Console.WriteLine($"ID: {livro.Id} | Título: {livro.Titulo} | Autor: {livro.Autor} | Disponível: {(livro.Disponivel ? "Sim" : "Não")}");
            }
        }

        public void AtualizarLivro()
        {
            Console.WriteLine("Digite o ID do livro que deseja atualizar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Livro livro = livros.FirstOrDefault(l => l.Id == id);
                if (livro != null)
                {
                    Console.WriteLine("Digite o novo título do livro (deixe em branco para manter o atual): ");
                    string titulo = Console.ReadLine();
                    Console.WriteLine("Digite o novo autor do livro (deixe em branco para manter o atual): ");
                    string autor = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(titulo))
                        livro.Titulo = titulo;
                    if (!string.IsNullOrWhiteSpace(autor))
                        livro.Autor = autor;
                    Console.WriteLine("Livro atualizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Livro não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
        }

        public void RemoverLivro()
        {
            Console.WriteLine("Digite o ID do livro que deseja remover: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Livro livro = livros.FirstOrDefault(l => l.Id == id);
                if (livro != null)
                {
                    livros.Remove(livro);
                    Console.WriteLine("Livro removido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Livro não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
        }

        public void AdicionarUsuario()
        {
            Console.WriteLine("Digite o nome do usuário: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite o email do usuário: ");
            string email = Console.ReadLine();
            Usuario usuario = new Usuario
            {
                Id = usuarioIdCounter++,
                Nome = nome,
                Email = email
            };
            usuarios.Add(usuario);
            Console.WriteLine("Usuário adicionado com sucesso!");

        }

        public void ListarUsuario()
        {
            Console.WriteLine("\n ============= Lista de Usuários =============");
            foreach (Usuario usuario in usuarios)
            {
                Console.WriteLine($"ID: {usuario.Id} | Nome: {usuario.Nome} | Email: {usuario.Email}");
            }
        }

        public void AtualizarUsuario()
        {
            Console.WriteLine("Digite o ID do usuário que deseja atualizar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Usuario usuario = usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    Console.WriteLine("Digite o novo nome do usuário (deixe em branco para manter o atual): ");
                    string nome = Console.ReadLine();
                    Console.WriteLine("Digite o novo email do usuário (deixe em branco para manter o atual): ");
                    string email = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nome))
                        usuario.Nome = nome;
                    if (!string.IsNullOrWhiteSpace(email))
                        usuario.Email = email;
                    Console.WriteLine("Usuário atualizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
        }

        public void RemoverUsuario()
        {
            Console.WriteLine("Digite o ID do usuário que deseja remover: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Usuario usuario = usuarios.FirstOrDefault(u => u.Id == id);
                if (usuario != null)
                {
                    usuarios.Remove(usuario);
                    Console.WriteLine("Usuário removido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }

        }

        //Metodos emprestimos
        public void AdicionarEmprestimos()
        {
            Console.WriteLine("Digite o ID do livro que deseja emprestar: ");
            if (int.TryParse(Console.ReadLine(), out int livroId))
            {
                Livro livro = livros.FirstOrDefault(l => l.Id == livroId);
                if (livro != null && livro.Disponivel)
                {
                    Console.WriteLine("Digite o ID do usuário que deseja emprestar o livro: ");
                    if (int.TryParse(Console.ReadLine(), out int usuarioId))
                    {
                        Usuario usuario = usuarios.FirstOrDefault(u => u.Id == usuarioId);
                        if (usuario != null)
                        {
                            Emprestimo emprestimo = new Emprestimo
                            {
                                Id = emprestimoIdCounter++,
                                LisvroId = livroId,
                                UsuarioId = usuarioId,
                                DataDevolucao = DateTime.Now.AddDays(7) // Prazo de 7 dias para devolução
                            };
                            empresstimos.Add(emprestimo);
                            livro.Disponivel = false;
                            Console.WriteLine("Empréstimo adicionado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Usuário não encontrado.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ID de usuário inválido.");
                    }
                }
                else
                {
                    Console.WriteLine("Livro não encontrado ou indisponível.");
                }
            }
            else
            {
                Console.WriteLine("ID de livro inválido.");
            }
        }

        public void ListarEmprestimosAtivos()
        {
            Console.WriteLine("\n ============= Empréstimos Ativos =============");
            var emprestimosAtivos = empresstimos.Where(e => e.DataDevolucao > DateTime.Now).ToList();
            foreach (Emprestimo emprestimo in emprestimosAtivos)
            {
                Livro livro = livros.FirstOrDefault(l => l.Id == emprestimo.LisvroId);
                Usuario usuario = usuarios.FirstOrDefault(u => u.Id == emprestimo.UsuarioId);
                Console.WriteLine($"ID: {emprestimo.Id} | Livro: {livro?.Titulo} | Usuário: {usuario?.Nome} | Data de Devolução: {emprestimo.DataDevolucao}");
            }
        }

        public void DevolverLivros()
        {
            Console.WriteLine("Digite o ID do empréstimo que deseja devolver: ");
            if (int.TryParse(Console.ReadLine(), out int emprestimoId))
            {
                Emprestimo emprestimo = empresstimos.FirstOrDefault(e => e.Id == emprestimoId);
                if (emprestimo != null)
                {
                    Livro livro = livros.FirstOrDefault(l => l.Id == emprestimo.LisvroId);
                    if (livro != null)
                    {
                        livro.Disponivel = true;
                    }
                    empresstimos.Remove(emprestimo);
                    Console.WriteLine("Livro devolvido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Empréstimo não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID de empréstimo inválido.");
            }
        }

        public void HistoricoEmprestimosUsuario()
        {
            Console.WriteLine("Digite o ID do usuário para ver o histórico de empréstimos: ");
            if (int.TryParse(Console.ReadLine(), out int usuarioId))
            {
                Usuario usuario = usuarios.FirstOrDefault(u => u.Id == usuarioId);
                if (usuario != null)
                {
                    var emprestimosUsuario = empresstimos.Where(e => e.UsuarioId == usuarioId).ToList();
                    Console.WriteLine($"\n ============= Histórico de Empréstimos para {usuario.Nome} =============");
                    foreach (Emprestimo emprestimo in emprestimosUsuario)
                    {
                        Livro livro = livros.FirstOrDefault(l => l.Id == emprestimo.LisvroId);
                        Console.WriteLine($"ID: {emprestimo.Id} | Livro: {livro?.Titulo} | Data de Empréstimo: {emprestimo.MDataEmprestimo} | Data de Devolução: {emprestimo.DataDevolucao}");
                    }
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID de usuário inválido.");
            }
        }
    }
}
