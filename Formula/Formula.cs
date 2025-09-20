// <copyright file="Formula_PS2.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <summary>
//   <para>
//     This code is provides to start your assignment.  It was written
//     by Profs Joe, Danny, and Jim.  You should keep this attribution
//     at the top of your code where you have your header comment, along
//     with the other required information.
//   </para>
//   <para>
//     Produced for UofU CS3500, Fall 2025
//     Modified by: Mason Christopherson
//   </para>
// </summary>

namespace CS3500.Formula;

using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
///   <para>
///     This class represents formulas written in standard infix notation using standard precedence
///     rules.  The allowed symbols are non-negative numbers written using double-precision
///     floating-point syntax; variables that consist of one ore more letters followed by
///     one or more numbers; parentheses; and the four operator symbols +, -, *, and /.
///   </para>
///   <para>
///     Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
///     a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
///     and "x 23" consists of a variable "x" and a number "23".  Otherwise, spaces are to be removed.
///   </para>
///   <para>
///     For Assignment Two, you are to implement the following functionality:
///   </para>
///   <list type="bullet">
///     <item>
///        Formula Constructor which checks the syntax of a formula.
///     </item>
///     <item>
///        Get Variables
///     </item>
///     <item>
///        ToString
///     </item>
///   </list>
/// </summary>
public class Formula
{
    /// <summary>
    ///   All variables are letters followed by numbers.  This pattern
    ///   represents valid variable name strings.
    /// </summary>
    private const string VariableRegExPattern = @"[a-zA-Z]+\d+";

    /// <summary>
    ///  <para>
    ///   This pattern represents valid number strings.  It allows for scientific notation.
    ///  </para>
    /// </summary>
    private const string NumberRegExPattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";

    /// <summary>
    ///  <para>
    ///   This is a variable that stores the cannonical form of the formula.
    ///   This allows us to use our "getter" method to access the cannonical form in O(1) time.
    ///  </para>
    /// </summary>
    private string cannonicalForm = string.Empty;

    /// <summary>
    ///   Initializes a new instance of the <see cref="Formula"/> class.
    ///   <para>
    ///     Creates a Formula from a string that consists of an infix expression written as
    ///     described in the class comment.  If the expression is syntactically incorrect,
    ///     throws a FormulaFormatException with an explanatory Message.  See the assignment
    ///     specifications for the syntax rules you are to implement.
    ///   </para>
    ///   <para>
    ///     Non Exhaustive Example Errors:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///        Invalid variable name, e.g., x, x1x  (Note: x1 is valid, but would be normalized to X1)
    ///     </item>
    ///     <item>
    ///        Empty formula, e.g., string.Empty
    ///     </item>
    ///     <item>
    ///        Mismatched Parentheses, e.g., "(("
    ///     </item>
    ///     <item>
    ///        Invalid Following Rule, e.g., "2x+5"
    ///     </item>
    ///   </list>
    /// </summary>
    /// <param name="formula"> The string representation of the formula to be created.</param>
    public Formula(string formula)
    {
        // Get the tokens from the formula using the GetTokens method provided below.
        List<string> tokens = GetTokens(formula);

        // Check for empty formula.
        CheckForEmptyTokens(tokens);

        // Check for balanced paranthases.
        CheckForBalancedParanthases(tokens);

        // Check for valid tokens.
        CheckForValidTokens(tokens);

        // Check the first token to ensure that it is valid.
        CheckFirstTokenValid(tokens[0]);

        // Check the last token to ensure that it is valid.
        CheckLastTokenValid(tokens[^1]);

        // Check for tokens that follow operators and opening parenthases.
        CheckTokensFollowingNumbers(tokens);

        // Check for tokens that follow numbers, variables, and closing parenthases
        CheckTokensFollowingOperators(tokens);

        // Convert the tokens to a cannonical form and store it in the cannonicalForm field.
        ConvertToCannonicalForm(tokens);
    }

    /// <summary>
    ///   <para>
    ///     Returns a set of all the variables in the formula.
    ///   </para>
    ///   <remarks>
    ///     Important: no variable may appear more than once in the returned set, even
    ///     if it is used more than once in the Formula.
    ///   </remarks>
    ///   <para>
    ///     For example, if N is a method that converts all the letters in a string to upper case:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>new("x1+y1*z1").GetVariables() should enumerate "X1", "Y1", and "Z1".</item>
    ///     <item>new("x1+X1"   ).GetVariables() should enumerate "X1".</item>
    ///   </list>
    /// </summary>
    /// <returns> the set of variables (string names) representing the variables referenced by the formula. </returns>
    public ISet<string> GetVariables()
    {
        List<string> tokens = GetTokens(cannonicalForm);
        HashSet<string> variables = [];
        foreach (string token in tokens)
        {
            if (IsVar(token))
            {
                variables.Add(token.ToUpper());
            }
        }

        return variables;
    }

