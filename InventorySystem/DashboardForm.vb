Public Class DashboardForm
    Private Sub DashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.IsMdiContainer = True
        Me.Text = "Inventory Dashboard"
        Me.WindowState = FormWindowState.Maximized
        Me.BackColor = Color.FromArgb(240, 242, 245)

        CreateNavigationPanel()
        CreateKPICards()
    End Sub

    Private Sub CreateNavigationPanel()
        Dim pnlNav As New Panel()
        pnlNav.Dock = DockStyle.Left
        pnlNav.Width = 200
        pnlNav.BackColor = Color.FromArgb(52, 73, 94)

        Dim lblTitle As New Label()
        lblTitle.Text = "MENU"
        lblTitle.ForeColor = Color.White
        lblTitle.Font = New Font("Arial", 14, FontStyle.Bold)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Dock = DockStyle.Top
        lblTitle.Height = 50
        pnlNav.Controls.Add(lblTitle)

        Dim btnInventory As New Button()
        btnInventory.Text = "Inventory"
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.ForeColor = Color.White
        btnInventory.BackColor = Color.FromArgb(52, 73, 94)
        btnInventory.Size = New Size(180, 40)
        btnInventory.Location = New Point(10, 70)
        AddHandler btnInventory.Click, AddressOf btnInventory_Click
        pnlNav.Controls.Add(btnInventory)

        Dim btnReceipt As New Button()
        btnReceipt.Text = "Receipt Report"
        btnReceipt.FlatStyle = FlatStyle.Flat
        btnReceipt.ForeColor = Color.White
        btnReceipt.BackColor = Color.FromArgb(52, 73, 94)
        btnReceipt.Size = New Size(180, 40)
        btnReceipt.Location = New Point(10, 120)
        AddHandler btnReceipt.Click, AddressOf btnReceipt_Click
        pnlNav.Controls.Add(btnReceipt)

        Me.Controls.Add(pnlNav)
    End Sub

    Private Sub CreateKPICards()
        Dim card1 As New Panel()
        card1.BackColor = Color.White
        card1.Size = New Size(200, 100)
        card1.Location = New Point(230, 50)
        card1.BorderStyle = BorderStyle.FixedSingle

        Dim lbl1 As New Label()
        lbl1.Text = "Total Products"
        lbl1.Font = New Font("Arial", 10, FontStyle.Bold)
        lbl1.Location = New Point(10, 20)
        lbl1.AutoSize = True
        card1.Controls.Add(lbl1)

        Dim val1 As New Label()
        val1.Text = "24"
        val1.Font = New Font("Arial", 24, FontStyle.Bold)
        val1.ForeColor = Color.FromArgb(52, 73, 94)
        val1.Location = New Point(10, 50)
        val1.AutoSize = True
        card1.Controls.Add(val1)

        Dim card2 As New Panel()
        card2.BackColor = Color.White
        card2.Size = New Size(200, 100)
        card2.Location = New Point(460, 50)
        card2.BorderStyle = BorderStyle.FixedSingle

        Dim lbl2 As New Label()
        lbl2.Text = "Total Value"
        lbl2.Font = New Font("Arial", 10, FontStyle.Bold)
        lbl2.Location = New Point(10, 20)
        lbl2.AutoSize = True
        card2.Controls.Add(lbl2)

        Dim val2 As New Label()
        val2.Text = "₱156,750"
        val2.Font = New Font("Arial", 18, FontStyle.Bold)
        val2.ForeColor = Color.FromArgb(52, 73, 94)
        val2.Location = New Point(10, 50)
        val2.AutoSize = True
        card2.Controls.Add(val2)

        Dim card3 As New Panel()
        card3.BackColor = Color.White
        card3.Size = New Size(200, 100)
        card3.Location = New Point(690, 50)
        card3.BorderStyle = BorderStyle.FixedSingle

        Dim lbl3 As New Label()
        lbl3.Text = "Low Stock"
        lbl3.Font = New Font("Arial", 10, FontStyle.Bold)
        lbl3.Location = New Point(10, 20)
        lbl3.AutoSize = True
        card3.Controls.Add(lbl3)

        Dim val3 As New Label()
        val3.Text = "3"
        val3.Font = New Font("Arial", 24, FontStyle.Bold)
        val3.ForeColor = Color.FromArgb(231, 76, 60)
        val3.Location = New Point(10, 50)
        val3.AutoSize = True
        card3.Controls.Add(val3)

        Me.Controls.Add(card1)
        Me.Controls.Add(card2)
        Me.Controls.Add(card3)
    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs)
        Dim inventoryForm As New InventoryForm()
        inventoryForm.MdiParent = Me
        inventoryForm.Show()
    End Sub

    Private Sub btnReceipt_Click(sender As Object, e As EventArgs)
        Dim receiptForm As New ReceiptForm()
        receiptForm.MdiParent = Me
        receiptForm.Show()
    End Sub
End Class