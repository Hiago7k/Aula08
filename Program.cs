namespace Aula08
{
    class Program 
    {
        public static void Main() 
        {
            Console.WriteLine("===========Operadores Relacionais=========== \n");
            Console.WriteLine("Digite o primeiro numero (x): ");
            int x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o segundo numero (y): ");
            int y = Convert.ToInt32(Console.ReadLine());


            bool condition = x == y; // ele esta verificando se x e igual a y, se for ele retorna true, caso nao seja ele retorna false

            string result;

            // 1 Operador
            // Operador de igualdade (==)
            if (x == y) // e a mesma coisa que estou fazendo ali em cima com o bool condition
            {
                result = "x e igual a y";
            }
            else 
            {
                result = "x e diferente de y";
            }

            Console.WriteLine("\nigualdade (==): " + result);


            // 2 Operador
            // Operador de Diferenca (!=)

            if (x != y)
            {
                result = "x e diferente de y";
            }
            else
            {
                result = "x e igual a y";
            }
            Console.WriteLine("\nDiferenca (!=): " + result);


            // 3 Operador
            // Operador  maior que (>)

            if (x > y)
            {
                result = "x e maior que y";
            }
            else
            {
                result = "x nao e maior que y";
            }
            Console.WriteLine("\nMaior que (>):" + result);


            // 4 Operador
            // Operador menor que (<)

            if (x < y )
            {
                result = "x e menor que y";
            }
            else
            {
                result = "x nao e menor que y";
            }
            Console.WriteLine("\nMenor que (<): " + result);


            // 5 Operador
            // Maior ou Igual (>=)

            if (x >= y)
            {
                result = "x e maior ou igual a y";
            }
            else
            {
                result = "x nao e menor ou igual a y";
            }
            Console.WriteLine("\nMaior ou Igual (>=): " + result);

            // 6 Operador
            // Menor ou Igual (<=)

            if (x <= y)
            {
                result = "x e menor igual a y";
            }
            else
            {
                result = "x nao e menor igual a y";
            }
            Console.WriteLine("\nMenor ou Igual (<=): " + result);
        }
    }
}