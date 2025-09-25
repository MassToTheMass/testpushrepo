// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

// <copyright file="DeleteMeClass1.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>
// Written by Joe Zachary for CS 3500, September 2013
// Update by Profs Kopta and de St. Germain
// - Updated return types
// - Updated documentation
namespace CS3500.Spreadsheets;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CS3500.DependencyGraph;
using CS3500.Formula;
using static System.Runtime.InteropServices.JavaScript.JSType;

/// <summary>
/// <para>
/// Thrown to indicate that a change to a cell will cause a circular dependency.
/// </para>
/// </summary>
public class CircularException : Exception
{
}

/// <summary>
/// <para>
/// Thrown to indicate that a name parameter was invalid.
/// </para>
/// </summary>
public class InvalidNameException : Exception
{
}

/// <summary>
///  <para>
///   This class is the Cell class that represents a cell in the spreadsheet.
///   It contains the data for the cell including its name and content.
///  </para>
/// </summary>
public class Cell(string name, object content)
{
    /// <summary>
    ///  <para>
    ///   Gets or sets the Name property of the cell.
    ///   string that stores the name of the cell in it's spreadsheet format ie. A1, B2, C3.
    ///  </para>
    /// </summary>
    public string Name { get; set; } = name;

    /// <summary>
    ///  <para>
    ///   Gets or sets the Content property of the cell.
    ///   string that stores the data of the cell. This can be a string, double, or Formula object.
    ///  </para>
    /// </summary>
    public object Content { get; set; } = content;
}

/// <summary>
/// <para>
/// A Spreadsheet object represents the state of a simple spreadsheet. A
/// spreadsheet object consists of a (theoretically) infinite number of named cells
/// that contain "data" (see below).
/// </para>
/// <para>
/// Cell Names Definition: A valid cell name is defined as:
/// </para>
/// <list type="number">
/// <item> starts with one or more characters</item>
/// <item> completes with one or more numbers (0-9)</item>
/// </list>
/// <para>
/// Examples: "A0", "A1", "A01", "ABC123".
/// </para>
/// <para>
/// Capitalization: Cell names are case insensitive so "a1" and "A1" are the same.To the "outside world"
/// capital letters should be shown. (i.e., User types in "=a1", the spreadsheet would show "=A1".
/// </para>
/// <para>
/// Cells: A spreadsheet must be able to return the content of any request cell. (This
/// means that a spreadsheet represents an infinite number of "implied" cells.) Cells should thus have
/// a name, a contents (and eventually a value). The distinction between content and value is important.
/// </para>
/// <para>
/// By analogy, the contents of a cell in Excel is what is displayed on the editing line when the cell is selected.
/// The value is what is shown in the spreadsheet grid.
/// </para>
/// <para>
/// Cell Contents: The contents of a cell can be one of:
/// </para>
/// <list type="number">
/// <item> A string </item>
/// <item> A double </item>
/// <item> A Formula object</item>
/// </list>
/// <para>
/// Empty Cells: A cell that has not been assigned a value is considered an Empty cell and should contain
/// the empty string. For a new spreadsheet, every cell is empty. Hint: because there are an infinite
/// number of cells, the "empty" string is IMPLIED, not stored.
/// </para>
/// <para>
/// Cell Value: The value of a cell can be one of (1) a string, (2) a double, or (3) a FormulaError.
/// For this assignment, the value of a cell is not computed/stored/etc.
/// </para>
/// <para>
/// Circular Dependencies: Spreadsheets are never allowed to contain a combination of Formulas that
/// establish a circular dependency. A circular dependency exists when a cell depends on itself.
/// For example, suppose that A1 contains B1*2, B1 contains C1*2, and C1 contains A1*2.
/// A1 depends on B1, which depends on C1, which depends on A1. If the user attempts to create a circular
/// dependency, the contents of the spreadsheet remain unchanged (i.e., stay the same as before the action).
/// </para>
/// </summary>
public class Spreadsheet
{
    /// <summary>
    ///  <para>
    ///   This is the dictionary that contains all of the cells in the spreadsheet. It maps their name to the cell object.
    ///  </para>
    /// </summary>
    private readonly Dictionary<string, Cell> cells = new ();

    /// <summary>
    ///  This is the regex that checks if a cell name is valid.
    /// </summary>
    private readonly Regex validNameRegex = new (@"^[a-zA-Z]+[0-9]+$");

    /// <summary>
    ///  <para>
    ///   This is the graph that contains all of the dependencies between the cells in the spreadsheet.
    ///  </para>
    /// </summary>
    private readonly DependencyGraph dependencies = new ();