    /// <summary>
    ///  <para>
    ///   Checks to see if the given token is a valid token.
    ///  </para>
    /// </summary>
    private bool IsValidToken(string token)
    {
        return token == "(" || token == ")" || token == "+" || token == "-" || token == "*" || token == "/" || IsVar(token) || IsNumber(token);
    }

    /// <summary>
    ///  <para>
    ///   Check the tokens to make sure there is at least one token.
    ///  </para>
    /// </summary>
    private void CheckForEmptyTokens(List<string> tokens)
    {
        if (tokens.Count == 0)
        {
            throw new FormulaFormatException("The formula cannot be empty.");
        }
    }

    /// <summary>
    ///  <para>
    ///   This method checks to make sure the parentheses are balanced.
    ///  </para>
    ///  <remarks>
    ///   The method has the ability to tell whether a closing paranthases appeared before an opening paranthases somewhere in the middle.
    ///   As well as telling whether the paranthases are simply balanced.
    ///  </remarks>
    /// </summary>
    private void CheckForBalancedParanthases(List<string> tokens)
    {
        int paranthasesCounter = 0;
        foreach (string token in tokens)
        {
            if (token == "(")
            {
                paranthasesCounter++;
            }
            else if (token == ")")
            {
                paranthasesCounter--;
            }

            if (paranthasesCounter < 0)
            {
                throw new FormulaFormatException("Found closing paranthases before opening paranthases");
            }
        }

        if (paranthasesCounter != 0)
        {
            throw new FormulaFormatException("The paranthases are not balanced");
        }
    }

