using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static string caminhoArquivo = "tarefas.txt";

    static void Main()
    {
        List<string> tarefas = CarregarTarefas();
        int opcao = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("=== GERENCIADOR DE TAREFAS ===");
            Console.WriteLine($"Tarefas cadastradas: {tarefas.Count}");
            Console.WriteLine("1 - Adicionar tarefa");
            Console.WriteLine("2 - Listar tarefas");
            Console.WriteLine("3 - Remover tarefa");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Entrada inválida! Digite um número de 1 a 4.");
                Console.ReadKey();
                continue;
            }

            switch (opcao)
            {
                case 1: // Adicionar
                    Console.Write("Digite o nome da tarefa: ");
                    string tarefa = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(tarefa))
                    {
                        Console.WriteLine("Tarefa não pode ser vazia!");
                    }
                    else if (tarefas.Contains(tarefa))
                    {
                        Console.WriteLine("Essa tarefa já existe na lista!");
                    }
                    else
                    {
                        tarefas.Add(tarefa);
                        SalvarTarefas(tarefas);
                        Console.WriteLine("Tarefa adicionada com sucesso!");
                    }
                    Console.ReadKey();
                    break;

                case 2: // Listar
                    if (tarefas.Count == 0)
                    {
                        Console.WriteLine("Nenhuma tarefa cadastrada.");
                    }
                    else
                    {
                        Console.WriteLine("=== LISTA DE TAREFAS ===");
                        for (int i = 0; i < tarefas.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {tarefas[i]}");
                        }
                    }
                    Console.ReadKey();
                    break;

                case 3: // Remover
                    if (tarefas.Count == 0)
                    {
                        Console.WriteLine("Nenhuma tarefa para remover.");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("=== REMOVER TAREFA ===");
                    for (int i = 0; i < tarefas.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {tarefas[i]}");
                    }

                    Console.Write("Digite o número da tarefa que deseja remover: ");
                    int numero;
                    if (int.TryParse(Console.ReadLine(), out numero) && numero > 0 && numero <= tarefas.Count)
                    {
                        string removida = tarefas[numero - 1];
                        tarefas.RemoveAt(numero - 1);
                        SalvarTarefas(tarefas);
                        Console.WriteLine($"Tarefa '{removida}' removida com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Número inválido!");
                    }
                    Console.ReadKey();
                    break;

                case 4: // Sair
                    Console.WriteLine("Encerrando o programa... Até logo!");
                    break;

                default:
                    Console.WriteLine("Opção inválida! Escolha de 1 a 4.");
                    Console.ReadKey();
                    break;
            }

        } while (opcao != 4);
    }

    // Função para carregar tarefas do arquivo
    static List<string> CarregarTarefas()
    {
        if (File.Exists(caminhoArquivo))
        {
            return new List<string>(File.ReadAllLines(caminhoArquivo));
        }
        else
        {
            return new List<string>();
        }
    }

    // Função para salvar tarefas no arquivo
    static void SalvarTarefas(List<string> tarefas)
    {
        File.WriteAllLines(caminhoArquivo, tarefas);
    }
}