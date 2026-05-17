using System.Collections.Generic; // Importa o namespace System.Collections.Generic para usar a classe List<T> para armazenar as avaliações associadas ao estabelecimento

namespace PIM.Classes;

public class Estabelecimento // A classe Estabelecimento representa os estabelecimentos que os clientes podem avaliar e os proprietários podem gerenciar.
{
    public int ID {get;set;}
    
    public string Nome{get;set;}

    public string Descrição{get;set;}

    public string Telefone {get;set;}

    public string Categoria {get;set;}

    public Endereço Endereço {get;set;}
    public Proprietario Proprietario { get; set; }
    public List<Avaliacoes> Avaliacoes { get; set; } // Lista de avaliações associada ao estabelecimento, permitindo que os clientes avaliem o estabelecimento e que essas avaliações sejam armazenadas e acessíveis para exibição no perfil do estabelecimento.

    public Estabelecimento()
    {
        Avaliacoes = new List<Avaliacoes>(); // Inicializa a lista de avaliações para evitar erros de referência nula ao adicionar avaliações posteriormente
    }
}