    /// <summary>
    /// Provides a copy of the names of all of the cells in the spreadsheet
    /// that contain information (i.e., not empty cells).
    /// </summary>
    /// <returns>
    /// A set of the names of all the non-empty cells in the spreadsheet.
    /// </returns>
    public ISet<string> GetNamesOfAllNonemptyCells()
    {
        ICollection<string> nonEmptyCells = cells.Keys;
        return new HashSet<string>(nonEmptyCells);
    }

    /// <summary>
    /// Returns the contents (as opposed to the value) of the named cell.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    /// Thrown if the name is invalid.
    /// </exception>
    ///
    /// <param name="name">The name of the spreadsheet cell to query. </param>
    /// <returns>
    /// The contents as either a string, a double, or a Formula.
    /// See the class header summary.
    /// </returns>
    public object GetCellContents(string name)
    {
        if (!IsValidName(name))
        {
            throw new InvalidNameException();
        }
        else if (!cells.ContainsKey(name.ToUpper()))
        {
            return string.Empty;
        }
        else
        {
            return cells[name.ToUpper()].Content;
        }
    }

    /// <summary>
    /// Set the contents of the named cell to the given number.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    /// If the name is invalid, throw an InvalidNameException.
    /// </exception>
    ///
    /// <param name="name"> The name of the cell. </param>
    /// <param name="number"> The new content of the cell. </param>
    /// <returns>
    /// <para>
    /// This method returns an ordered list consisting of the passed in name
    /// followed by the names of all other cells whose value depends, directly
    /// or indirectly, on the named cell.
    /// </para>
    /// <para>
    /// The order must correspond to a valid dependency ordering for recomputing
    /// all of the cells, i.e., if you re-evaluate each cell in the order of the list,
    /// the overall spreadsheet will be correctly updated.
    /// </para>
    /// <para>
    /// For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    /// list [A1, B1, C1] is returned, i.e., A1 was changed, so then A1 must be
    /// evaluated, followed by B1 re-evaluated, followed by C1 re-evaluated.
    /// </para>
    /// </returns>
    public IList<string> SetCellContents(string name, double number)
    {
        if (!IsValidName(name))
        {
            throw new InvalidNameException();
        }
        else
        {
            cells[name.ToUpper()] = new Cell(name.ToUpper(), number);
            dependencies.ReplaceDependees(name.ToUpper(), new HashSet<string>());
        }

        return GetCellsToRecalculate(name.ToUpper()).ToList();
    }

    /// <summary>
    /// The contents of the named cell becomes the given text.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    /// If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="text"> The new content of the cell. </param>
    /// <returns>
    /// The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    public IList<string> SetCellContents(string name, string text)
    {
        if (!IsValidName(name))
        {
            throw new InvalidNameException();
        }
        else if (text == string.Empty)
        {
            cells.Remove(name.ToUpper());
        }
        else
        {
            cells[name.ToUpper()] = new Cell(name.ToUpper(), text);
            dependencies.ReplaceDependees(name.ToUpper(), new HashSet<string>());
        }

        return GetCellsToRecalculate(name.ToUpper()).ToList();
    }

    /// <summary>
    /// Set the contents of the named cell to the given formula.
    /// </summary>
    /// <exception cref="InvalidNameException">
    /// If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    /// <para>
    /// If changing the contents of the named cell to be the formula would
    /// cause a circular dependency, throw a CircularException.
    /// </para>
    /// <para>
    /// No change is made to the spreadsheet.
    /// </para>
    /// </exception>
    /// <param name="name"> The name of the cell. </param>
    /// <param name="formula"> The new content of the cell. </param>
    /// <returns>
    /// The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    public IList<string> SetCellContents(string name, Formula formula)
    {
        string cellName = name.ToUpper();
        if (!IsValidName(name))
        {
            throw new InvalidNameException();
        }
        else
        {
            object oldContent = string.Empty;
            if (cells.ContainsKey(cellName))
            {
                oldContent = cells[cellName].Content;
            }

            HashSet<string> oldDependees = dependencies.GetDependees(cellName).ToHashSet();

            try
            {
                cells[name.ToUpper()] = new Cell(cellName, formula);
                dependencies.ReplaceDependees(cellName, formula.GetVariables());
                return GetCellsToRecalculate(cellName).ToList();
            }
            catch (CircularException)
            {
                if (oldContent.Equals(string.Empty)) // if the old cell is empty wer remove it from the dictionary
                {
                    cells.Remove(cellName);
                }
                else // if the cell was not empty we restore its old content
                {
                    cells[cellName] = new Cell(cellName, oldContent);
                    dependencies.ReplaceDependees(cellName, oldDependees);
                }

                throw;
            }
        }
    }

