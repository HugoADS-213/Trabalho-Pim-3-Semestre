namespace PIM.Classes;

public class Avaliacoes // Criação da classe Avaliações para avaliação dos estabelecimentos pelos clientes
{
    public int ID {get;set;}

    private int nota; // Campo privado para armazenar a nota, garantindo que seja validada através da propriedade Nota
    public int Nota
    {
        get
        {
            return nota;
        }
        set
        {
            if (value >= 0 && value <= 5) // Validação para garantir que a nota seja entre 0 e 5
            {
                nota = value; // Apenas se a nota for válida, ela é atribuída ao campo privado
            }
            else
            {
                Console.WriteLine ("Nota deve ser entre 0 e 5.");
            }
        }
    }

    public string Comentario {get;set;} // Campo para armazenar o comentário do cliente sobre o estabelecimento
    DateTime Dataavaliacao {get;set;} // Campo para armazenar a data da avaliação

    
    public Cliente Cliente {get;set;} // Campo para armazenar o cliente que fez a avaliação
    public Estabelecimento Estabelecimento {get;set;} // Campo para armazenar o estabelecimento que está sendo avaliado
    public Avaliacoes()
    {
        Dataavaliacao = DateTime.Now; // A data da avaliação é definida automaticamente para a data atual quando uma nova avaliação é criada
    }
}

