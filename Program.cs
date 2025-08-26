namespace sistema_avaliacao_alunos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Sistema de Avaliação dos Alunos ---");

            Console.Write("Digite a primeira nota: ");
            double nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a segunda nota: ");
            double nota2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a terceira nota: ");
            double nota3 = Convert.ToDouble(Console.ReadLine());

            double media = (nota1 + nota2 + nota3) / 3;

            Console.WriteLine($"\nMédia do aluno: {media:F2}");

            if (media >= 7.0)
            {
                Console.WriteLine("Situação: Aprovado!");
            }
            else if (media >= 5.0)
            {
                Console.WriteLine("Situação: Em Recuperação.");
            }
            else
            {
                Console.WriteLine("Situação: Reprovado.");
            }
        }
     }
}
