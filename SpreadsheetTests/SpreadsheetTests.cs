// <copyright file="SpreadsheetTests.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/24/2025 </date>

using CS3500.Formulas;
using CS3500.Spreadsheets;

namespace SpreadsheetLibTests;

/// <summary>
///  <para>
///   This is the test class that contains all of the tests for the Spreadsheet class.
///  </para>
/// </summary>
[TestClass]
public sealed class SpreadsheetTests
{
    /// <summary>
    ///  <para>
    ///   This test method makes sure that cells that are added and have data inputted correctly are stored and retrieved.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetNamesOfALlEmptyCells_RetrieveTwoCells_Valid()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "5");
        spreadsheet.SetContentsOfCell("B1", "8");
        Assert.IsTrue(new HashSet<string> { "A1", "B1" }.SetEquals(spreadsheet.GetNamesOfAllNonemptyCells()));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure the the contents of a cell are properly set and retrieved as a double.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_RetrieveFiveDouble_Valid()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "5.0");
        Assert.AreEqual(5.0, spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure the the contents of a cell are properly set and retrieved as a double.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_RetrieveFourString_Valid()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "Four");
        Assert.AreEqual("Four", spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure the the contents of a cell are properly set and retrieved as a double.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_RetrieveFormula_Valid()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "=3+A2");
        Assert.AreEqual(new Formula("3+A2"), spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Makes sure we return an empty set when the spreadsheet has no cells.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_EmptySpreadsheet_ReturnsEmpty()
    {
        Spreadsheet spreadsheet = new();
        Assert.IsFalse(spreadsheet.GetNamesOfAllNonemptyCells().Any());
    }

    /// <summary>
    ///  <para>
    ///   Setting a cell to an empty string should not set that cell.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_CellSetToEmptyString_NotIncluded()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", string.Empty);
        Assert.IsFalse(spreadsheet.GetNamesOfAllNonemptyCells().Contains("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Overwriting clears content from a cell.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_CellOverwrittenWithEmpty_RemovedFromSet()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "5");
        spreadsheet.SetContentsOfCell("A1", string.Empty);
        Assert.IsFalse(spreadsheet.GetNamesOfAllNonemptyCells().Contains("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Appropriately deal with case mismatch ie. a1 instead of A1.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_CaseSensitivity_OnlyOneCellAdded()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("a1", "5");
        Assert.IsTrue(spreadsheet.GetNamesOfAllNonemptyCells().Contains("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Formula depending on an empty cell.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_FormulaRefersToEmptyCell_FormulaStillStored()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "=B1+5");
        Assert.IsTrue(spreadsheet.GetNamesOfAllNonemptyCells().Contains("A1"));
        Assert.AreEqual(new Formula("B1+5"), spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Create spreadsheet with circular dependency should throw circular exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_CellDependesOnItself_CircularException()
    {
        Spreadsheet spreadsheet = new();
        Assert.ThrowsExactly<CircularException>( () => spreadsheet.SetContentsOfCell("AB23", "=4 / 3 + AB23"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that retrieveing information from an invalid cell throws an exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_RetrieveFromInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new();
        Assert.ThrowsExactly<InvalidNameException>( () => spreadsheet.GetCellContents("1A"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that a cell that has nothing in it returns an empty string.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_RetrieveFromEmptyCell_ReturnsEmptyString()
    {
        Spreadsheet spreadsheet = new();
        Assert.AreEqual(string.Empty, spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that setting a cell to a double with an invalid name throws name exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_SetDoubleInInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new();
        Assert.ThrowsExactly<InvalidNameException>( () => spreadsheet.SetContentsOfCell("1A", "5.0"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that setting a cell to a string with an invalid name throws name exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_SetStringInInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new();
        Assert.ThrowsExactly<InvalidNameException>(() => spreadsheet.SetContentsOfCell("1A", "I like cells"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that setting a cell to a formula with an invalid name throws name exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_SetFormulaInInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new();
        Assert.ThrowsExactly<InvalidNameException>(() => spreadsheet.SetContentsOfCell("23", "=5+3+z1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that the spreadsheet can appropriately allocate a large number of dependencies.
    ///  </para>
    ///  <remakrs>
    ///   The following test was provided by ChatGPT to stress test the dependency graph and recalculation logic.
    ///  </remakrs>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_LargeDependencyGraph_RecalculatesCorrectly()
    {
        Spreadsheet spreadsheet = new();

        // creates cells A1 through A20 where each cell depends on the previous one
        spreadsheet.SetContentsOfCell("A1", "1.0");
        for (int i = 2; i <= 20; i++)
        {
            spreadsheet.SetContentsOfCell($"A{i}", $"=A{i - 1} + 1");
        }

        // Add some more dependencies that are dependent on some of the original 20
        spreadsheet.SetContentsOfCell("B1", "=A10 * 2");
        spreadsheet.SetContentsOfCell("B2", "=A15 + B1");
        spreadsheet.SetContentsOfCell("C1", "=B2 - A5");

        // change A1 to force recalculation of everything downstream
        var changed = spreadsheet.SetContentsOfCell("A1", "100.0");

        // create our expected result of the change graph
        // the changes include A1 through A20, B1, B2, and C1
        var expected = new HashSet<string>();
        for (int i = 1; i <= 20; i++)
        {
            expected.Add($"A{i}");
        }

        expected.Add("B1");
        expected.Add("B2");
        expected.Add("C1");

        CollectionAssert.AreEquivalent(expected.ToList(), changed.ToList());

        // overwrite B1 to remove its dependencies on A10 and everything beyond
        changed = spreadsheet.SetContentsOfCell("B1", "999.0");

        // now the only things that depend on B1 are B2 and C1 so the change graph should be smaller
        expected = new HashSet<string> { "B1", "B2", "C1" };

        CollectionAssert.AreEquivalent(expected.ToList(), changed.ToList());

        // Add some more dependencies
        spreadsheet.SetContentsOfCell("D1", "=C1 + A20");
        spreadsheet.SetContentsOfCell("E1", "=D1 + B2");

        changed = spreadsheet.SetContentsOfCell("A20", "777.0");

        expected = new HashSet<string> { "A20", "D1", "E1" };

        CollectionAssert.AreEquivalent(expected.ToList(), changed.ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that if circular exception is reached that the data remain unmodified.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_CircularDependency_DoesNotCorruptState()
    {
        Spreadsheet spreadsheet = new();

        // start the spreadsheet with valid data
        spreadsheet.SetContentsOfCell("A1", "5");
        spreadsheet.SetContentsOfCell("B1", "=A1 + 2");

        // create a circular dependency
        try
        {
            spreadsheet.SetContentsOfCell("A1", "=B1 + 3");
        }
        catch (CircularException)
        {
            // cartch the circular exception so that we can check if the spreadsheet kept the old data rather than modifying it
        }

        // verify the old data is the same
        var contents = spreadsheet.GetCellContents("A1");
        Assert.AreEqual(5.0, contents, "Spreadsheet did not roll back after CircularException.");
    }

    /// <summary>
    ///  <para>
    ///   This method saves a file to make sure the Save method is working. It avoids using the load method and just checks if a file exists.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Save_SaveBlankSpreadsheet_FileCreated()
    {
        Spreadsheet spreadsheet = new();
        string filePath = "spreadsheet1.json";
        try
        {
            spreadsheet.Save(filePath);
            Assert.IsTrue(File.Exists(filePath), "File was not created.");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   This method saves a file then loads it to make sure the load funciton is working properly.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Load_LoadBlankSpreadsheet_FileCreated()
    {
        Spreadsheet spreadsheet = new();
        string filePath = "spreadsheet2.json";
        try
        {
            spreadsheet.Save(filePath);
            Spreadsheet loadedSpreadsheet = new();

            loadedSpreadsheet.Load(filePath);
            Assert.IsFalse(spreadsheet.GetNamesOfAllNonemptyCells().Any(), "Spreadsheet should remain empty after saving and loading.");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   This method saves some data then loads it to make sure the load funciton is properly populating the spreadsheet.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Load_LoadSpreadsheetWithData_FileCreatedAndDataIntact()
    {
        Spreadsheet spreadsheet = new();
        string filePath = "spreadsheet3.json";
        try
        {
            spreadsheet.SetContentsOfCell("A1", "5");
            spreadsheet.SetContentsOfCell("B1", "=A1 + 2");
            spreadsheet.SetContentsOfCell("C1", "Hello, World!");

            spreadsheet.Save(filePath);

            Spreadsheet loadedSpreadsheet = new();
            loadedSpreadsheet.Load(filePath);

            // verify the data is the same
            Assert.AreEqual(5.0, loadedSpreadsheet.GetCellContents("A1"), "Cell A1 did not match after loading.");
            Assert.AreEqual(new Formula("A1 + 2"), loadedSpreadsheet.GetCellContents("B1"), "Cell B1 did not match after loading.");
            Assert.AreEqual("Hello, World!", loadedSpreadsheet.GetCellContents("C1"), "Cell C1 did not match after loading.");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   This test checks to make sure that getting a cell value returns the appropriate value and not just the contents.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellValue_GetFormulaValue_ReturnsCorrectValue()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "5.0");
        spreadsheet.SetContentsOfCell("B1", "=A1 + 3");
        var value = spreadsheet.GetCellValue("B1");
        Assert.AreEqual(8.0, value, "Formula in B1 did not evaluate to the correct value.");
    }

    /// <summary>
    ///  <para>
    ///   Makes sure that getting a cell value that refers to an empty cell returns string.Empty.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellValue_FormulaRefersToEmptyCell_ReturnsStringEmpty()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "=B1 + 3");
        var value = spreadsheet.GetCellValue("A2");
        Assert.AreEqual(value, string.Empty);
    }

    /// <summary>
    ///  <para>
    ///   Makes sure that getting the value of a cell with a string returns the string.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellValue_CellWithString_ReturnsString()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "Hello, World!");
        var value = spreadsheet.GetCellValue("A1");
        Assert.AreEqual("Hello, World!", value, "Cell value did not match the string content.");
    }

    /// <summary>
    ///  <para>
    ///   Makes sure that getting the value of a cell with a double returns the double.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellValue_CellWithDouble_ReturnsDouble()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "42.0");
        var value = spreadsheet.GetCellValue("A1");
        Assert.AreEqual(42.0, value, "Cell value did not match the double content.");
    }

    /// <summary>
    ///  <para>
    ///   Makes sure that Indexing a cell properly returns the value of the cell.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Indexer_GetCellValue_ReturnsCorrectValue()
    {
        Spreadsheet spreadsheet = new();
        spreadsheet.SetContentsOfCell("A1", "10");
        var value = spreadsheet["A1"];
        Assert.AreEqual(10.0, value, "Indexer did not return the correct cell value.");
    }

    /// <summary>
    ///  <para>
    ///   Makes sure that after saving and then loading a spreadsheet that the data is intact and the spreadsheet functions as expected.
    ///   This will use the GetCellContents and SetContentsOfCell methods to verify functionality.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Load_LoadSpreadsheetAndUseMethods_DataIntactAndFunctional()
    {
        Spreadsheet spreadsheet = new();
        string filePath = "my_spreadsheet.json";
        try
        {
            spreadsheet.SetContentsOfCell("A1", "5");
            spreadsheet.SetContentsOfCell("B1", "=A1 + 2");
            spreadsheet.SetContentsOfCell("C1", "Hello, World!");

            spreadsheet.Save(filePath);

            Spreadsheet loadedSpreadsheet = new();
            loadedSpreadsheet.Load(filePath);

            Assert.AreEqual(5.0, loadedSpreadsheet.GetCellContents("A1"), "Cell A1 did not match after loading.");
            Assert.AreEqual(new Formula("A1 + 2"), loadedSpreadsheet.GetCellContents("B1"), "Cell B1 did not match after loading.");
            Assert.AreEqual("Hello, World!", loadedSpreadsheet.GetCellContents("C1"), "Cell C1 did not match after loading.");

            loadedSpreadsheet.SetContentsOfCell("A1", "10");
            loadedSpreadsheet.SetContentsOfCell("C1", "Goodbye, World!");

            Assert.AreEqual(10.0, loadedSpreadsheet.GetCellContents("A1"), "Cell A1 did not update correctly.");
            Assert.AreEqual(new Formula("A1 + 2"), loadedSpreadsheet.GetCellContents("B1"), "Cell B1 formula should remain unchanged.");
            Assert.AreEqual("Goodbye, World!", loadedSpreadsheet.GetCellContents("C1"), "Cell C1 did not update correctly.");

            var b1Value = loadedSpreadsheet.GetCellValue("B1");
            Assert.AreEqual(12.0, b1Value, "Cell B1 did not evaluate to the correct value after A1 was updated.");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   Makes sure that the variable Changed is properly updated when setting a cell's contents.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetContentsOfCell_UpdateChanged_ChangedIsUpdated ( )
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        spreadsheet.SetContentsOfCell("A1", "5");
        Assert.IsTrue(spreadsheet.Changed, "Changed should be true after setting a cell's contents.");
    }

    /// <summary>
    ///  <para>
    ///   Tests the Constructor that loads a file automatically.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Spreadsheet_ConstructorWithFile_LoadsFileCorrectly ( )
    {
        Spreadsheet spreadsheet = new();
        string filePath = "spreadsheet4.json";
        try
        {
            spreadsheet.SetContentsOfCell("A1", "5");
            spreadsheet.SetContentsOfCell("B1", "=A1 + 2");
            spreadsheet.SetContentsOfCell("C1", "Hello, World!");
            spreadsheet.Save(filePath);
            Spreadsheet loadedSpreadsheet = new Spreadsheet(filePath);
            Assert.AreEqual(5.0, loadedSpreadsheet.GetCellContents("A1"), "Cell A1 did not match after loading.");
            Assert.AreEqual(new Formula("A1 + 2"), loadedSpreadsheet.GetCellContents("B1"), "Cell B1 did not match after loading.");
            Assert.AreEqual("Hello, World!", loadedSpreadsheet.GetCellContents("C1"), "Cell C1 did not match after loading.");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   Tests to make sure that saving an illegal file name throws an exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Save_IllegalFileName_ThrowsException ( )
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        Assert.ThrowsExactly<IOException>(() => spreadsheet.Save("illegal|name.json"), "Expected ArgumentException was not thrown for illegal file name.");
    }

    /// <summary>
    ///  <para>
    ///   Loads a nonexistent file to make sure the appropriate exception is thrown.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Load_NonexistentFile_EnterCatchBlock()
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        string fakeFile = "this_file_does_not_exist_12345.json";

        Assert.ThrowsExactly<SpreadsheetReadWriteException>( () => spreadsheet.Load(fakeFile), "Expected SpreadsheetReadWriteException for nonexistent file.");
    }

    /// <summary>
    ///  <para>
    ///   Saves a formula with an error value and makes sure it is preserved when loading.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Save_Load_FormulaWithErrorValue_PreservesErrorValue ( )
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        string filePath = "spreadsheet_with_error.json";
        try
        {
            spreadsheet.SetContentsOfCell("A1", "=5 / 0"); // This will create a FormulaError when evaluated
            spreadsheet.Save(filePath);
            Spreadsheet loadedSpreadsheet = new Spreadsheet();
            loadedSpreadsheet.Load(filePath);
            var value = loadedSpreadsheet.GetCellValue("A1");
            Assert.IsInstanceOfType(value, typeof(FormulaError), "Expected FormulaError after loading formula that causes division by zero.");
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   Saves a cell as a bad name with an = followed by invalid characters and makes sure it throws an exception when loading.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void Load_SpreadsheetWithInvalidFormula_ThrowsException ( )
    {
        Spreadsheet spreadsheet = new Spreadsheet();
        Assert.ThrowsExactly<FormulaFormatException>( () => spreadsheet.SetContentsOfCell("A1", "=Bad")); // Invalid formula
    }
}
