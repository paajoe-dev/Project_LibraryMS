<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SOFTCOPY_
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        sciCbx = New ComboBox()
        matCbx = New ComboBox()
        busCbx = New ComboBox()
        lawCbx = New ComboBox()
        Label2 = New Label()
        Label3 = New Label()
        ComboBox5 = New ComboBox()
        Label4 = New Label()
        ComboBox6 = New ComboBox()
        Button1 = New Button()
        itCbx = New ComboBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Stencil", 15F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(42, 71)
        Label1.Name = "Label1"
        Label1.Size = New Size(161, 30)
        Label1.TabIndex = 0
        Label1.Text = "CATEGORIES"
        ' 
        ' sciCbx
        ' 
        sciCbx.FormattingEnabled = True
        sciCbx.Items.AddRange(New Object() {"SOLAR SYSTEMS", "EVAPORATION", "STATES OF MATTER EXPLAINED", "THE DARWIN DIARY", "ATOMICITY", "ELECTRICITY AND IT'S WONDERS"})
        sciCbx.Location = New Point(237, 71)
        sciCbx.MaxDropDownItems = 20
        sciCbx.Name = "sciCbx"
        sciCbx.Size = New Size(106, 28)
        sciCbx.TabIndex = 1
        sciCbx.Text = "SCIENCE"
        ' 
        ' matCbx
        ' 
        matCbx.FormattingEnabled = True
        matCbx.Items.AddRange(New Object() {"ALGEBRA", "CALCULUS EXPLAINED", "THE THEORY OF MATHEMATICS", "ARCHIMEDES EXPLAINS", "AKI OLA MATHEMATICS"})
        matCbx.Location = New Point(377, 71)
        matCbx.MaxDropDownItems = 20
        matCbx.Name = "matCbx"
        matCbx.Size = New Size(132, 28)
        matCbx.TabIndex = 3
        matCbx.Text = "MATHEMATICS"
        ' 
        ' busCbx
        ' 
        busCbx.FormattingEnabled = True
        busCbx.Items.AddRange(New Object() {"THEORY OF COST", "THE ECONOMIST", "DEMAND AND SUPPLY EXPLAINED", "PRICING AND ANALYSIS", "CHANNELS OF ECONOMICS"})
        busCbx.Location = New Point(527, 71)
        busCbx.Name = "busCbx"
        busCbx.Size = New Size(122, 28)
        busCbx.TabIndex = 4
        busCbx.Text = "BUSINESS"
        ' 
        ' lawCbx
        ' 
        lawCbx.FormattingEnabled = True
        lawCbx.Items.AddRange(New Object() {"MY LAWYER AND I", "THE CONSTITUITIONV OF GHANA", "GHANA RIGHTS AMENDMENTS", "WHO IS THE LAW?", "LAW , JUSTICE AND PUNISHMENTS", "THE LAW BOOK"})
        lawCbx.Location = New Point(671, 75)
        lawCbx.Name = "lawCbx"
        lawCbx.Size = New Size(122, 28)
        lawCbx.TabIndex = 5
        lawCbx.Text = "LAW "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.Location = New Point(26, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(611, 28)
        Label2.TabIndex = 6
        Label2.Text = "CLICK ON PREFERRED CATEGORY TO SEE LIST OF BOOKS AVAILIABLE"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(36, 218)
        Label3.Name = "Label3"
        Label3.Size = New Size(167, 20)
        Label3.TabIndex = 7
        Label3.Text = "MY BURROWED BOOKS"
        ' 
        ' ComboBox5
        ' 
        ComboBox5.FormattingEnabled = True
        ComboBox5.Location = New Point(237, 215)
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(260, 28)
        ComboBox5.TabIndex = 8
        ComboBox5.Text = "Click to view burrowed books"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(42, 287)
        Label4.Name = "Label4"
        Label4.Size = New Size(167, 20)
        Label4.TabIndex = 9
        Label4.Text = "VIEW SELECTED BOOKS"
        ' 
        ' ComboBox6
        ' 
        ComboBox6.FormattingEnabled = True
        ComboBox6.Location = New Point(237, 287)
        ComboBox6.Name = "ComboBox6"
        ComboBox6.Size = New Size(260, 28)
        ComboBox6.TabIndex = 10
        ComboBox6.Text = "Click to view selected books"
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Verdana", 10.2000008F)
        Button1.Location = New Point(763, 443)
        Button1.Name = "Button1"
        Button1.Size = New Size(82, 44)
        Button1.TabIndex = 11
        Button1.Text = "READ"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' itCbx
        ' 
        itCbx.FormattingEnabled = True
        itCbx.Items.AddRange(New Object() {"INTRODUCTION TO CYBERSECURITY", "PYTHON MADE SIMPLE", "C++ IN ACTION", "DATA MODELLING AND ER DIAGRAMS", "PROJECT MANAGEMENT IN IT", "INFORMATION TECHNOLOGY TERMINOLOGIES"})
        itCbx.Location = New Point(828, 75)
        itCbx.Name = "itCbx"
        itCbx.Size = New Size(106, 28)
        itCbx.TabIndex = 12
        itCbx.Text = "IT"
        ' 
        ' SOFTCOPY_
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Cyan
        ClientSize = New Size(984, 530)
        Controls.Add(itCbx)
        Controls.Add(Button1)
        Controls.Add(ComboBox6)
        Controls.Add(Label4)
        Controls.Add(ComboBox5)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(lawCbx)
        Controls.Add(busCbx)
        Controls.Add(matCbx)
        Controls.Add(sciCbx)
        Controls.Add(Label1)
        Name = "SOFTCOPY_"
        Text = "SOFTCOPY_DASHBOARD"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents sciCbx As ComboBox
    Friend WithEvents matCbx As ComboBox
    Friend WithEvents busCbx As ComboBox
    Friend WithEvents lawCbx As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBox5 As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ComboBox6 As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents itCbx As ComboBox
End Class
