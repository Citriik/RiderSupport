Imports System.Collections.Generic
Imports System.Linq

Public Class TestService
    Implements ITestService

    Public Function TestFunction() As Integer Implements ITestService.TestFunction
        Dim list1 = New List(Of Integer) From {0, 1, 2, 3, 4, 5, 6, 7, 8 ,9, 10}
        Dim list2 = New List(Of Integer) From {0, 1, 2, 3, 4, 5, 6, 7, 8 ,9, 10}

        While list2.Count > 0
            Dim test = list1.Where(Function(x) list2.Any(Function(y) x > y)).ToList()

            list2.RemoveAt(0)
        End While

        Return 8
    End Function
End Class
