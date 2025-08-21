namespace acoes-veiculo;
    
using System;

//Métodos para realizar as ações nos veículos 
public abstract class Veiculo
{
    //Método para ligar o veículo
    public bool Ligado { get; private set; }

    public void Ligar()
    {
        if (!Ligado)
        {
            Ligado = true;
            Console.WriteLine("O veículo foi ligado.");
        }
        else
        {
            Console.WriteLine("O veículo já está ligado.");
        }
    }

    //Método para desligar o veículo

    public void Desligar()
    {
        if (Ligado)
        {
            Ligado = false;
            Console.WriteLine("O veículo foi desligado.");
        }
        else
        {
            Console.WriteLine("O veículo já está ligado.");
        }
    }

    //Método para ligar a Bicicleta

    public void LigarBicicleta()
    {
        if (!Ligado)
        {
            Ligado = true;
            Console.WriteLine("A bicicleta foi posicionada para partir.");
        }
        else
        {
            Console.WriteLine("A bicicleta já esta posicionada para partir.");
        }
    }

    //Método para Desligar a Bicicleta 

    public void DesligarBicicleta()
    {
        if (Ligado)
        {
            Ligado = false;
            Console.WriteLine("A bicicleta esta com o descanso posicionado.");
        }
        else
        {
            Console.WriteLine("O descanso já foi posicionado.");
        }

    }

    //Método para acelerar

    public abstract void Acelerar();

    //Método para Freiar

    public abstract void Freiar();

    //Método para Virar
    public abstract void Virar();
}
}

