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
        // Arrange
        Spreadsheet spreadsheet = new ();
        spreadsheet.SetCellContents("A1", "5");
        spreadsheet.SetCellContents("B1", "8");
        Assert.AreEqual(new HashSet<string> { "A1", "B1" }, spreadsheet.GetNamesOfAllNonemptyCells());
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
        Spreadsheet spreadsheet = new();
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
        Spreadsheet spreadsheet = new();
        spreadsheet.SetCellContents("A1", new Formula("3+A1"));
        Assert.AreEqual(new Formula("3+A1"), spreadsheet.GetCellContents("A1"));
    }
}
