using System.Collections.Generic;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("********** Listas **********");
        List<string> tarefas = new List<string>();
        tarefas.Add("Lavar a louça");
        tarefas.Add("Lavar o banheiro");
        tarefas.Add("Tirar o lixo");
        tarefas.Add("Fazer o almoço");
        tarefas.Add("Dormir");

        tarefas.Insert(2, "Passar pano na casa");

        tarefas[4] = "Fazer a janta";

        bool achou = tarefas.Contains("Lavar o banheiro");

        if (achou)
        {
            Console.WriteLine("\nTarefa existe");
        }
        else
            Console.WriteLine("\nTarefa não existe");

        tarefas.Remove("Lavar o banheiro");

        foreach (string item in tarefas)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("************************* Atividade 02 ************************");

        Dictionary<string, int> dicionario = new Dictionary<string, int>();

        dicionario.Add("Bolsonaro Gamer", 99999999);
        dicionario.Add("Lula picanha", 70707070);
        dicionario.Add("Cristiano Ronaldo", 89696970);
        dicionario.Add("Nobru", 40506070);
        Console.WriteLine("\nLista Telefonica");
        foreach (var item in dicionario)
        {
            Console.WriteLine($"Nome: {item.Key}, Numero: {item.Value}");
        }
    }
}