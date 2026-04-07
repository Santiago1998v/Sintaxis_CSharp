// Reto: Tipos de datos - Ficha de producto

string producto = "Laptop Gamer";
int codigo = 1024;
double precio = 4_599_900.99;
byte stock = 30;
bool disponible = true;

double precioIva = precio * 1.19;

Console.WriteLine($"Producto    : {producto}");
Console.WriteLine($"Código      : {codigo}");
Console.WriteLine($"Precio      : {precio:C0}");
Console.WriteLine($"Precio+IVA  : {precioIva:C0}");
Console.WriteLine($"Stock       : {stock} unidades");
Console.WriteLine($"Disponible  : {disponible}");