    /// <summary>
    ///  <para>
    ///   Checks the tokens to make sure they are all valid tokens.
    ///  </para>
    ///  <remarks>
    ///   Only valid tokens are:
    ///   <list type="bullet">"
    ///   <item>left paren</item>
    ///   <item>right paren</item>
    ///   <item>one of the four operator symbols</item>
    ///   <item>numbers (scientific notation is allowed)</item>
    ///   <item>variables</item>
    ///  </remarks>
    /// </summary>
    private void CheckForValidTokens(List<string> tokens)
    {
        foreach (string token in tokens)
        {
            if (!IsValidToken(token))
            {
                throw new FormulaFormatException($"The token {token} is not a valid token.");
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   Checks the first token to see if it specifically is a valid token.
    ///   ie. it must be a valid token and must not be an operator or a closing paranthases.
    ///  </para>
    /// </summary>
    private void CheckFirstTokenValid(string token)
    {
        if (token == "+" || token == "-" || token == "*" || token == "/" || token == ")")
        {
            throw new FormulaFormatException($"The first token {token} is not a valid first token.");
        }
    }

    /// <summary>
    ///  <para>
    ///   Checks the given token to see if it specifically is a valid token.
    ///   ie. it must be a valid token and must not be an operator or an opening paranthases.
    ///  </para>
    /// </summary>
    private void CheckLastTokenValid(string token)
    {
        if (token == "+" || token == "-" || token == "*" || token == "/" || token == "(")
        {
            throw new FormulaFormatException($"The last token {token} is not a valid last token.");
        }
    }

    /// <summary>
    ///  <para>
    ///   This functions makes sure that for any parenthases or operator token, the following token is one of the following.
    ///   <list type="bullet">
    ///     <item>number</item>
    ///     <item>variable</item>
    ///     <item>opening paranthases</item>
    ///  </para>
    /// </summary>
    private void CheckTokensFollowingNumbers(List<string> tokens)
    {
        // Need to use for int i list because we need access to the current token and the next token.
        for (int i = 0; i < tokens.Count - 1; i++)
        {
            string token = tokens[i];
            string nextToken = tokens[i + 1];
            if ((token == "(" || token == "+" || token == "-" || token == "*" || token == "/") &&
                !(IsNumber(nextToken) || IsVar(nextToken) || nextToken == "("))
            {
                throw new FormulaFormatException($"The token {token} cannot be followed by {nextToken}.");
            }
            else if ((token == ")" || IsNumber(token) || IsVar(token)) &&
                     !(nextToken == ")" || nextToken == "+" || nextToken == "-" || nextToken == "*" || nextToken == "/"))
            {
                throw new FormulaFormatException($"The token {token} cannot be followed by {nextToken}.");
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   This function makes sure that any token that follows a number, a variable, or a closing paranthases is one of the following.
    ///   <list type="bullet">
    ///   <item>operator</item>
    ///   <item>closing parenthases</item>
    ///  </para>
    /// </summary>
    private void CheckTokensFollowingOperators(List<string> tokens)
    {
        // Need to use for int i list because we need access to the current token and the next token.
        for (int i = 0; i < tokens.Count - 1; i++)
        {
            string token = tokens[i];
            string nextToken = tokens[i + 1];

            // if the current token is not an operator or an opening paranthases it must be a number, variable, or closing paranthases because of our previous check on all valid characters.
            if (token != "+" && token != "-" && token != "/" && token != "*" && token != "(")
            {
                if (nextToken != "+" && nextToken != "-" && nextToken != "/" && nextToken != "*" && nextToken != ")")
                {
                    throw new FormulaFormatException($"The token {token} cannot be followed by {nextToken}.");
                }
            }
        }
    }

    /// <summary>
    ///   Reports whether "token" is a variable.  It must be one or more letters
    ///   followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a variable. </param>
    /// <returns> true if the string matches the requirements, e.g., A1 or a1. </returns>
    private static bool IsVar(string token)
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the variable
        string standaloneVarPattern = $"^{VariableRegExPattern}$";
        return Regex.IsMatch(token, standaloneVarPattern);
    }

    /// <summary>
    ///  <para>
    ///   Reports whether "token" is a number, this regex pattern allows for scientific notation.
    ///  </para>
    /// </summary>
    private static bool IsNumber(string token)
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the number
        string standaloneNumberPattern = $"^{NumberRegExPattern}$";
        return Regex.IsMatch(token, standaloneNumberPattern, RegexOptions.IgnorePatternWhitespace);
    }

    /// <summary>
    ///   <para>
    ///     Given an expression, enumerates the tokens that compose it.
    ///   </para>
    ///   <para>
    ///     Tokens returned are:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>left paren</item>
    ///     <item>right paren</item>
    ///     <item>one of the four operator symbols</item>
    ///     <item>a string consisting of one or more letters followed by one or more numbers</item>
    ///     <item>a double literal</item>
    ///     <item>and anything that doesn't match one of the above patterns</item>
    ///   </list>
    ///   <para>
    ///     There are no empty tokens; white space is ignored (except to separate other tokens).
    ///   </para>
    /// </summary>
    /// <param name="formula"> A string representing an infix formula such as 1*B1/3.0. </param>
    /// <returns> The ordered list of tokens in the formula. </returns>
    private static List<string> GetTokens(string formula)
    {
        List<string> results = [];

        string lpPattern = @"\(";
        string rpPattern = @"\)";
        string opPattern = @"[\+\-*/]";
        string doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
        string spacePattern = @"\s+";

        // Overall pattern
        string pattern = string.Format(
                                        "({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
                                        lpPattern,
                                        rpPattern,
                                        opPattern,
                                        VariableRegExPattern,
                                        doublePattern,
                                        spacePattern);

        // Enumerate matching tokens that don't consist solely of white space.
        foreach (string s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
        {
            if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
            {
                results.Add(s);
            }
        }

        return results;
    }

    /// <summary>
    ///   <para>
    ///     Returns a string representation of a canonical form of the formula.
    ///   </para>
    ///   <para>
    ///     The string will contain no spaces.
    ///   </para>
    ///   <para>
    ///     If the string is passed to the Formula constructor, the new Formula
    ///     will be such that this.ToString() == f.ToString().
    ///   </para>
    ///   <para>
    ///     All of the variables in the string will be normalized.  This
    ///     means capital letters.
    ///   </para>
    ///   <para>
    ///       For example:
    ///   </para>
    ///   <code>
    ///       new("x1 + y1").ToString() should return "X1+Y1"
    ///       new("X1 + 5.0000").ToString() should return "X1+5".
    ///   </code>
    ///   <para>
    ///     This code should execute in O(1) time.
    ///   <para>
    /// </summary>
    /// <returns>
    ///   A canonical version (string) of the formula. All "equal" formulas
    ///   should have the same value here.
    /// </returns>
    public override string ToString()
    {
        return cannonicalForm;
    }

    /// <summary>
    ///  <para>
    ///   This function converts the tokens that are given to a connonical form and stores it in the cannonicalForm field.
    ///   This allows us to later grab the cannonical form in O(1) time.
    ///  </para>
    /// </summary>
    private void ConvertToCannonicalForm(List<string> tokens)
    {
        foreach (string token in tokens)
        {
            if (IsVar(token))
            {
                cannonicalForm += token.ToUpper();
            }
            else if (IsNumber(token))
            {
                double number = double.Parse(token);
                cannonicalForm += number.ToString();
            }
            else
            {
                cannonicalForm += token;
            }
        }
    }

    /// <summary>
    /// <para>
    /// Reports whether f1 == f2, using the notion of equality from the <see cref="Equals"/> method.
    /// </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are the same.</returns>
    public static bool operator ==(Formula f1, Formula f2)
    {
        return f1.Equals(f2);
    }

    /// <summary>
    /// <para>
    /// Reports whether f1 != f2, using the notion of equality from the <see cref="Equals"/> method.
    /// </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are not equal to each other.</returns>
    public static bool operator !=(Formula f1, Formula f2)
    {
        return !(f1 == f2);
    }

    /// <summary>
    /// <para>
    /// Determines if two formula objects represent the same formula.
    /// </para>
    /// <para>
    /// By definition, if the parameter is null or does not reference
    /// a Formula Object then return false.
    /// </para>
    /// <para>
    /// Two Formulas are considered equal if their canonical string representations
    /// (as defined by ToString) are equal.
    /// </para>
    /// </summary>
    /// <param name="obj"> The other object.</param>
    /// <returns>
    /// True if the two objects represent the same formula.
    /// </returns>
    public override bool Equals(object? obj)
    {
        if (obj == null)
        {
            return false;
        }
        else
        {
            if (this.ToString() == obj.ToString())
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// <para>
    /// Evaluates this Formula, using the lookup delegate to determine the values of
    /// variables.
    /// </para>
    /// <remarks>
    /// When the lookup method is called, it will always be passed a Normalized (capitalized)
    /// variable name. The lookup method will throw an ArgumentException if there is
    /// not a definition for that variable token.
    /// </remarks>
    /// <para>
    /// If no undefined variables or divisions by zero are encountered when evaluating
    /// this Formula, the numeric value of the formula is returned. Otherwise, a
    /// FormulaError is returned (with a meaningful explanation as the Reason property).
    /// </para>
    /// <para>
    /// This method should never throw an exception.
    /// </para>
    /// </summary>
    /// <param name="lookup">
    /// <para>
    /// Given a variable symbol as its parameter, lookup returns the variable's (double) value
    /// (if it has one) or throws an ArgumentException (otherwise). This method should expect
    /// variable names to be capitalized.
    /// </para>
    /// </param>
    /// <returns> Either a double or a formula error, based on evaluating the formula.</returns>
    public object Evaluate(Lookup lookup)
    {
        Stack<double> valueStack = new ();
        Stack<string> operatorStack = new ();
        List<string> tokens = GetTokens(this.ToString());
        foreach (string token in tokens)
        {
            if (IsNumber(token) || IsVar(token)) // if token is a number or a variable
            {
                double numberToken;
                if (IsVar(token)) // deal with variables by converting them to doubles or returning the Error
                {
                    try
                    {
                        double.TryParse(lookup(token).ToString(), out numberToken);
                    }
                    catch (ArgumentException)
                    {
                        return new FormulaError($"Undefined Variable {token}");
                    }
                }
                else
                {
                    numberToken = double.Parse(token);
                }

                if (operatorStack.Count == 0)
                {
                    valueStack.Push(numberToken);
                }
                else if (operatorStack.Peek() == "/" || operatorStack.Peek() == "*")
                {
                    if (double.Parse(token) == 0)
                    {
                        return new FormulaError("Division By Zero");
                    }

                    valueStack.Push(OperatorDispatchEvaluate(valueStack.Pop(), double.Parse(token), operatorStack.Pop()));
                }
                else
                {
                    valueStack.Push(numberToken);
                }
            }
            else if (token == "+" || token == "-") // if token is + or -
            {
                if (operatorStack.Count == 0)
                {
                    operatorStack.Push(token);
                }
                else if (operatorStack.Peek() == "+" || operatorStack.Peek() == "-")
                {
                    double numberOne = valueStack.Pop();
                    double numberTwo = valueStack.Pop();

                    valueStack.Push(OperatorDispatchEvaluate(numberTwo, numberOne, operatorStack.Pop()));
                    operatorStack.Push(token);
                }
                else
                {
                    operatorStack.Push(token);
                }
            }
            else if (token == "*" || token == "/" || token == "(") // if token is *, /, ) push it onto the operator stack
            {
                operatorStack.Push(token);
            }
            else // if its not any of the other tokens it must be a )
            {
                if (operatorStack.Peek() == "+" || operatorStack.Peek() == "-")
                {
                    EvaluateStacks();
                }

                operatorStack.Pop(); // this should be a (
                if (operatorStack.Count == 0)
                {
                    continue;
                }
                else if (operatorStack.Peek() == "*" || operatorStack.Peek() == "/")
                {
                    if (operatorStack.Peek() == "/" && valueStack.Peek() == 0)
                    {
                        return new FormulaError("Divide By Zero");
                    }

                    EvaluateStacks();
                }
            }
        }

        if (!(operatorStack.Count == 0))
        {
            double numberOne = valueStack.Pop();
            double numberTwo = valueStack.Pop();

            return OperatorDispatchEvaluate(numberTwo, numberOne, operatorStack.Pop());
        }
        else
        {
            return valueStack.Pop();
        }

        /// <summary>
        /// This function contains the repeated functionality of popping the value stack twice and applying the top operator to the two values.
        /// The funciton will return the performed operation using the Dispatch function while also popping the stacks appropriately.
        /// It will add the final value back onto the value stack.
        /// </summary>
        void EvaluateStacks()
        {
            double numberOne = valueStack.Pop();
            double numberTwo = valueStack.Pop();

            valueStack.Push(OperatorDispatchEvaluate(numberTwo, numberOne, operatorStack.Pop()));
        }
    }

    /// <summary>
    ///  <para>
    ///   This function takes in two values and a string operator. The function will dispatch the string to the corresponding operator then evaluate and return the result.
    ///  </para>
    /// </summary>
    private double OperatorDispatchEvaluate(double valueOne, double valueTwo, string operatorToken)
    {
        double result = operatorToken switch
        {
            "+" => valueOne + valueTwo,
            "-" => valueOne - valueTwo,
            "*" => valueOne * valueTwo,
            "/" => valueOne / valueTwo,
            _ => throw new ArgumentException() // This line will never be reached but the compiler thinks it is needed so ignore for code coverage purposes
        };
        return result;
    }

    /// <summary>
    /// <para>
    /// Returns a hash code for this Formula. If f1.Equals(f2), then it must be the
    /// case that f1.GetHashCode() == f2.GetHashCode(). Ideally, the probability that two
    /// randomly-generated unequal Formulas have the same hash code should be extremely small.
    /// </para>
    /// </summary>
    /// <returns> The hashcode for the object. </returns>
    public override int GetHashCode()
    {
        int hash = 17;
        string[] splitFormula = this.ToString().Split();
        foreach (string token in splitFormula)
        {
            hash += token.GetHashCode();
            hash *= 17;
        }

        return hash;
    }
}

    /// <summary>
    /// Used as a possible return value of the Formula.Evaluate method.
    /// </summary>
    public class FormulaError
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormulaError"/> class.
        /// <para>
        /// Constructs a FormulaError containing the explanatory reason.
        /// </para>
        /// </summary>
        /// <param name="message"> Contains a message for why the error occurred.</param>
        public FormulaError(string message)
        {
            Reason = message;
        }

        /// <summary>
        /// Gets the reason why this FormulaError was created.
        /// </summary>
        public string Reason { get; private set; }
    }

/// <summary>
/// Any method meeting this type signature can be used for
/// looking up the value of a variable. In general the expected behavior is that
/// the Lookup method will "know" about all variables in a formula
/// and return their appropriate value.
/// </summary>
/// <exception cref="ArgumentException">
/// If a variable name is provided that is not recognized by the implementing method,
/// then the method should throw an ArgumentException.
/// </exception>
/// <param name="variableName">
/// The name of the variable (e.g., "A1") to lookup.
/// </param>
/// <returns> The value of the given variable (if one exists). </returns>
public delegate double Lookup(string variableName);

/// <summary>
///   Used to report syntax errors in the argument to the Formula constructor.
/// </summary>
public class FormulaFormatException : Exception
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaFormatException"/> class.
    ///   <para>
    ///      Constructs a FormulaFormatException containing the explanatory message.
    ///   </para>
    /// </summary>
    /// <param name="message"> A developer defined message describing why the exception occured.</param>
    public FormulaFormatException(string message)
        : base(message)
    {
        // All this does is call the base constructor. No extra code needed.
    }
}
