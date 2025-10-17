Imports System.Collections.Generic
Imports System.Diagnostics

Public Class TestClass
    Shared Sub TestFunction(param1 As String, param2 As List(Of String))
        Dim copy As New List(Of String)(param2)
        
        Dim index = 0
        While copy.Count > index
            Debug.WriteLine(copy(index))
            index += 1
        End While
        
        Dim toto = param1
    End Sub
End Class