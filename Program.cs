// 1. Функционал состоит из функций выполняющих арифметические операции,
// дополнительные операции, работа с памятью калькулятора
// (+, -, *, /,%, 1/x, x^2, корень квадратный из x, M+, M-, MR.);
// 2. Работа только с типом double;
// 3. Ошибки при использовании значений вне диапазона типа double.

// на ноль/отрицательный корень/длина double

double a = 2;
double b = 10;
double x = 16;
double memory = 10;

// Арифметические операции
double Add(double n1, double n2) => n1 + n2;
double Subtract(double n1, double n2) => n1 - n2;
double Multiply(double n1, double n2) => n1 * n2;
double Divide(double n1, double n2) => n1 / n2;
double Modulus(double n1, double n2) => n1 % n2;

// Дополнительные операции
double Reciprocal(double n) => 1 / n;
double Square(double n) => Math.Pow(n, 2);
double SquareRoot(double n) => Math.Sqrt(n);

// Память калькулятора
double MemoryAdd(double mem, double value) => mem + value;
double MemorySubtract(double mem, double value) => mem - value;
double MemoryRecall(double mem) => mem;


Console.WriteLine(Add(a, b));          // 12
Console.WriteLine(Subtract(a, b));     // -8
Console.WriteLine(Multiply(a, b));     // 20
Console.WriteLine(Divide(a, b));       // 0.2
Console.WriteLine(Modulus(a, b));      // 2
Console.WriteLine(Reciprocal(x));      // 0.0625
Console.WriteLine(Square(x));          // 256
Console.WriteLine(SquareRoot(x));      // 4

memory = MemoryAdd(memory, 7);         // 17
memory = MemorySubtract(memory, 10);   // 7
Console.WriteLine(MemoryRecall(memory));    // 7




