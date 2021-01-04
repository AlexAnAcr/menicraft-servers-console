Module Module1
    Dim text_con As String
    Sub Main()
        Console.Title = "Minecraft Server's Console"
start:
        Console.WriteLine("Enter command console to server:")
        Console.Write(">")
        text_con = Console.ReadLine()
        Console.WriteLine("Execution...")
        text_con = My.Computer.Network.IsAvailable
        Console.WriteLine("Using the change terminated success!")
        Console.WriteLine("")
        GoTo start
    End Sub
End Module
