using System;
using Xunit;
using task11;

namespace task11tests;

public class CalculatorTests
{
    private string classCode = @"public class Calculator{
    public int Add(int a, int b) => a + b;
    public int Minus(int a, int b) => a - b;
    public int Mul(int a, int b) => a * b;
    public int Div(int a, int b) => a / b;
}"; 
    

    [Fact]
    public void Calculator_ShouldCalculateAdd()
    {
        var calculator = CalculatorGenerator.CreateCalculator(classCode);
        Assert.Equal(7, calculator.Add(4, 3));
    }

    [Fact]
    public void Calculator_ShouldCalculateMinus()
    {
        var calculator = CalculatorGenerator.CreateCalculator(classCode);
        Assert.Equal(1, calculator.Minus(4, 3));
    }

    [Fact]
    public void Calculator_ShouldCalculateMultiply()
    {
        var calculator = CalculatorGenerator.CreateCalculator(classCode);
        Assert.Equal(4, calculator.Mul(2, 2));
    }

    [Fact]
    public void Calculator_ShouldCalculateDivision()
    {
        var calculator = CalculatorGenerator.CreateCalculator(classCode);
        Assert.Equal(3, calculator.Div(4, 2));
    }

}