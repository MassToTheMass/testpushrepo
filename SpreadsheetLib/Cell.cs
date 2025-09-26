// <copyright file="Cell.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS3500.Spreadsheets;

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
