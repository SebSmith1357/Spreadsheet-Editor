// <copyright file="Cell.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Abstract cell class.
    /// </summary>
    public abstract class Cell : INotifyPropertyChanged
    {
        /// <summary>
        /// Text property of the cell.
        /// </summary>
        private string text;

        /// <summary>
        /// Row index of the cell.
        /// </summary>
        private int rowIndex;

        /// <summary>
        /// Column index of the cell.
        /// </summary>
        private string columnIndex;

        /// <summary>
        /// Value property of the cell.
        /// </summary>
        private string value;

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class.
        /// </summary>
        /// <param name="rowIndex">Cell's row index.</param>
        /// <param name="columnIndex">Cell's column index.</param>
        public Cell(int rowIndex, string columnIndex)
        {
            this.rowIndex = rowIndex; // Constructs the cell based on the input row index and column index.
            this.columnIndex = columnIndex;
            this.value = string.Empty;
            this.text = string.Empty;
        }

        /// <summary>
        /// PropertyChangedEventHandler for when the cell's properties are changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };

        /// <summary>
        /// Gets the cell's row index property.
        /// </summary>
        public int RowIndex
        {
            get { return this.rowIndex; } // Returns the cell's row index.
        }

        /// <summary>
        /// Gets the cell's column index property.
        /// </summary>
        public string ColumnIndex
        {
            get { return this.columnIndex; } // Returns the cell's column index.
        }

        /// <summary>
        /// Gets the cell's value.
        /// </summary>
        public string Value
        {
            get
            {
                return this.value; // Returns the cell's value.
            }
        }

        /// <summary>
        /// Gets or sets the cell's text property.
        /// </summary>
        public string Text
        {
            get
            {
                return this.text; // Returns the cell's text value.
            }

            set
            {
                if (this.text == value)
                {
                    return; // Returns if the text is not changed.
                }

                this.text = value;
                this.NotifyPropertyChanged(); // Changes the text and calls PropertyChanged.
            }
        }

        /// <summary>
        /// Function for changing the value of the cell.
        /// </summary>
        /// <param name="newValue">The new value for the cell.</param>
        internal void ChangeValue(string newValue)
        {
            this.value = newValue; // Changes the cell's value.
        }

        /// <summary>
        /// The cell's NotifyPropertyChanged function.
        /// </summary>
        /// <param name="propertyName">Name of the property that changed.</param>
        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
