# Formula Tests

Author: Mason Christopherson\
Date: 9/3/2025

---
## Project Description

This project contains the Formula tests for the Formula project and the FormulaEvaluation.\
[FormulaSyntaxTests](FormulaSyntaxTests.cs) contains a test class containing all of the formula tests for the syntax. These tests use valid and invalid formulas to check whether the forumla constructor is functioning the way it should.\
[FormulaEvaluationTests](EvaluationTests.cs) contains the tests for evaluation of the formula.

#### Example Test
```csharp
    [TestMethod]
    public void FormulaConstructor_TestOneTokenNumber_Valid( )
    {
        _ = new Formula( "5" );
    }
   ```

#### Time Spent

I think the formula evaluation tests will take me 4 hours to make, I would like to try being more thorough with my tests and hopefully still avoiding redundancy.\
The tests actually took me 5 hours however, I believe I was much more thorough. I also made use of datarows which were new to me but appear to have greater organization and reusability while still allowing me to distinguish my tests from each other.


#### Resources

I had Aiden Gabbitas help me find the issue with my MsTest software. Originally the software was not allowing me to use Assert.ThrowsExactly however after he suggested I update my MsTest Software it fixed the issue.\
I originally consulted ChatGPT with the issue however it appeared to provide nothing.

I got the idea to use DataRows from Aiden and Simeon. They simply explained that their testing methods were much better and explained that they allow you to reuse functions and allow you to still see individual tests fail.
---
## Log

9/17/2025 - Updated ReadME to contain pre-EvaluationTest information\
9/3/2025 - Added ReadME with info\
8/28/2025 - Submitted all FormulaTests\
8/20/2025 - Started Working on FormulaTests\
