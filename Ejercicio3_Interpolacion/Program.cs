// Ejercicio 3: Interpolación de strings

string nombre = "María";
int edad = 22;
double promedio = 4.35;

Console.WriteLine($"Estudiante : {nombre}");
Console.WriteLine($"Edad       : {edad} años");
Console.WriteLine($"Promedio   : {promedio:F2}");
Console.WriteLine($"En 5 años tendrá {edad + 5} años.");
Console.WriteLine($"¿Aprobó? {(promedio >= 3.0 ? "Sí" : "No")}");