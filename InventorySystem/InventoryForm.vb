Public Class InventoryForm
    Private Sub InventoryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Inventory List"
        Me.BackColor = Color.White

        Dim dgv As New DataGridView()
        dgv.Dock = DockStyle.Fill
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.BackgroundColor = Color.White

        dgv.Columns.Add("Item", "Item")
        dgv.Columns.Add("Quantity", "Quantity")
        dgv.Columns.Add("Price", "Price")
        dgv.Columns.Add("TotalValue", "Total Value")

        dgv.Rows.Add("Laptop", 10, "₱45,000", "₱450,000")
        dgv.Rows.Add("Mouse", 50, "₱500", "₱25,000")
        dgv.Rows.Add("Keyboard", 30, "₱1,200", "₱36,000")
        dgv.Rows.Add("Monitor", 15, "₱8,000", "₱120,000")
        dgv.Rows.Add("Printer", 5, "₱15,000", "₱75,000")
        dgv.Rows.Add("Speaker", 20, "₱2,500", "₱50,000")
        dgv.Rows.Add("Webcam", 12, "₱1,800", "₱21,600")

        Me.Controls.Add(dgv)
    End Sub
End Class