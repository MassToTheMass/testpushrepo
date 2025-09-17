// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace FormulaTests;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CS3500.Formula;

/// <summary>
///  <para>
///   This class stores all of the tests that will be used to test the evaluation of Formulas.
///   The tests here are not used to check the proper syntax however they may fail if there is improper syntax.
///   These test methods will simply be used to make sure for example "1+1" = 2.
///  </para>
///  <remarks>
///   For these tests we will use the number 5 to represent any variable so "3 + A1" = 8 where A1 = 5.
///   The functinoality to have the user edit these will be added later.
///  </remarks>
/// </summary>
[TestClass]
public class EvaluationTests
{
    /// <summary>
    ///  <para>
    ///   This test verifies that all of the operators work as expecterd ie. +, -, *, /.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    [TestMethod]
    [DataRow("5+3", 8, DisplayName = "Test Basic Addition")]
    [DataRow("4-2", 2, DisplayName = "Test Basic Subtraction")]
    [DataRow("4*7", 28, DisplayName = "Test Basic Multiplication")]
    [DataRow("9/3", 3, DisplayName = "Test Basic Division")]
    public void Evaluate_TestBasicOperators_Valid(string formulaInput, int expectedValue)
    {
        Formula currentFormula = new (formulaInput);
        Assert.AreEqual(expectedValue, currentFormula.Evaluate(nameof => 0));
    }

    /// <summary>
    ///  <para>
    ///   This test method verifies that formulas with multiple operators obey order of operations.
    ///   While the function itself is redundant it is important to seperate this from the basic operators so we can easily specifiy the area where the program breaks.
    ///  </para>
    ///  <remarks>
    ///   This means that formulas that contain multiple operators should execute multiplication and division before addition and subtraction.
    ///  </remarks>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    [TestMethod]
    [DataRow("5+2*3", 11, DisplayName = "Multiplication Operator Precedence")]
    [DataRow("3-6/3", 1, DisplayName = "Division Operator Precedence")]
    [DataRow("5*4/2+6/3*2", 14, DisplayName = "Multiple Division and Multiplication Equation")]
    public void Evaluate_TestOperatorPrecedence_Valid(string formulaInput, int expectedValue)
    {
        Formula currentFormula = new (formulaInput);
        Assert.AreEqual(expectedValue, currentFormula.Evaluate(nameof => 0));
    }

    /// <summary>
    ///  <para>
    ///   This test method verifies that the formulas which contain paranthases have the paranthases override the multiplication/division precedence.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    [TestMethod]
    [DataRow("2*(3+4)", 14, DisplayName="Paranthases Override Multiplication Precedence")]
    [DataRow("3/(4-1)", 1, DisplayName ="Paranthases Override Division Precedence")]
    [DataRow("(4-3)*(5-3)/(3-1)", 1, DisplayName="Many Paranthases Override Multiplication/Division")]
    public void Evaluate_TestParanthasesPrecedence_Valid(string formulaInput, int expectedValue)
    {
        Formula currentFormula = new (formulaInput);
        Assert.AreEqual(expectedValue, currentFormula.Evaluate(nameof => 0));
    }
}
