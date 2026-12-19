
using System.Net.Sockets;

const int DefaultPort = 5555;

int port = DefaultPort;

if (args.Length > 0 &&
    (!int.TryParse(args[0], out port) || port < 1 || port > 65535))
{
    Console.WriteLine("Укажите корректный порт от 1 до 65535.");
    return;
}

Console.Write("Адрес сервера (Enter = localhost): ");

string host = Console.ReadLine() is { Length: > 0 } h
    ? h
    : "localhost";

using var client = new TcpClient();

try
{
    await client.ConnectAsync(host, port);
}
catch (Exception ex) when (
    ex is SocketException ||
    ex is IOException)
{
    Console.WriteLine("Не удалось подключиться к серверу.");
    Console.WriteLine("Проверьте адрес, порт и состояние сервера.");
    return;
}

var stream = client.GetStream();

using var reader = new StreamReader(stream);
using var writer = new StreamWriter(stream)
{
    AutoFlush = true
};

// Ввод ника и проверка его уникальности.
string nick;

while (true)
{
    Console.Write("Введите ник (до 20 символов): ");
    nick = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nick) || nick.Trim().Length > 20)
    {
        Console.WriteLine("Ник не должен быть пустым или длиннее 20 символов.");
        continue;
    }

    nick = nick.Trim();

    await writer.WriteLineAsync(nick);

    string? response = await reader.ReadLineAsync();

    if (response == "NICK_OK")
        break;

    if (response == "NICK_TAKEN")
    {
        Console.WriteLine("Этот ник уже занят. Придумайте другой.");
    }
    else if (response == "NICK_INVALID")
    {
        Console.WriteLine("Некорректный ник. Попробуйте ещё раз.");
    }
    else
    {
        Console.WriteLine("Сервер разорвал соединение.");
        return;
    }
}

Console.WriteLine($"Добро пожаловать, {nick}!");
Console.WriteLine();
Console.WriteLine("Команды чата:");
Console.WriteLine("/list — список пользователей.");
Console.WriteLine("/w ник сообщение — личное сообщение.");
Console.WriteLine("/exit — выход.");
Console.WriteLine();

// Отдельная задача принимает сообщения от сервера.
using var cancellation = new CancellationTokenSource();

Task receiveTask = Task.Run(async () =>
{
    try
    {
        string? line;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine("Соединение с сервером закрыто.");
    }
    catch (Exception ex) when (
        ex is IOException ||
        ex is SocketException ||
        ex is ObjectDisposedException)
    {
        Console.WriteLine("Соединение с сервером потеряно.");
    }
    finally
    {
        cancellation.Cancel();
    }
});

// Отправка сообщений на сервер.
try
{
    while (!cancellation.IsCancellationRequested)
    {
        string? message;

        try
        {
            message = await Console.In.ReadLineAsync(
                cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            break;
        }

        if (message == null)
            break;

        await writer.WriteLineAsync(message);

        if (message.Equals("/exit", StringComparison.OrdinalIgnoreCase))
            break;
    }
}
catch (Exception ex) when (
    ex is IOException ||
    ex is SocketException ||
    ex is ObjectDisposedException)
{
    Console.WriteLine("Не удалось отправить сообщение.");
}

cancellation.Cancel();
client.Close();

try
{
    await receiveTask;
}
catch (OperationCanceledException)
{
    // Завершение при отключении.
}
