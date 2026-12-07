using System;
using StudyTools;
var calculator = new Calculator();
Console.WriteLine($"Rent 1800 x 30 = {calculator.Rent(1800, 30)} RUB");
// calculator.MonthlyEstimate(1800); // internal method is inaccessible here.
// Helper.Total(1800, 30); // internal class is inaccessible here.
