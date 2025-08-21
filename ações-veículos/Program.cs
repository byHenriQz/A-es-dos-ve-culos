using acoes;

class PROGRAM;
using System;
using acoes-Veiculo;

public class program
{
    public static void Main(string[] args)
    {
        Veiculo veiculo = null;


        //Escolha do veículo que o usuario deseja utilizar 

        Console.WriteLine("Escolha o tipo de veículo:");
        Console.WriteLine("1. Carro");
        Console.WriteLine("2. Moto");
        Console.WriteLine("3. Bicicleta Elétrica");
        Console.WriteLine("4. Bicicleta");
        int escolha = Convert.ToInt32(Console.ReadLine());
      

        if (escolha == 1)
        {
            veiculo = new Escolha.Carro();
        }
        else if (escolha == 2)
        {
            veiculo = new Escolha.Moto();
        }
        else if (escolha == 3)
        {
            veiculo = new Escolha.BicicletaEletrica();
        }
        else if (escolha == 4)
        {
            veiculo = new Escolha.Bicicleta();
        }
        else
        {
            Console.WriteLine("Escolha inválida.");
            return;
        }
        if (escolha == 4)
        {
            //Escolha da ação que o usuário deseja executar 

            while (true)
            {
                Console.WriteLine("\nEscolha uma ação:");
                Console.WriteLine("1. Ligar");
                Console.WriteLine("2. Acelerar");
                Console.WriteLine("3. Freiar");
                Console.WriteLine("4. Virar");
                Console.WriteLine("5. Desligar");
                Console.WriteLine("6. Sair");

                int acao = Convert.ToInt32(Console.ReadLine());

               switch (acao)
                {
                    case 1:
                        veiculo.LigarBicicleta();
                        break;
                    case 2:
                        veiculo.Acelerar();
                        break;
                    case 3:
                        veiculo.Freiar();
                        break;
                    case 4:
                        veiculo.Virar();
                        break;
                    case 5:
                        veiculo.DesligarBicicleta();
                        break;
                    case 6:
                        Console.WriteLine("Saindo do programa.");
                        return;
                    default:
                        Console.WriteLine("Ação inválida.");
                        break;
                     }
                }
            }
        }
    }
