Console.WriteLine("Двузначные числа, равные удвоенному произведению своих цифр (через for):");
        for (int num = 10; num <= 99; num++)
        {
            int x = num / 10;   // первая цифра (десятки)
            int y = num % 10;   // вторая цифра (единицы)
            if (num == 2 * (x * y))
            {
                Console.WriteLine(num);
            }
}