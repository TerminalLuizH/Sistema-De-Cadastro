using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration.Internal;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Data.SqlClient;
using ZstdSharp.Unsafe;
using Org.BouncyCastle.Crypto.Digests;
using System.Net.Mail;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using LoginSystem.Models;
using LoginSystem.Services;
namespace LoginSystem.UI;

public class Cadastro
{

    static private UsuarioDataAccess _datauser = new UsuarioDataAccess();


    public Cadastro(UsuarioDataAccess user)
    {
        _datauser = user;
    }


    public static void Main(string[] args)
    {

        Entrar();


    }

    public static void Entrar()
    {

    inicio:
        menu();
        string nome;
        string senha;
        string email;
        string resposta;




        resposta = Console.ReadLine();
        Usuario u = new Usuario("", "", "");

    Login:
        if (resposta == "1")
        {
            Console.Clear();
            Console.WriteLine("Login(Email): ");
            email = Console.ReadLine();

            Console.WriteLine("Senha: ");
            senha = LerSenha();
            if (_datauser.LoginValido(email, senha))
            {
                Console.WriteLine("Os dados estão corretos!");
                goto inicio;
            }
            else
            {
                Console.WriteLine("Os dados estão incorretos");
                goto Login;
            }



        }
        else if (resposta == "2")
        {
            Console.Clear();
            Console.WriteLine("Nome Completo: \n");
            nome = Console.ReadLine();

        inserirEmailNovamente:
            
            Console.WriteLine("Insira seu email: \n");
            email = Console.ReadLine();


            if (_datauser.EmailExiste(email))
            {
                Console.WriteLine("Email existente, tente de novo!\n");
                goto inserirEmailNovamente;
            }
            if (formatoDoEmailValido(email))
            {
                Console.WriteLine("Email valido!\n");
            }
            else
            {
                Console.WriteLine("formato de email invalido!\n");
                goto inserirEmailNovamente;
            }


        inserirSenhaNovamente:

            Console.WriteLine("Senha: ");
            senha = LerSenha();

            if (_datauser.SenhaExiste(senha))
            {
                Console.WriteLine("A senha existe, tente de novo!");
                goto inserirSenhaNovamente;
            }
            if (SenhaValida(senha))
            {
                Console.WriteLine("Senha muito forte!");
            }
            else
            {
                Console.WriteLine("Senha de usuario invalida!");
                goto inserirSenhaNovamente;
            }


            Usuario user = new Usuario(senha, email, nome);
            cadastrar(user);
            Console.Clear();
            goto inicio;


        }
    }

    static void cadastrar(Usuario usuario)
    {
        _datauser.inserirDadosDoUsuario(usuario);

    }

    static void menu()
    {
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("\r\n░█████╗░░█████╗░██████╗░░█████╗░░██████" +
            "╗████████╗██████╗░░█████╗░██████╗░░░░░░░░██████╗███████╗\r\n██" +
            "╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔══█" +
            "█╗░░░░░░██╔════╝██╔════╝\r\n██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██" +
            "║░░░██████╔╝███████║██████╔╝█████╗╚█████╗░█████╗░░\r\n██║░░██╗██╔══██║██║░░██║██" +
            "╔══██║░╚═══██╗░░░██║░░░██╔══██╗██╔══██║██╔══██╗╚════╝░╚═══██╗██╔══╝░░\r\n╚█████╔╝" +
            "██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║██║░░██║██║░░██║░░░░░░██████╔╝█████" +
            "██╗\r\n░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░░╚═╝░░░░░░" +
            "╚═════╝░╚══════╝\n");
        Console.WriteLine("1-Para entrar \n\n2- Para cadastrar\n");
    }

    static bool SenhaValida(string senha)
    {
        if (senha.Length < 8)
            return false;

        bool temMaiuscula = false;
        bool temMinuscula = false;
        bool temNumero = false;

        foreach (char c in senha)
        {
            if (!char.IsLetterOrDigit(c))
                return false;

            if (char.IsUpper(c))
                temMaiuscula = true;

            if (char.IsLower(c))
                temMinuscula = true;

            if (char.IsDigit(c))
                temNumero = true;
        }

        return temMaiuscula && temMinuscula && temNumero;
    }

    static bool formatoDoEmailValido(string email)
    {
        try
        {
            MailAddress endereco = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }
    static string LerSenha()
    {
        string senha = "";

        while (true)
        {
            ConsoleKeyInfo tecla = Console.ReadKey(true);

            if (tecla.Key == ConsoleKey.Enter)
                break;

            senha += tecla.KeyChar;
        }

        Console.WriteLine();
        return senha;
    }

}

