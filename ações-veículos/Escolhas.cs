using System.ComponentModel.Design;

namespace acoes-veiculo;

// Escolha dos Veículos

public class Escolha
{
    public class Carro : Veiculo
    {
        //Método para acelerar o carro
        public override void Acelerar()
        {
            if (Ligado)
            {
                Console.WriteLine("O carro está acelerando.");
            }
            else
            {
                Console.WriteLine("Primeiro ligue o carro.");
            }
        }

        //Método para freiar o carro

        public override void Freiar()
        {
            if (Ligado)
            {
                Console.WriteLine("O carro está freando.");
            }
            else
            {
                Console.WriteLine("Primeiro tire o pé do acelerador");
            }

        }

        //Método para virar o carro

        public override void Virar()
        {
            if (Ligado)
            {
                Console.WriteLine("O carro está virando");
            }
            else
            {
                Console.WriteLine("Primeiro use o freio, para depois virar.");
            }
        }
    }

    //Método para acelerar a moto

    public class Moto : Veiculo
    {
        public override void Acelerar()
        {
            if (Ligado)
            {
                Console.WriteLine("A moto está acelerando");
            }
            else
            {
                Console.WriteLine("Primeiro ligue a moto.");
            }
        }

        //Método para freiar a moto 

        public override void Freiar()
        {
            if (Ligado)
            {
                Console.WriteLine("A moto está freiando.");
            }
            else
            {
                Console.WriteLine("Primeiro para de acelerar a moto");
            }
        }

        //Método para virar a moto

        public override void Virar()
        {
            if (Ligado)
            {
                Console.WriteLine("A moto está virando.");
            }
            else
            {
                Console.WriteLine("Primeiro desacelere a moto.");
            }
        }

    }

    //Método para acelerar  bicicleta

    public class Bicicleta : Veiculo
    {
        public override void Acelerar()
        {
            if (Ligado)
            {
                Console.WriteLine("A bicicleta  está acelerando.");
            }
            else
            {
                Console.WriteLine("Primeiro ligue a bicicleta.");
            }
        }

        //Método para freiar a bicicleta 
        public override void Freiar()
        {
            throw new NotImplementedException();
        }

        //Método para virar a bicicleta
        public override void Virar()
        {
            throw new NotImplementedException();
        }
    }

    public class BicicletaEletrica : Veiculo
    {
        //Método para acelerar a bicicleta elétrica
        public override void Acelerar()
        {
            if (Ligado)
            {
                Console.WriteLine("A bicicleta está acelerando");
            }
            else
            {
                Console.WriteLine("Primeiro ligue a bicicleta elétrica");
            }
        }

        //Método para freiar a bicicleta elétrica
        public override void Freiar()
        {
            throw new NotImplementedException();
        }

        //Método para virar a bicicleta elétrica
        public override void Virar()
        {
            throw new NotImplementedException();
        }
    }

}
}


