namespace PIM.Classes; 

public class Cliente : Usuario // A classe Cliente herda da classe Usuario, permitindo que os clientes tenham as mesmas propriedades e métodos básicos dos usuários, além de permitir a personalização do perfil do cliente.
{
    public override void exibirperfil() // Sobrescreve o método exibirperfil da classe Usuario para exibir as informações específicas do perfil do cliente.
    {
        Console.WriteLine ("Perfil do Cliente");
        Console.WriteLine ("Nome: " + Nome);
        Console.WriteLine ("Email: " + Email);
        Console.WriteLine ("Telefone: " + Telefone);
        Console.WriteLine ("Data do cadastro da conta: " + Datacadastro);
    }

}