namespace ConsoleEstacionamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // inicializando:
            Estacionamento Patio1 = new Estacionamento();
            int escolha = -1;

            Console.WriteLine("---Bem vindo---");

            // loop para cadastrar vários veículos:
            while (escolha != 0)
            {
                Console.WriteLine("");
                Console.WriteLine("O que você deseja cadastrar: ");
                Console.WriteLine("1 - carro");
                Console.WriteLine("2 - moto");
                Console.WriteLine("3 - caminhão");
                Console.WriteLine("0 - sair e ver saldo");
                escolha = Convert.ToInt32(Console.ReadLine());

                if (escolha == 1)
                {
                    Carro c = new Carro();
                    Console.WriteLine("");
                    Console.WriteLine("---Cadastro de carro---");

                    Console.WriteLine("Digite a placa: ");
                    c.Placa = Console.ReadLine();

                    Console.WriteLine("Digite os minutos estacionados: ");
                    c.MinutosEstacionados = double.Parse(Console.ReadLine());

                    Console.WriteLine("Você completou o cadastro do carro");
                    Patio1.Veiculos.Add(c);
                    Patio1.AcumulaSaldo(c);
                }
                else
                {
                    if (escolha == 2)
                    {
                        Moto m = new Moto();
                        Console.WriteLine("");
                        Console.WriteLine("---Cadastro de moto---");

                        Console.WriteLine("Digite a placa: ");
                        m.Placa = Console.ReadLine();

                        Console.WriteLine("Digite os minutos estacionados: ");
                        m.MinutosEstacionados = double.Parse(Console.ReadLine());

                        Console.WriteLine("Você completou o cadastro da moto");
                        Patio1.Veiculos.Add(m);
                        Patio1.AcumulaSaldo(m);
                    }
                    else
                    {
                        if (escolha == 3)
                        {
                            Caminhao cam = new Caminhao();
                            Console.WriteLine("");
                            Console.WriteLine("---Cadastro de caminhão---");

                            Console.WriteLine("Digite a placa: ");
                            cam.Placa = Console.ReadLine();

                            Console.WriteLine("Digite os minutos estacionados: ");
                            cam.MinutosEstacionados = double.Parse(Console.ReadLine());

                            Console.WriteLine("Você completou o cadastro do caminhão");
                            Patio1.Veiculos.Add(cam);
                            Patio1.AcumulaSaldo(cam);
                        }
                        else
                        {
                            if (escolha != 0)
                            {
                                Console.WriteLine("Opção inválida!");
                            }
                        }
                    }
                }
            }

            Console.WriteLine("");
            Console.WriteLine($"Saldo total do pátio: {Patio1.Saldo:C}");

        }
    }
}
