using ProjetoAcesso;
using ProjetoAcesso.Models;

Cadastro cadastro = new Cadastro();
cadastro.Download();

int opcao = -1;

while (opcao != 0)
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("0. Sair");
    Console.WriteLine("1. Cadastrar ambiente");
    Console.WriteLine("2. Consultar ambiente");
    Console.WriteLine("3. Excluir ambiente");
    Console.WriteLine("4. Cadastrar usuário");
    Console.WriteLine("5. Consultar usuário");
    Console.WriteLine("6. Excluir usuário");
    Console.WriteLine("7. Conceder permissão ao usuário");
    Console.WriteLine("8. Revogar permissão do usuário");
    Console.WriteLine("9. Registrar acesso");
    Console.WriteLine("10. Consultar logs");
    Console.Write("Opção: ");

    if (!int.TryParse(Console.ReadLine(), out opcao))
        opcao = -1;

    switch (opcao)
    {
        case 0:
            cadastro.Upload();
            Console.WriteLine("Saindo...");
            break;

        case 1:
            Console.Write("Nome do ambiente: ");
            cadastro.AdicionarAmbiente(new Ambiente { Nome = Console.ReadLine()! });
            break;

        case 2:
            Console.Write("ID do ambiente: ");
            var ambCons = cadastro.PesquisarAmbiente(int.Parse(Console.ReadLine()!));
            Console.WriteLine(ambCons is null ? "Não encontrado." : ambCons);
            break;

        case 3:
            Console.Write("ID do ambiente: ");
            cadastro.RemoverAmbiente(int.Parse(Console.ReadLine()!));
            break;

        case 4:
            Console.Write("Nome do usuário: ");
            cadastro.AdicionarUsuario(new Usuario { Nome = Console.ReadLine()! });
            break;

        case 5:
            Console.Write("ID do usuário: ");
            var user = cadastro.PesquisarUsuario(int.Parse(Console.ReadLine()!));
            Console.WriteLine(user is null ? "Não encontrado." : user);
            break;

        case 6:
            Console.Write("ID do usuário: ");
            cadastro.RemoverUsuario(int.Parse(Console.ReadLine()!));
            break;

        case 7:
            Console.Write("ID do usuário: ");
            int idU = int.Parse(Console.ReadLine()!);
            Console.Write("ID do ambiente: ");
            int idA = int.Parse(Console.ReadLine()!);
            cadastro.ConcederPermissao(idU, idA);
            break;

        case 8:
            Console.Write("ID do usuário: ");
            int idUr = int.Parse(Console.ReadLine()!);
            Console.Write("ID do ambiente: ");
            int idAr = int.Parse(Console.ReadLine()!);
            cadastro.RevogarPermissao(idUr, idAr);
            break;

        case 9:
            Console.Write("ID do usuário: ");
            int u = int.Parse(Console.ReadLine()!);
            Console.Write("ID do ambiente: ");
            int a = int.Parse(Console.ReadLine()!);
            cadastro.RegistrarAcesso(u, a);
            break;

        case 10:
            Console.Write("ID do ambiente: ");
            cadastro.ListarLogs(int.Parse(Console.ReadLine()!));
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
