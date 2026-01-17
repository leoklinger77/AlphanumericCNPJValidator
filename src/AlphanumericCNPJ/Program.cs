using System.Text.RegularExpressions;

namespace AlphanumericCNPJ
{
    internal class Program
    {
        static int Main(string[] args)
        {
            var mode = GetMode(args);

            if (mode == RunMode.Help)
            {
                PrintHelp();
                return 0;
            }

            if (mode == RunMode.Demo)
            {
                RunDemo();
                return 0;
            }

            // Default: validate whatever was passed
            ValidateAndPrint(args);
            return 0;
        }

        private static RunMode GetMode(string[] args)
        {
            if (args.Length == 0)
                return RunMode.Demo;

            var first = args[0]?.Trim();
            return first switch
            {
                "-h" or "--help" or "/?" => RunMode.Help,
                "--demo" => RunMode.Demo,
                _ => RunMode.ValidateArgs
            };
        }

        private static void ValidateAndPrint(IEnumerable<string> inputs)
        {
            var any = false;

            foreach (var input in inputs)
            {
                if (string.IsNullOrWhiteSpace(input))
                    continue;

                any = true;
                var isValid = DocumentValidations.IsValidCnpj(input);
                Console.WriteLine($"{input} => {(isValid ? "VALID" : "INVALID")}");
            }

            if (!any)
            {
                Console.WriteLine("Nenhum CNPJ informado.");
                Console.WriteLine();
                PrintHelp();
            }
        }

        private static void RunDemo()
        {
            Console.WriteLine("Alphanumeric CNPJ Validator");
            Console.WriteLine("Demonstração (rodar sem args executa isso automaticamente)");
            Console.WriteLine();

            var samples = new[]
            {
                // Numérico (válido)
                "04252011000110",
                "04.252.011/0001-10",

                // Alfanumérico (válido e inválido)
                "A1B2C3D4E5F668",
                "A1B2C3D4E5F667",

                // Inválidos comuns
                "00000000000000",
                "123",
            };

            ValidateAndPrint(samples);

            Console.WriteLine();
            Console.WriteLine("Como usar com seus valores:");
            Console.WriteLine("  dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- <cnpj> [<cnpj> ...]");
            Console.WriteLine();
            Console.WriteLine("Ajuda:");
            Console.WriteLine("  dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- --help");
        }

        private static void PrintHelp()
        {
            Console.WriteLine("Alphanumeric CNPJ Validator");
            Console.WriteLine();
            Console.WriteLine("Uso:");
            Console.WriteLine("  dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- <cnpj> [<cnpj> ...]");
            Console.WriteLine();
            Console.WriteLine("Opções:");
            Console.WriteLine("  --help      Mostra esta ajuda");
            Console.WriteLine("  --demo      Executa exemplos (também é o padrão ao rodar sem args)");
            Console.WriteLine();
            Console.WriteLine("Exemplos:");
            Console.WriteLine("  dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- 04252011000110");
            Console.WriteLine("  dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- 04.252.011/0001-10");
            Console.WriteLine("  dotnet run --project src/AlphanumericCNPJ/AlphanumericCNPJ.csproj -- A1B2C3D4E5F668");
        }

        private enum RunMode
        {
            Help,
            Demo,
            ValidateArgs
        }
    }

    public static class DocumentValidations
    {
        public static bool IsValidCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            cpf = Regex.Replace(cpf, @"[^\d]", "");

            if (cpf.Length != 11)
                return false;

            var invalidCpfs = new[]
            {
                "00000000000", "11111111111", "22222222222", "33333333333",
                "44444444444", "55555555555", "66666666666", "77777777777",
                "88888888888", "99999999999"
            };

            if (invalidCpfs.Contains(cpf))
                return false;

            var sum = 0;
            for (var i = 0; i < 9; i++)
                sum += int.Parse(cpf[i].ToString()) * (10 - i);

            var remainder = sum % 11;
            var digit1 = remainder < 2 ? 0 : 11 - remainder;

            if (int.Parse(cpf[9].ToString()) != digit1)
                return false;

            sum = 0;
            for (var i = 0; i < 10; i++)
                sum += int.Parse(cpf[i].ToString()) * (11 - i);

            remainder = sum % 11;
            var digit2 = remainder < 2 ? 0 : 11 - remainder;

            return int.Parse(cpf[10].ToString()) == digit2;
        }

        public static bool IsValidCnpj(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return false;

            // Remove formatação
            cnpj = cnpj.Replace(".", "").Replace("/", "").Replace("-", "").ToUpperInvariant();

            // Deve ter 14 caracteres
            if (cnpj.Length != 14)
                return false;

            // Evita sequências inválidas (ex.: 00000000000000)
            if (cnpj.All(ch => ch == cnpj[0]))
                return false;
            // Últimos 2 caracteres devem ser numéricos (DV)
            if (!char.IsDigit(cnpj[12]) || !char.IsDigit(cnpj[13]))
                return false;

            // Primeiros 12 podem ser alfanuméricos (A-Z, 0-9)
            for (int i = 0; i < 12; i++)
            {
                char c = cnpj[i];
                if (!char.IsLetterOrDigit(c) || (char.IsLetter(c) && !char.IsUpper(c)))
                    return false;
            }

            // Valida dígitos verificadores
            return ValidarDigitoVerificador(cnpj);
        }

        private static bool ValidarDigitoVerificador(string cnpj)
        {
            // Calcula primeiro DV
            int soma1 = 0;
            int[] peso1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            for (int i = 0; i < 12; i++)
            {
                int valor = ObterValorCaractere(cnpj[i]);
                soma1 += valor * peso1[i];
            }

            int resto1 = soma1 % 11;
            int dv1 = resto1 < 2 ? 0 : 11 - resto1;

            if (dv1 != int.Parse(cnpj[12].ToString()))
                return false;

            // Calcula segundo DV
            int soma2 = 0;
            int[] peso2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            for (int i = 0; i < 12; i++)
            {
                int valor = ObterValorCaractere(cnpj[i]);
                soma2 += valor * peso2[i];
            }
            soma2 += dv1 * peso2[12];

            int resto2 = soma2 % 11;
            int dv2 = resto2 < 2 ? 0 : 11 - resto2;

            return dv2 == int.Parse(cnpj[13].ToString());
        }

        private static int ObterValorCaractere(char c)
        {
            // ASCII - 48 conforme especificação da Receita Federal
            // Números: '0'=0, '1'=1, ... '9'=9
            // Letras: 'A'=17, 'B'=18, ... 'Z'=42
            return (int)c - 48;
        }
    }
}

