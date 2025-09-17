//ex 1//
double nota1;
double nota2;
double nota3;
double resultado;
double media;

Console.WriteLine($"Digite a primeira nota: ");
nota1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Digite a segunda nota: ");
nota2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Digite a terceira nota: ");
nota3 = Convert.ToDouble(Console.ReadLine());

resultado = nota1 + nota2 + nota3;
media = resultado / 3;

Console.WriteLine($"o soma de todas suas notas são {resultado}, e sua média é {media}");

//ex 2//

int c;
int f;

Console.WriteLine($"Digite a temperatura em Celsius para a conversão ");
c = Convert.ToInt16(Console.ReadLine());
f = (c * 9 / 5) + 32;

Console.WriteLine($"A temperatura em Fahrenheit é {f}°F");

//ex 3//

int lado;
int area;

Console.WriteLine($"Digite o valor do lado do quadrado: ");
lado = Convert.ToInt16(Console.ReadLine());

area = lado * lado;

Console.WriteLine($"A área do quadrado é {area}");

//ex 4//

double ba;
double altura;
double ar;

Console.WriteLine($"Digite o valor da base do triângulo: ");
ba = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Digite o valor da altura do triângulo: ");
altura = Convert.ToDouble(Console.ReadLine());

ar = (ba * altura) / 2;

Console.WriteLine($"A área do triângulo é {ar}");

//ex 5//

const double PI = 3.14159;
double raio;
double a;

Console.WriteLine($"Digite o valor do raio do círculo");
raio = Convert.ToDouble(Console.ReadLine());

a = PI * (raio * raio);

Console.WriteLine($"A área do círculo é {a}");

//ex 6//

double largura;
double altu;
double perimetro;

Console.WriteLine($"Digite a largura do retângulo: ");
largura = Convert.ToDouble(Console.ReadLine());

Console.WriteLine($"Digite a altura do retângulo: ");
altu = Convert.ToDouble(Console.ReadLine());

perimetro = 2 * (largura + altu);

Console.WriteLine($"O perímetro do retângulo é {perimetro}");