// <copyright file="Form1.cs" company="Sebastian Smith-11623369">
// Copyright (c) { companyName }. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SpreadsheetEngine;

namespace Spreadsheet_Sebastian_Smith
{
    /// <summary>
    /// Form1 WinForm class.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Spreadsheet corresponding to the displayed spreadsheet.
        /// </summary>
        private Spreadsheet displaySpreadsheet;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            this.InitializeComponent();
            this.dataGridView.Columns.Clear(); // Establishes the DataGridView with 50 rows and 26 columns.
            this.dataGridView.Rows.Clear();
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            for (char c = 'A'; c <= 'Z'; c++)
            {
                this.dataGridView.Columns.Add(c.ToString(), c.ToString());
            }

            for (int i = 1; i <= 50; i++)
            {
                this.dataGridView.Rows.Add();
                this.dataGridView.Rows[i - 1].HeaderCell.Value = i.ToString();
            }

            this.displaySpreadsheet = new Spreadsheet(26, 50); // Creates the corresponding Spreadsheet to the DataGridView.
            this.displaySpreadsheet.CellPropertyChanged += this.UpdateDataGridViewCell; // Subscribes to the spreadsheet's CellPropertyChanged event.
            this.dataGridView.CellBeginEdit += this.DataGridView_CellBeginEdit;
            this.dataGridView.CellEndEdit += this.DataGridView_CellEndEdit;
        }

        /// <summary>
        /// dataGridView CellBeginEdit function.
        /// </summary>
        /// <param name="sender">Sender object.</param>
        /// <param name="e">DataGridViewCellCancelEventArgs parameter.</param>
        private void DataGridView_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            char getCellColumnIndex = 'A';
            getCellColumnIndex += (char)e.ColumnIndex;
            Cell changedCell = this.displaySpreadsheet.GetCell(getCellColumnIndex.ToString(), e.RowIndex + 1);
            this.dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = changedCell.Text;
        }

        /// <summary>
        /// dataGridView CellEndEdit function.
        /// </summary>
        /// <param name="sender">Sender object.</param>
        /// <param name="e">DataGridViewCellEventArgs parameter.</param>
        private void DataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            char getCellColumnIndex = 'A';
            getCellColumnIndex += (char)e.ColumnIndex;
            Cell changedCell = this.displaySpreadsheet.GetCell(getCellColumnIndex.ToString(), e.RowIndex + 1);
            if (this.dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null)
            {
                changedCell.Text = string.Empty;
            }
            else
            {
                changedCell.Text = this.dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                this.dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = changedCell.Value;
            }
        }

        /// <summary>
        /// Changes the dataGridView cell based on changes to the corresponding spreadsheet cell.
        /// </summary>
        /// <param name="sender">The sender object.</param>
        /// <param name="e">The PropertyChangedEventArgs of the call.</param>
        private void UpdateDataGridViewCell(object sender, PropertyChangedEventArgs e)
        {
            int columnIndexInt = (int)((sender as Cell).ColumnIndex[0] - 'A');
            int rowIndexInt = (sender as Cell).RowIndex - 1;
            this.dataGridView.Rows[rowIndexInt].Cells[columnIndexInt].Value = (sender as Cell).Value;
        }

        /// <summary>
        /// Cell content click method for the data grid view.
        /// </summary>
        /// <param name="sender">Sender parameter.</param>
        /// <param name="e">DataGridViewCellEventArgs parameter.</param>
        private void DataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        /// <summary>
        /// Cell value-changing demo function.
        /// </summary>
        /// <param name="sender">The sender object (will be the changed Cell.)</param>
        /// <param name="e">The EventArgs variable.</param>
        private void DemoButton_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            for (int changeCount = 0; changeCount < 50; changeCount++)
            {
                int rowIndex = rnd.Next(1, 51); // Sets the text of about 50 random cells to "Hello World!".
                int columnIndex = rnd.Next(1, 27);
                char getCellColumnIndex = 'A';
                getCellColumnIndex += (char)(columnIndex - 1);
                Cell changedTextCell = this.displaySpreadsheet.GetCell(getCellColumnIndex.ToString(), rowIndex);
                changedTextCell.Text = "Hello World!";
            }

            for (int changeCount = 1; changeCount <= 50; changeCount++)
            {
                int rowIndex = changeCount; // Sets the text of column B cells to "This is cell B#" where # is the cell's row number.
                int columnIndex = 2;
                char getCellColumnIndex = 'A';
                getCellColumnIndex += (char)(columnIndex - 1);
                Cell changedTextCell = this.displaySpreadsheet.GetCell(getCellColumnIndex.ToString(), rowIndex);
                changedTextCell.Text = "This is cell B" + changedTextCell.RowIndex;
            }

            for (int changeCount = 1; changeCount <= 50; changeCount++)
            {
                int rowIndex = changeCount; // Sets the values of all column A cells to those of their column B counterparts.
                int columnIndex = 1;
                char getCellColumnIndex = 'A';
                getCellColumnIndex += (char)(columnIndex - 1);
                Cell changedTextCell = this.displaySpreadsheet.GetCell(getCellColumnIndex.ToString(), rowIndex);
                changedTextCell.Text = "=B" + changedTextCell.RowIndex;
            }
        }
    }
}
