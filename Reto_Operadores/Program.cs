// Reto: Operadores - Nómina de empleado

string empleado = "Carlos Ramírez";
double salarioBase = 2_500_000;
int horasExtra = 12;
double valorHora = 25_000;

double totalExtras = horasExtra * valorHora;
double bruto = salarioBase + totalExtras;
double deducciones = bruto * 0.08;
double neto = bruto - deducciones;

Console.WriteLine($"Empleado    : {empleado}");
Console.WriteLine($"Salario base: {salarioBase:C0}");
Console.WriteLine($"Extras      : {totalExtras:C0}");
Console.WriteLine($"Bruto       : {bruto:C0}");
Console.WriteLine($"Deducciones : {deducciones:C0}");
Console.WriteLine($"Neto        : {neto:C0}");
