namespace PIM.Classes;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
    public string Telefone { get; set; }
    public DateTime Datacadastro { get; set; }

    public Usuario()
    {
        Datacadastro = DateTime.Now; // A data de cadastro é definida automaticamente para a data atual quando um novo usuário é criado
    }
    

    public virtual void exibirperfil() // Método virtual para exibir o perfil do usuário, que pode ser sobrescrito por classes derivadas para exibir informações específicas de cada tipo de usuário (cliente ou proprietário).
    {
        Console.WriteLine("Perfil do usuario");
        Console.WriteLine ("Nome: " + Nome);
        Console.WriteLine ("Email: " + Email);
        Console.WriteLine("Data do cadastro da conta: " + Datacadastro);
    }
}