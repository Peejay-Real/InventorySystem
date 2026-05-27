Imports Microsoft.Reporting.WinForms
Imports System.Data

Public Class ReceiptForm
    Private Sub ReceiptForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Receipt Report"
        ReportViewer1.Dock = DockStyle.Fill
        LoadReceipt()
    End Sub

    Private Sub LoadReceipt()
        Dim dt As New DataTable()
        dt.Columns.Add("Item", GetType(String))
        dt.Columns.Add("Qty", GetType(Integer))
        dt.Columns.Add("Price", GetType(Decimal))
        dt.Columns.Add("Total", GetType(Decimal))

        dt.Rows.Add("Laptop", 2, 45000, 90000)
        dt.Rows.Add("Mouse", 5, 500, 2500)
        dt.Rows.Add("Keyboard", 3, 1200, 3600)

        Dim reportDataSource As New ReportDataSource()
        reportDataSource.Name = "ReceiptDataSet"
        reportDataSource.Value = dt

        ReportViewer1.LocalReport.DataSources.Clear()
        ReportViewer1.LocalReport.DataSources.Add(reportDataSource)
        ReportViewer1.LocalReport.ReportEmbeddedResource = "InventorySystem.ReceiptReport.rdlc"
        ReportViewer1.RefreshReport()
    End Sub
End Class