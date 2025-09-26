// <copyright file="FormulaSyntaxTests.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 8/28/2025 </date>

using System.ComponentModel;
using System.Security.Cryptography;
using CS3500.Formula;

namespace CS3500.FormulaTests;

/// <summary>
///   <para>
///     The following class stores several Test Methods that test the Formula constructor confirming that it works as intended.
///     Each test method is designed to test a specific syntactic rule that a formula must follow.
///   </para>
///   <remarks>
///    There may be some redundancy in some of the tests however this will be important when making the formula constructor.
///    It allows one to find exactly where their forumla constructor may be failing.
///   </remarks>
/// </summary>
[TestClass]
public class FormulaSyntaxTests
{
    /// <summary>
    ///  <para>
    ///   This tests makes sure that a formula with no tokens is not accepted by the constructor.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestNoTokens_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula(string.Empty));
    }

    /// <summary>
    ///  <para>
    ///    This test makes sure a single number token is accepted by the constructor.
    ///    In this case the number 5 should be accepted by the formula constructor.
    ///  </para>
    ///  <remarks>
    ///    This is a formula that is not expected to throw an exception.
    ///    In other words, the formula "5" is a valid formula.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOneTokenNumber_Valid( )
    {
        _ = new CS3500.Formula.Formula( "5" );
    }

    // --- Tests for Valid Token Rule ---

    /// <summary>
    ///  <para>
    ///   This test makes sure all valid characters are accepted by the constructor.
    ///   The test will use all characters that are accepted and none that are not allowed.
    /// </para>
    ///  <remarks>
    ///   This test is not expected to throw an exception. It contains only valid characters.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestAllValidTokens_Valid( )
    {
        _ = new CS3500.Formula.Formula( "5 + (3e2 - 4.2E-1) * AT34 / 8" );
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that an invalid token $ is not allowed into the constructor.
    ///   This test will use a simple formula with a $ which should cause it to throw Formula Format Exception.
    /// </para>
    /// <remarks>
    ///  This test is expected to throw an exception because of the invalid $.
    /// </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestDollarSignToken_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("5 + 2$"));
    }

    // --- Tests for Closing Parenthesis Rule

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with a closing parentheses appearing.
    ///   before an opening paranthesis is not accepted by the constructor.
    ///  </para>
    ///  <remarks>
    ///   This test is expected to throw an exception because of the unbalanced parentheses.
    ///   In other words the formula "5 + 2)" is invalid.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingParanthesisOnly_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("5 + 2)"));
    }

    // --- Tests for Balanced Parentheses Rule

    /// <summary>
    ///  <para>
    ///  This test makes sure that a formula with balanced parentheses is accepted by the constructor.
    /// </para>
    /// <remarks>
    ///  This test is not expected to throw an exception because the parentheses are balanced.
    ///  THe formula "(5 + 2) * (3 - 1)" should be accepted by the formula constructor.
    /// </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestBalancedParanthesis_Valid()
    {
        _ = new CS3500.Formula.Formula("(5 + 2) * (3 - 1)");
    }

    /// <summary>
    /// <para>
    ///  This test makes sure that a formula with unbalanced parentheses is not accepted by the constructor.
    ///  It has unbalanced parentheses and should throw an exception.
    /// </para>
    /// <remarks>
    ///  This test is expected to throw an exception because the parentheses are unbalanced.
    /// </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestUnbalancedParanthesis_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("(5 + 2 * (3 - 1)"));
    }

    // --- Tests for First Token Rule ---

    /// <summary>
    ///   <para>
    ///     Make sure a simple well formed formula is accepted by the constructor (the constructor
    ///     should not throw an exception).
    ///   </para>
    ///   <remarks>
    ///     This is an example of a test that is not expected to throw an exception.
    ///     In other words, the formula "1+1" has a valid first token (and is otherwise also correct).
    ///   </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenNumber_Valid( )
    {
        _ = new CS3500.Formula.Formula( "1+1" );
    }

    /// <summary>
    ///   <para>
    ///     This test makes sure a formula beginning with a parentheses is accepted by the constructor.
    ///     (The constructor should not throw an exception).
    ///   </para>
    ///   <remarks>
    ///     This is an example of a test that is not expected to throw an exception.
    ///     In other words, the formula "(1+1)" has a valid first token (and is otherwise also correct).
    ///   </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenParantheses_Valid( )
    {
        _ = new CS3500.Formula.Formula("(1+1)");
    }

    /// <summary>
    ///   <para>
    ///     This test makes sure a formula beginning with a variable is accepted by the constructor.
    ///     (The constructor should not throw an exception).
    ///   </para>
    ///   <remarks>
    ///     This is an example of a test that is not expected to throw an exception.
    ///     In other words, the formula "A1+1" has a valid first token (and is otherwise also correct).
    ///   </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenVariable_Valid( )
    {
        _ = new CS3500.Formula.Formula("A1+1");
    }

    /// <summary>
    ///   <para>
    ///     This test makes sure a formula beginning with an operator is not accepted by the constructor.
    ///     (The constructor should throw an exception).
    ///   </para>
    ///   <remarks>
    ///     This is an example of a test that is expected to throw an exception.
    ///     In other words, the formula "+1+1" begins with an invalid token (and is considered incorrect).
    ///   </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestFirstTokenOperator_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("+1+1"));
    }

    // --- Tests for  Last Token Rule ---

    /// <summary>
    ///  <para>
    ///    This test makes sure that a formula ending with a variable is accepted by the constructor.
    ///    (The constructor should not throw an exception).
    /// </para>
    ///  <remarks>
    ///   There is not a uniqe test to check for formulas that end with a number and formulas that end with a closing parantheses.
    ///   Those test have already been checked TestFirstTokenNumber and TestFirstTokenParantheses tests respectively.
    ///   Those tests would be redundant.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestLastTokenVariable_Valid( )
    {
        _ = new CS3500.Formula.Formula("6+C14");
    }

    /// <summary>
    ///  <para>
    ///    This test makes sure that a formula ending with an operator is not accepted by the constructor.
    ///    (The constructor should throw an exception).
    /// </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestLastTokenOperator_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>( ( ) => (_ = new CS3500.Formula.Formula("6+C14-")));
    }

    // --- Tests for Parentheses/Operator Following Rule ---

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula containing a variable following and opening parantheses is accepted by the constructor.
    ///   (The constructor should not throw an exception).
    ///  </para>
    ///  <remarks>
    ///   This is a test that is not expected to throw an exception.
    ///   In other words the formula "(A23 + 3)" is a valid formula.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestVariableFollowingParanthases_Valid( )
    {
        _ = new CS3500.Formula.Formula("(A23 + 3)");
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula containing a paranthases following another paranthases is accepted by the constructor.
    ///   (The constructor should not throw an exception).
    ///  </para>
    ///  <remakrs>
    ///  This is a test that is not expected to throw an exception.
    ///  In other words the formula "((5 + 4) + 3)" is a valid formula.
    ///  </remakrs>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestParanthasesFollowingParanthases_Valid( )
    {
        _ = new CS3500.Formula.Formula("((5 + 4) + 3)");
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with an operator following an opening paranthases is not accepted by the constructor.
    ///   (The constructor should throw a ForumlaFormatException).
    ///  </para>
    ///  <remarks>
    ///   This is a test that is expected to throw an exception.
    ///   In other words the formula "" is an invalid formula.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOperatorFollowingParanthases_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("5 (+ 3)"));
    }

    // --- Tests for Extra Following Rule ---

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with a closing paranthases following a closing paranthases accepted by the constructor.
    ///   (The constructor should not throw an exception).
    ///   This test is simoultaneously testing an operator following a closing parantheses.
    ///  </para>
    ///  <remarks>
    ///   This is a test that is not expected to throw an exception.
    ///   In other words the formula "(5 + (4 + 2)) / 2" is a valid formula.
    ///  </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestParanthasesFollowingClosingParantheses_Valid( )
    {
        _ = new CS3500.Formula.Formula("(5 + (4 + 2)) / 2");
    }

    /// <summary>
    /// <para>
    ///  This test makes sure that a forumla with a closing paranthases following a variable is accepted by the constructor.
    ///  (The constructor should not throw an exception).
    /// </para>
    /// <remarks>
    ///  This is a test that is not expected to throw an exception.
    ///  In other words the formula "(3 + A1)" is a valid formula.
    /// </remarks>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestParanthesesFollowingVariable_Valid( )
    {
        _ = new CS3500.Formula.Formula("(3 + A1)");
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with an opening paranthases followed immidiately by a closing parantheses is not accepted by the constructor.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestClosingParanthesesFollowingOpeningParantheses_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>( ( ) => _ = new CS3500.Formula.Formula("5 + () + 3"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with a number following another number fails the constructor.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestNumberFollowingNumber_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("5 3 + 2"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with an operator following another operator fails throws a FormulaFormatException.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOperatorFollowingOperator_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("1 + + 1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a formula with an opening paranthases folloiwng a closing parantheses fails the constructor.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void FormulaConstructor_TestOpeningParanthesesFollowingClosingParantheses_Invalid()
    {
        Assert.ThrowsExactly<FormulaFormatException>(() => _ = new CS3500.Formula.Formula("(5 + 3)(2 + 1)"));
    }

    // --- Tests for Other functions in the formula class ---

    /// <summary>
    ///  <para>
    ///   The following is a test that makes sure the correct variables are returned from the GetVariables method.
    ///  </para>
    ///  <remarks>
    ///   The formula used in this test is "A1 + B2 - C3 * D4 / E5 + A1". and should return the variables A1, B2, C3, D4, and E5.
    ///  </remarks>
    ///  </summary>
    [TestMethod]
    public void GetVariables_TestGetVariables_Valid( )
    {
        CS3500.Formula.Formula formula = new CS3500.Formula.Formula("A1 + B2 - C3 * D4 / E5 + A1");
        HashSet<string> expectedVariables = new HashSet<string> { "A1", "B2", "C3", "D4", "E5" };
        HashSet<string> actualVariables = new HashSet<string>(formula.GetVariables());
        CollectionAssert.AreEquivalent(expectedVariables.ToList(), actualVariables.ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the canonical form function returns the correct cannonical form of a formula.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void ToString_TestCanonicalForm_Valid( )
    {
        CS3500.Formula.Formula formula = new("a1 + 2 - c3 *D4 /5 + A1");
        string expectedCanonicalForm = "A1+2-C3*D4/5+A1";
        string actualCanonicalForm = formula.ToString();
        Assert.AreEqual(expectedCanonicalForm, actualCanonicalForm);
    }
}
