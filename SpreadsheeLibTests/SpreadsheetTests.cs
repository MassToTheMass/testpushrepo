// <copyright file="SpreadsheetTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// <authors> Mason Christopherson </authors>
// <date> 9/24/2025 </date>

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

/// <summary>
///  <para>
///   This file contains the tests that test the functionality of the Spreadsheet class.
///  </para>
/// </summary>
namespace SpreadsheetLibTests;

using CS3500.Spreadsheets;
using CS3500.Formula;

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

        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", "5");
        spreadsheet.SetCellContents("B1", "8");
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
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", 5.0);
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
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", "Four");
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
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", new Formula("3+A2"));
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
        Spreadsheet spreadsheet = new ();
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
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", string.Empty);
        Assert.IsFalse(spreadsheet.GetNamesOfAllNonemptyCells().Contains("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Overwriting clears content from a cell
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetNamesOfAllNonemptyCells_CellOverwrittenWithEmpty_RemovedFromSet()
    {
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", "5");
        spreadsheet.SetCellContents("A1", string.Empty);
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
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("a1", "5");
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
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", new Formula("B1+5"));
        Assert.IsTrue(spreadsheet.GetNamesOfAllNonemptyCells().Contains("A1"));
        Assert.AreEqual(new Formula("B1+5"), spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   Create spreadsheet with circular dependency should throw circular exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetCellContents_CellDependesOnItself_CircularException()
    {
        Spreadsheet spreadsheet = new ();
        Assert.ThrowsExactly<CircularException>( () => spreadsheet.SetCellContents("AB23", new Formula("4 / 3 + AB23")));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that retrieveing information from an invalid cell throws an exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void GetCellContents_RetrieveFromInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new ();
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
        Spreadsheet spreadsheet = new ();
        Assert.AreEqual(string.Empty, spreadsheet.GetCellContents("A1"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that setting a cell to a double with an invalid name throws name exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetCellContents_SetDoubleInInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new ();
        Assert.ThrowsExactly<InvalidNameException>( () => spreadsheet.SetCellContents("1A", 5.0));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that setting a cell to a string with an invalid name throws name exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetCellContents_SetStringInInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new ();
        Assert.ThrowsExactly<InvalidNameException>(() => spreadsheet.SetCellContents("1A", "I like cells"));
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that setting a cell to a formula with an invalid name throws name exception.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetCellContents_SetFormulaInInvalidCell_ThrowsException()
    {
        Spreadsheet spreadsheet = new ();
        Assert.ThrowsExactly<InvalidNameException>(() => spreadsheet.SetCellContents("23", new Formula("5+3+z1")));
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
    public void SetCellContents_LargeDependencyGraph_RecalculatesCorrectly()
    {
        Spreadsheet spreadsheet = new ();

        // creates cells A1 through A20 where each cell depends on the previous one
        spreadsheet.SetCellContents("A1", 1.0);
        for (int i = 2; i <= 20; i++)
        {
            spreadsheet.SetCellContents($"A{i}", new Formula($"A{i - 1} + 1"));
        }

        // Add some more dependencies that are dependent on some of the original 20
        spreadsheet.SetCellContents("B1", new Formula("A10 * 2"));
        spreadsheet.SetCellContents("B2", new Formula("A15 + B1"));
        spreadsheet.SetCellContents("C1", new Formula("B2 - A5"));

        // change A1 to force recalculation of everything downstream
        var changed = spreadsheet.SetCellContents("A1", 100.0);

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
        changed = spreadsheet.SetCellContents("B1", 999.0);

        // now the only things that depend on B1 are B2 and C1 so the change graph should be smaller
        expected = new HashSet<string> { "B1", "B2", "C1" };

        CollectionAssert.AreEquivalent(expected.ToList(), changed.ToList());

        // Add some more dependencies
        spreadsheet.SetCellContents("D1", new Formula("C1 + A20"));
        spreadsheet.SetCellContents("E1", new Formula("D1 + B2"));

        changed = spreadsheet.SetCellContents("A20", 777.0);

        expected = new HashSet<string> { "A20", "D1", "E1" };

        CollectionAssert.AreEquivalent(expected.ToList(), changed.ToList());
    }

    /// <summary>
    ///  <para>
    ///   This test makes sure that if circular exception is reached that the data remain unmodified.
    ///  </para>
    /// </summary>
    [TestMethod]
    public void SetCellContents_CircularDependency_DoesNotCorruptState()
    {
        Spreadsheet spreadsheet = new ();

        // start the spreadsheet with valid data
        spreadsheet.SetCellContents("A1", "5");
        spreadsheet.SetCellContents("B1", new Formula("A1 + 2"));

        // create a circular dependency
        try
        {
            spreadsheet.SetCellContents("A1", new Formula("B1 + 3"));
            Assert.Fail("Expected CircularException was not thrown.");
        }
        catch (CircularException)
        {
            // cartch the circular exception so that we can check if the spreadsheet kept the old data rather than modifying it
        }

        // verify the old data is the same
        var contents = spreadsheet.GetCellContents("A1");
        Assert.AreEqual("5", contents, "Spreadsheet did not roll back after CircularException.");
    }

}
