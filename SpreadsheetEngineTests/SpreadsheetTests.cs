// <copyright file="SpreadsheetTests.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using NUnit.Framework;
using SpreadsheetEngine;

namespace SpreadsheetEngineTests
{
    /// <summary>
    /// Spreadsheet class tests.
    /// </summary>
    public class SpreadsheetTests
    {
        /// <summary>
        /// Tests GetCell for out of bounds indices.
        /// </summary>
        [Test]
        public void GetCellOutOfBounds()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(1, 1);
            Assert.IsNull(exampleSpreadsheet.GetCell('B'.ToString(), 1));
        }

        /// <summary>
        /// Tests GetCell for edge cases.
        /// </summary>
        [Test]
        public void GetCellNormal()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(1, 1);
            Assert.AreEqual(exampleSpreadsheet.GetCell('A'.ToString(), 1).ColumnIndex, "A");
        }

        /// <summary>
        /// Tests ChangeValue for normal input.
        /// </summary>
        [Test]
        public void ChangeValueNormal()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('C'.ToString(), 2);
            changeCell.Text = "Sample Text.";
            changeCell = exampleSpreadsheet.GetCell('C'.ToString(), 2);
            Assert.AreEqual(changeCell.Value, "Sample Text.");
        }

        /// <summary>
        /// Tests ChangeValue for normal reference equation.
        /// </summary>
        [Test]
        public void ChangeValueNormalReferenceEquation()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            changeCell.Text = "2";
            changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            Assert.AreEqual(changeCell.Value, "2");
        }

        /// <summary>
        /// Tests ChangeValue for cell that is not in the array referred to in Text.
        /// </summary>
        [Test]
        public void ChangeValueGetValueOutOfBounds()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('B'.ToString(), 3);
            changeCell.Text = "=F3";
            changeCell = exampleSpreadsheet.GetCell('B'.ToString(), 3);
            Assert.AreEqual(changeCell.Value, "ERROR: Invalid Cell reference.");
        }

        /// <summary>
        /// Tests formula cell values for operations involving multiple cells' values.
        /// </summary>
        [Test]
        public void FormulaValueNormalUnchangedValues()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('B'.ToString(), 1);
            changeCell.Text = "2";
            changeCell = exampleSpreadsheet.GetCell('C'.ToString(), 2);
            changeCell.Text = "3";
            changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 3);
            changeCell.Text = "4";
            changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            changeCell.Text = "=(B1+C2)*A3";
            Assert.AreEqual(changeCell.Value, "20");
        }

        /// <summary>
        /// Tests formula cell values for operations involving multiple cells' values and changed cell values.
        /// </summary>
        [Test]
        public void FormulaValueNormalChangedValues()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('B'.ToString(), 1);
            changeCell.Text = "1";
            changeCell = exampleSpreadsheet.GetCell('C'.ToString(), 2);
            changeCell.Text = "=B1";
            changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 3);
            changeCell.Text = "=B1+C2";
            changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            changeCell.Text = "=B1+C2*A3";
            changeCell = exampleSpreadsheet.GetCell('B'.ToString(), 1);
            changeCell.Text = "2";
            changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            Assert.AreEqual(changeCell.Value, "10");
        }

        /// <summary>
        /// Tests formula cell values for operations involving referenced cells with no values.
        /// </summary>
        [Test]
        public void FormulaValueNoValueReferencedCells()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            changeCell.Text = "3";
            changeCell = exampleSpreadsheet.GetCell('C'.ToString(), 2);
            changeCell.Text = "=A1+C3-B2";
            Assert.AreEqual("ERROR: Invalid Cell reference.", changeCell.Value);
        }

        /// <summary>
        /// Tests formula cell values for operations involving non-existent referenced cells.
        /// </summary>
        [Test]
        public void FormulaValueNonExistentReferencedCells()
        {
            Spreadsheet exampleSpreadsheet = new Spreadsheet(5, 5);
            Cell changeCell = exampleSpreadsheet.GetCell('A'.ToString(), 1);
            changeCell.Text = "3";
            changeCell = exampleSpreadsheet.GetCell('C'.ToString(), 2);
            changeCell.Text = "=A1+Z2";
            Assert.AreEqual("ERROR: Invalid Cell reference.", changeCell.Value);
        }
    }
}