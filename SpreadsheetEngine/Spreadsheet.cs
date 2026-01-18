// <copyright file="Spreadsheet.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CptS321;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Spreadsheet class.
    /// </summary>
    public class Spreadsheet
    {
        /// <summary>
        /// The array of cells in the spreadsheet.
        /// </summary>
        private Cell[,] cellArray;

        /// <summary>
        /// The number of Cells in the array.
        /// </summary>
        private int columnCount;

        /// <summary>
        /// The number of rows in the array.
        /// </summary>
        private int rowCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
        /// </summary>
        /// <param name="rows">The number of rows for the spreadsheet.</param>
        /// <param name="columns">The number of columns for the spreadsheet.</param>
        public Spreadsheet(int columns, int rows)
        {
            this.columnCount = columns; // Sets rows, columns, and their count variables based on the input values.
            this.rowCount = rows;
            this.cellArray = new Cell[rows + 1, columns + 1]; // Uses an extra row so that columns start at "1."
            for (int i = 1; i <= rows; i++)
            {
                char c = 'A';
                for (int j = 1; j <= columns; j++)
                {
                    this.cellArray[i, j] = new InstantiableCell(i, c.ToString()); // Creates the cells to be used in the array.
                    this.cellArray[i, j].PropertyChanged += this.CellNotifyPropertyChanged;
                    c++;
                }
            }
        }

        /// <summary>
        /// PropertyChangedEventHandler for when a cell's properties are changed.
        /// </summary>
        public event PropertyChangedEventHandler CellPropertyChanged = (sender, e) => { };

        /// <summary>
        /// Gets the number of rows in the spreadsheet.
        /// </summary>
        protected int RowCount
        {
            get { return this.rowCount; }
        }

        /// <summary>
        /// Gets the number of columns in the spreadsheet.
        /// </summary>
        protected int ColumnCount
        {
            get { return this.columnCount; }
        }

        /// <summary>
        /// Returns the Cell from the array with the given indices.
        /// </summary>
        /// <param name="columnIndex">The column index of the desired cell.</param>
        /// <param name="rowIndex">The row index of the desired cell.</param>
        /// <returns>The desired cell from the array.</returns>
        public Cell GetCell(string columnIndex, int rowIndex)
        {
            if ((int)(columnIndex[0] - 'A') >= this.columnCount || (int)(columnIndex[0] - 'A') < 0 || rowIndex < 1 || rowIndex > this.rowCount)
            {
                return null; // Returns null if the input column index or row index are not in the array.
            }
            else
            {
                return this.cellArray[rowIndex, ((int)(columnIndex[0] - 'A')) + 1]; // Returns the cell based on input column and row indices.
            }
        }

        /// <summary>
        /// CellNotifyPropertyChanged function.
        /// </summary>
        /// <param name="sender">Sender parameter.</param>
        /// <param name="e">The PropertyChangedEventArgs parameter.</param>
        private void CellNotifyPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!(sender as Cell).Text.StartsWith("="))
            {
                (sender as Cell).ChangeValue((sender as Cell).Text); // Changes the value to the text if the text does not start with "=".
            }
            else
            {
                bool changed = false;
                try
                {
                    string expression = (sender as Cell).Text.Substring(1);
                    string newCellValue = string.Empty;
                    ExpressionTree expressionTree = new ExpressionTree(expression);
                    List<string> variableList = expressionTree.GetVariables();
                    try
                    {
                        // Sets the ExpressionTree Dictionary values to those of the referenced cells.
                        foreach (string variable in variableList)
                        {
                            int columnIndex = (int)(variable[0] - 'A') + 1;
                            int rowIndex;
                            int.TryParse(variable.Substring(1), out rowIndex);
                            string variableValue = this.cellArray[rowIndex, columnIndex].Value;
                            if (variableValue == string.Empty)
                            {
                                throw new Exception("ERROR: Invalid Cell reference."); // Throws an exception if there is an invalid cell reference.
                            }

                            double variableValueDouble;
                            if (double.TryParse(variableValue, out variableValueDouble))
                            {
                                expressionTree.SetVariable(variable, variableValueDouble);
                            }
                            else
                            {
                                expressionTree.SetVariable(variable, 0.0);
                            }
                        }

                        if (newCellValue == string.Empty)
                        {
                            newCellValue = expressionTree.Evaluate().ToString();
                        }

                        (sender as Cell).ChangeValue(newCellValue);
                    }
                    catch (Exception exception)
                    {
                        throw exception;
                    }

                    changed = true;
                }
                catch (Exception)
                {
                    (sender as Cell).ChangeValue("ERROR: Invalid Cell reference."); // Sets the cell's value to an error message if an invalid cell was referenced.
                    changed = true;
                }

                if (changed == false)
                {
                    return;
                }
            }

            this.CellPropertyChanged?.Invoke(sender, e);
        }

        /// <summary>
        /// The concrete instance of the Cell class.
        /// </summary>
        private class InstantiableCell : Cell
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="InstantiableCell"/> class, the concrete Cell class instance.
            /// </summary>
            /// <param name="row">The row index for the Cell.</param>
            /// <param name="column">The Cell's column index.</param>
            public InstantiableCell(int row, string column) // Constructs the cell using the constructor defined in the abstract Cell class.
                : base(row, column)
            {
            }
        }
    }
}
