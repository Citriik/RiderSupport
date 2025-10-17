Imports System.ServiceModel
Imports System.ServiceModel.Web

<ServiceContract()>
Public Interface ITestService

    <OperationContract()>
    <WebInvoke(UriTemplate:="Test", Method:="GET", BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function TestFunction() As Integer

End Interface
