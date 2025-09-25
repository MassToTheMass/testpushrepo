// <copyright file="EvaluationTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/25/2025 </date>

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
    public void Evaluate_TestBasicOperators_Valid(string formulaInput, double expectedValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue);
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
    public void Evaluate_TestOperatorPrecedence_Valid(string formulaInput, double expectedValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue);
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
    public void Evaluate_TestParanthasesPrecedence_Valid(string formulaInput, double expectedValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue);
    }

    /// <summary>
    ///  <para>
    ///   This test method verifies that formulas containing nested paranthases evaluate properly.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    [TestMethod]
    [DataRow("35/(7*(2+3))", 1, DisplayName="Nested Paranthases Inner Precedence")]
    [DataRow("(5+3-(3*(2+8)+6))", -28, DisplayName="Lots of Nested Paranthases")]
    public void Evaluate_TestNestedParenthases_Valid(string formulaInput, double expectedValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue);
    }

    /// <summary>
    ///  <para>
    ///   This test is checking to make sure that the divide by zero error properly returns a FormulaError.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    [TestMethod]
    [DataRow("5/0", DisplayName="Divide By Zero Basic")]
    [DataRow("(3+4)/(1-1)", DisplayName="Divide By Zero After Solving Bottom")]
    public void Evaluate_TestDivideByZero_FormulaError( string formulaInput )
    {
        AssertFormulaError(formulaInput);
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that formulas containing variables are properly evaluated.
    ///  </para>
    ///  <remarks>
    ///   Many of the other tests have already been tested so if the error appears here it is likely due to a variable however there will be some overlap in the tests.
    ///  </remarks>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    [TestMethod]
    [DataRow("B2 * 3", 15, DisplayName="Multiply with a Variable")]
    [DataRow("BCD123 + 7", 12, DisplayName="Large Variable simple Addition")]
    [DataRow("C3 + H8", 10, DisplayName="Multiple Variable Arithmatics")]
    [DataRow("A3*(J8+B2)", 50, DisplayName="Variable With Parenthases")]
    public void Evaluate_TestVariableMath_Valid(string formulaInput, double expectedValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue, variableValue: 5);
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that variables that result in divide by Zero Errors return the FormulaError.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    [TestMethod]
    [DataRow("R32/0", DisplayName="Variable Divide by Zero")]
    [DataRow("U2/(A1-B3)", DisplayName="Variable Simplify to Divide by Zero")]
    public void Evaluate_TestVariableDivideByZero_FormulaError( string formulaInput )
    {
        AssertFormulaError(formulaInput, variableValue: 5);
    }

    /// <summary>
    ///  <para>
    ///   This test will make sure that zero numerators result in zero answers.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    [TestMethod]
    [DataRow("0/4", 0, DisplayName="Numerator 0 division")]
    [DataRow("(3-3)/3", 0, DisplayName="Numberator simplify to 0 division")]
    public void Evaluate_TestNumeratorZero_Valid(string formulaInput, double expectedValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue);
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that single character items are evaluated correctly.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    /// <param name="variableValue"> This paramater is used when we have a variable in the equation.</param>
    [TestMethod]
    [DataRow("5", 5, 0, DisplayName="Single Character 5")]
    [DataRow("A1", 5, 5, DisplayName="Single Character Variable")]
    public void Evaluate_TestSingleCharacter_Valid(string formulaInput, double expectedValue, double variableValue)
    {
        AssertFormulaEquals(formulaInput, expectedValue, variableValue);
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that for variables that are unknown they are throwing the ArgumentException which we then test to make sure that the FormulaError is returned because of the unknown variable.
    ///  </para>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    [TestMethod]
    [DataRow("3+A1")]
    public void Evaluate_TestUnknownVariable_FormulaError(string formulaInput)
    {
        Formula currentFormula = new (formulaInput);
        Assert.IsInstanceOfType<FormulaError>(currentFormula.Evaluate(variable => throw new ArgumentException()));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the Equals method correctly compares formulas and their Hashes.
    ///  </para>
    /// </summary>
    /// <param name="formulaInputFirst">The first formula you would like to compare with another.</param>
    /// <param name="formulaInputSecond">The second formula which you would like to compare to the first.</param>
    [TestMethod]
    [DataRow("5+3-(A1/2)", "5 + 3 - (a1 / 2)", DisplayName="Compare same Formulas with spaces")]
    [DataRow("1+(2-3)*4/5", "1+(2-3)*4/5", DisplayName="Exactly equal Formulas")]
    public void Equals_TestEquivilentTokenFunctions_Valid(string formulaInputFirst, string formulaInputSecond)
    {
        Formula formulaOne = new (formulaInputFirst);
        Formula formulaTwo = new (formulaInputSecond);
        Assert.IsTrue(formulaOne.Equals(formulaTwo));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the Hash method correctly returns the same hash for equal functions.
    ///  </para>
    ///  <remarks>
    ///   These are the same formulas used in Equals_TestEquivilentTokenFunctions_Valid Test but it is important to know the spoken of test is valid before concluding an Error with this test.
    ///  </remarks>
    /// </summary>
    /// <param name="formulaInputFirst">The first formula you would like to compare with another.</param>
    /// <param name="formulaInputSecond">The second formula which you would like to compare to the first.</param>
    [TestMethod]
    [DataRow("5+3-(A1/2)", "5 + 3 - (a1 / 2)", DisplayName = "Compare same Formulas with spaces")]
    [DataRow("1+(2-3)*4/5", "1+(2-3)*4/5", DisplayName = "Exactly equal Formulas")]
    public void GetHashCode_TestEquivilentTokenFunctions_Valid(string formulaInputFirst, string formulaInputSecond)
    {
        Formula formulaOne = new (formulaInputFirst);
        Formula formulaTwo = new (formulaInputSecond);
        Assert.IsTrue(formulaOne.GetHashCode() == formulaTwo.GetHashCode());
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the overloaded == operator compares functions properly.
    ///  </para>
    /// </summary>
    /// <param name="formulaInputFirst">The first formula you would like to compare with another.</param>
    /// <param name="formulaInputSecond">The second formula which you would like to compare to the first.</param>
    [TestMethod]
    [DataRow("5*(3-3)", "5*(3-3)", DisplayName="Compare same Formulas with Double Equals")]
    [DataRow("5*(2+(3*3))", "5*(2+(3*3))", DisplayName = "Compare same Formulas with Double Equals")]
    public void DoubleEquals_CompareEqualFunctions_Equal(string formulaInputFirst, string formulaInputSecond)
    {
        Formula formulaOne = new (formulaInputFirst);
        Formula formulaTwo = new (formulaInputSecond);
        Assert.IsTrue(formulaOne == formulaTwo);
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the overloaded != operator compares functions properly.
    ///  </para>
    /// </summary>
    /// <param name="formulaInputFirst">The first formula you would like to compare with another.</param>
    /// <param name="formulaInputSecond">The second formula which you would like to compare to the first.</param>
    [TestMethod]
    [DataRow("5*(3-3)", "5*3", DisplayName = "Compare same Formulas with Not Equals")]
    [DataRow("(7/2)", "5*(2+(3*3))", DisplayName = "Compare same Formulas with Not Equals")]
    public void NotEquals_CompareEqualFunctions_NotEqual(string formulaInputFirst, string formulaInputSecond)
    {
        Formula formulaOne = new (formulaInputFirst);
        Formula formulaTwo = new (formulaInputSecond);
        Assert.IsTrue(formulaOne != formulaTwo);
    }

    /// <summary>
    ///  This test is designed to test the Equals method when the second part is null.
    /// </summary>
    [TestMethod]
    public void Equals_TestNullComparison_NotEqual()
    {
        Formula formulaOne = new ("2");

        Assert.IsFalse(formulaOne.Equals(null));
    }

    /// <summary>
    ///  <para>
    ///   This function takes in a formula string and an expected value integer and computes the formula within the formula class then returns it here to be compared to the expected value.
    ///  </para>
    ///  <remarks>
    ///   This function will be reused several times because many of the tests don't need specific functions and their naming convention is just used to organize them.
    ///  </remarks>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="expectedValue"> The value we expect from the equation given.</param>
    /// <param name="variableValue"> This paramater is used when we have a variable in the equation.</param>
    private void AssertFormulaEquals(string formulaInput, double expectedValue, double variableValue = 0)
    {
        Formula currentFormula = new (formulaInput);
        Assert.AreEqual(expectedValue, currentFormula.Evaluate(variable => variableValue));
    }

    /// <summary>
    ///  <para>
    ///   This function takes in a formula string and attempts to evaluate the formula. It checks to make sure the result is a FormulaError Instance.
    ///  </para>
    ///  <remarks>
    ///   This function should only be used when the expected result is a FormulaError.
    ///  </remarks>
    /// </summary>
    /// <param name="formulaInput"> The formula we give to the Formula Constructor that is going to be evaluated.</param>
    /// <param name="variableValue"> This paramater is used when we have a variable in the equation.</param>
    private void AssertFormulaError(string formulaInput, double variableValue = 0)
    {
        Formula currentFormula = new (formulaInput);
        Assert.IsInstanceOfType<FormulaError>(currentFormula.Evaluate(variable => variableValue));
    }
}
