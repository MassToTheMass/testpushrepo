# Formula Tests

Author: Mason Christopherson\
Date: 9/3/2025

---
## Project Description

This project contains the Formula tests for the Formula project. There is a file [FormulaTests](FormulaSyntaxTests.cs) which contains a test class containing all of the formula tests. These tests use valid and invalid formulas to check whether the forumla constructor is functioning the way it should.

#### Example Test
```csharp
    [TestMethod]
    public void FormulaConstructor_TestOneTokenNumber_Valid( )
    {
        _ = new Formula( "5" );
    }
   ```

---
## Log

9/3/2025 - Added ReadME with info\
8/28/2025 - Submitted all FormulaTests\
8/20/2025 - Started Working on FormulaTests\
