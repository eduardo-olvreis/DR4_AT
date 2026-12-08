namespace AgenciaTurismo.Delegates;

public static class Logs
{
    public static List<string> Memoria = new List<string>();

    public static void LogToConsole(string mensagem)
    {
        Console.WriteLine(mensagem);
    }

    public static void LogToFile(string mensagem)
    {
        File.AppendAllText("logs.txt", mensagem + Environment.NewLine);
    }

    public static void LogToMemory(string mensagem)
    {
        Memoria.Add(mensagem);
    }
}