    /// <summary>
    ///  <para>
    ///   This function checks if the name is a valid cell name and returns true if it is and false if it is not.
    ///  </para>
    /// </summary>
    private bool IsValidName(string name)
    {
        return validNameRegex.IsMatch(name);
    }

    /// <summary>
    /// Returns an enumeration, without duplicates, of the names of all cells whose
    /// values depend directly on the value of the named cell.
    /// </summary>
    /// <param name="name"> This <b>MUST</b> be a valid name. </param>
    /// <returns>
    /// <para>
    /// Returns an enumeration, without duplicates, of the names of all cells
    /// that contain formulas containing name.
    /// </para>
    /// <para>For example, suppose that: </para>
    /// <list type="bullet">
    /// <item>A1 contains 3</item>
    /// <item>B1 contains the formula A1 * A1</item>
    /// <item>C1 contains the formula B1 + A1</item>
    /// <item>D1 contains the formula B1 - C1</item>
    /// </list>
    /// <para> The direct dependents of A1 are B1 and C1. </para>
    /// </returns>
    private IEnumerable<string> GetDirectDependents(string name)
    {
        return dependencies.GetDependents(name.ToUpper());
    }

    /// <summary>
    /// <para>
    /// This method is implemented for you, but makes use of your GetDirectDependents.
    /// </para>
    /// <para>
    /// Returns an enumeration of the names of all cells whose values must
    /// be recalculated, assuming that the contents of the cell referred
    /// to by name has changed. The cell names are enumerated in an order
    /// in which the calculations should be done.
    /// </para>
    /// <exception cref="CircularException">
    /// If the cell referred to by name is involved in a circular dependency,
    /// throws a CircularException.
    /// </exception>
    /// <para>
    /// For example, suppose that:
    /// </para>
    /// <list type="number">
    /// <item>
    /// A1 contains 5
    /// </item>
    /// <item>
    /// B1 contains the formula A1 + 2.
    /// </item>
    /// <item>
    /// C1 contains the formula A1 + B1.
    /// </item>
    /// <item>
    /// D1 contains the formula A1 * 7.
    /// </item>
    /// <item>
    /// E1 contains 15
    /// </item>
    /// </list>
    /// <para>
    /// If A1 has changed, then A1, B1, C1, and D1 must be recalculated,
    /// and they must be recalculated in an order which has A1 first, and B1 before C1
    /// (there are multiple such valid orders).
    /// The method will produce one of those enumerations.
    /// </para>
    /// <para>
    /// PLEASE NOTE THAT THIS METHOD DEPENDS ON THE METHOD GetDirectDependents.
    /// IT WON'T WORK UNTIL GetDirectDependents IS IMPLEMENTED CORRECTLY.
    /// </para>
    /// </summary>
    /// <param name="name"> The name of the cell. Requires that name be a valid cell name.</ param >
    /// <returns>
    /// Returns an enumeration of the names of all cells whose values must
    /// be recalculated.
    /// </returns>
    private IEnumerable<string> GetCellsToRecalculate(string name)
    {
        LinkedList<string> changed = new ();
        HashSet<string> visited = [];
        Visit(name, name, visited, changed);
        return changed;
    }

    /// <summary>
    ///  <para>
    ///   This method is a helper method for GetCellsToRecalculate that uses a recursive search method to find all of the cells that need to be recalculated.
    ///   It also keeps track of nodes that have already been visited to avoid infinite loops.
    ///   If we reach the beginning ever then we know there is a circular dependecy and we throw a CircularException.
    ///  </para>
    /// </summary>
    private void Visit(string start, string name, ISet<string> visited, LinkedList<string> changed)
    {
        visited.Add(name); // stores cells that have already been visited that way we can check them later
        foreach (string dependent in GetDirectDependents(name)) // iterate through every dependent of the current cell
        {
            if (dependent.Equals(start)) // if the cells dependent is the one we started with we have a circular dependency
            {
                throw new CircularException();
            }
            else if (!visited.Contains(dependent)) // if we have not visited this cell yet we visit it
            {
                Visit(start, dependent, visited, changed);
            }
        }

        changed.AddFirst(name); // add the cell to the list of changed cells
    }
}
