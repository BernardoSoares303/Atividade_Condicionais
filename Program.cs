int escolha;

do
{
    Console.Clear();

    Console.WriteLine("=================================");
    Console.WriteLine("|  Atividades Condicional - IF  |");
    Console.WriteLine("=================================");
    Console.WriteLine("|1. Descubra Seu Grupo Etario   |");
    Console.WriteLine("|2. Caucular Medeia de 3 Notas  |");
    Console.WriteLine("|3. Cauculadora de Salario      |");
    Console.WriteLine("|4. Sair                        |");
    Console.WriteLine("=================================");

    Console.WriteLine();
    Console.Write("Escolha uma opção acima: ");
    escolha = int.Parse(Console.ReadLine());

    switch (escolha)
    {
        case 1:

            Console.Clear();

            Console.Write("Insira Sua Idade: ");
            int Idade = int.Parse(Console.ReadLine());

            if (Idade >= 65)
            {
                Console.WriteLine("Você é um idoso!");
            }
            else if (Idade >= 18)
            {
                Console.WriteLine("Você é um Adulto!");
            }
            else if(Idade >= 13)
            {
                Console.WriteLine("Você é um Adolescente!");
            }
            else
            {
                Console.WriteLine("Você é uma criança!");
            }

            Console.ReadKey(true);

            break;

        case 2:

            Console.Clear();

            Console.Write("Insira Seu nome: ");
            string nome = Console.ReadLine();

            Console.Write("Insira a 1° nota: ");
            int nota1 = int.Parse(Console.ReadLine());

            Console.Write("Insira a 2° nota: ");
            int nota2 = int.Parse(Console.ReadLine());

            Console.Write("Insira a 3° nota: ");
            int nota3 = int.Parse(Console.ReadLine());

            double media = (nota1 + nota2 + nota3) / 3;

            if(media >= 7)
            {
                Console.WriteLine($"{nome} foi aprovado");
            }
            else if(media >= 5)
            {
                Console.WriteLine($"{nome} ficou em recuperação");
            }
            else
            {
                Console.WriteLine($"{nome} foi reprovado");
            }
            
            Console.ReadKey(true);

            break;

        case 3:

            Console.Clear();

            Console.Write("Insira o Total de horas trabalhadas: ");
            int horas = int.Parse(Console.ReadLine());

            Console.Write("Insira o valor que recebe por hora trabalhada: ");
            double ValorHoras = double.Parse(Console.ReadLine());

            double SalarioBruto = ValorHoras * horas;

            double SalarioLiquido;

            if(SalarioBruto > 2500)
            {
                SalarioLiquido = SalarioBruto - (SalarioBruto * 0.11);
            }
            else if(SalarioBruto > 1500)
            {
                SalarioLiquido = SalarioBruto - (SalarioBruto * 0.1);
            }
            else if(SalarioBruto > 900)
            {
                SalarioLiquido = SalarioBruto - (SalarioBruto * 0.09);
            }
            else
            {
                SalarioLiquido = SalarioBruto - (SalarioBruto * 0.08);
            }
            
            Console.WriteLine($"O valor do seu salario bruto é de R${SalarioBruto}");
            Console.WriteLine($"O valor do seu salario liquido é de R${SalarioLiquido}");

            Console.ReadKey(true);

            break;

        case 4:

            break;

        default:
            Console.Write("Opção Invalida Prexione Qualquer tecla para voltar ao menu...");
            Console.ReadKey(true);
            break;
    }

} while (escolha != 4);
