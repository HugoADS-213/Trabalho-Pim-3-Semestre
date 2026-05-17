using System.Linq; // Importa o namespace System.Linq para usar métodos de extensão como All() para validar o CNPJ/CPF do proprietário

namespace PIM.Classes;

public class Proprietario : Usuario // A classe Proprietario herda da classe Usuario, permitindo que os proprietários tenham as mesmas propriedades e métodos básicos dos usuários, além de permitir a personalização do perfil do proprietário.
{
    private string cnpjOucpfSeguro; // Campo privado para armazenar o CNPJ/CPF de forma segura, garantindo que apenas valores válidos sejam atribuídos a ele
    public string cnpjOucpf 
    {
        get { return cnpjOucpfSeguro; } 
        
        set
        {
            bool apenasnumeros = value.All(char.IsDigit); // Verifica se o valor contém apenas caracteres numéricos

            if (apenasnumeros && (value.Length == 14 || value.Length == 11)) // Validação para garantir que o CNPJ/CPF contenha apenas números e tenha o comprimento correto (14 para CNPJ e 11 para CPF)
            {
                cnpjOucpfSeguro = value;
            }
            else
            {
                Console.WriteLine ("CNPJ/CPF deve conter 14 ou 11 caracteres, e deve conter apenas números.");
            }
        }
    }


    public override void exibirperfil() // Sobrescreve o método exibirperfil da classe Usuario para exibir as informações específicas do perfil do proprietário.
    {
        Console.WriteLine ("Perfil do Proprietario");
        Console.WriteLine ("Nome: " + Nome);
        Console.WriteLine ("Email: " + Email);
        Console.WriteLine ("CNPJ/CPF: " + cnpjOucpf);
        Console.WriteLine ("Telefone: " + Telefone);
        Console.WriteLine ("Data do cadastro da conta: " + Datacadastro);
    }
}