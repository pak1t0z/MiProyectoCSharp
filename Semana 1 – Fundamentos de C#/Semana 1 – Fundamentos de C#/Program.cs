// Variables, tipos de datos y operadores

int entero = 10;
float decimalFlotante = 3.14f;
string nombre = "Juanjo";
bool esVerdadero = true;

Console.WriteLine("Hola, " + nombre);
Console.WriteLine("El valor de entero es: " + entero);
Console.WriteLine("El valor de decimalFlotante es: " + decimalFlotante);
Console.WriteLine("El valor de esVerdadero es: " + esVerdadero);

// Operadores aritméticos
int suma = entero + 5;
int resta = entero - 2;
int multiplicacion = entero * 3;
int division = entero / 2;

Console.WriteLine("Suma: " + suma);
Console.WriteLine("Resta: " + resta);
Console.WriteLine("Multiplicación: " + multiplicacion);
Console.WriteLine("División: " + division);

// Operadores de comparación
bool esIgual = entero == 10;
bool esDistinto = entero != 5;
bool esMayor = entero > 3;
bool esMenor = entero < 15;
bool esMayorOIgual = entero >= 10;
bool esMenorOIgual = entero <= 10;

Console.WriteLine("Es igual a 10: " + esIgual);
Console.WriteLine("Es distinto de 5: " + esDistinto);
Console.WriteLine("Es mayor que 3: " + esMayor);
Console.WriteLine("Es menor que 15: " + esMenor);
Console.WriteLine("Es mayor o igual a 10: " + esMayorOIgual);
Console.WriteLine("Es menor o igual a 10: " + esMenorOIgual);

// Operadores lógicos
bool yLogico = esVerdadero && (entero > 5);
bool oLogico = esVerdadero || (entero < 5);
bool noLogico = !esVerdadero;
Console.WriteLine("Operador AND lógico: " + yLogico);
Console.WriteLine("Operador OR lógico: " + oLogico);
Console.WriteLine("Operador NOT lógico: " + noLogico);
// Conversión de tipos

int numeroEntero = 42;
double numeroDecimal = (double)numeroEntero; // Conversión explícita
string numeroComoTexto = numeroEntero.ToString(); // Conversión a string
Console.WriteLine("Número entero como double: " + numeroDecimal);
Console.WriteLine("Número entero como string: " + numeroComoTexto);
// Ejemplo de interpolación de cadenas
Console.WriteLine($"El número {numeroEntero} como double es {numeroDecimal} y como string es '{numeroComoTexto}'");
// Ejemplo de uso de var
var variableDinamica = "Soy una variable dinámica";
Console.WriteLine(variableDinamica);
// Ejemplo de uso de const
const double PI = 3.14159;
Console.WriteLine($"El valor de PI es: {PI}");
// Ejemplo de uso de var con tipos implícitos
var numero = 100; // El compilador infiere que es un int
Console.WriteLine($"El número es: {numero} y su tipo es {numero.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones
var resultado = numero + 50; // El compilador infiere que es un int
Console.WriteLine($"El resultado de la operación es: {resultado} y su tipo es {resultado.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones con diferentes tipos
var resultadoDecimal = numero + 3.14; // El compilador infiere que es un double
Console.WriteLine($"El resultado de la operación con decimal es: {resultadoDecimal} y su tipo es {resultadoDecimal.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones con cadenas
var saludo = "Hola, " + nombre; // El compilador infiere que es un string
Console.WriteLine($"El saludo es: {saludo} y su tipo es {saludo.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones con booleanos
var esMayorQueCero = numero > 0; // El compilador infiere que es un bool
Console.WriteLine($"¿El número es mayor que cero? {esMayorQueCero} y su tipo es {esMayorQueCero.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones con booleanos y cadenas
var mensaje = esMayorQueCero ? "El número es positivo" : "El número es negativo o cero"; // El compilador infiere que es un string
Console.WriteLine($"Mensaje: {mensaje} y su tipo es {mensaje.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones con booleanos y enteros
var esPar = numero % 2 == 0; // El compilador infiere que es un bool
Console.WriteLine($"¿El número es par? {esPar} y su tipo es {esPar.GetType()}");
// Ejemplo de uso de var con tipos implícitos y operaciones con booleanos y enteros
var mensajePar = esPar ? "El número es par" : "El número es impar"; // El compilador infiere que es un string
Console.WriteLine($"Mensaje: {mensajePar} y su tipo es {mensajePar.GetType()}");

