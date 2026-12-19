
using System.Net;
using System.Net.Sockets;

const int DefaultPort = 5555;

int port = DefaultPort;

if (args.Length > 0 &&
    (!int.TryParse(args[0], out port) || port < 1 || port > 65535))
{
    Console.WriteLine("Укажите корректный порт от 1 до 65535.");
    return;
}

string logPath = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "chat.log"));

var clients = new Dictionary<string, ClientSession>(
    StringComparer.OrdinalIgnoreCase);

var history = new List<string>();

var clientsLock = new object();
var historyLock = new object();
var logLock = new object();

void Log(string message)
{
    lock (logLock)
    {
        File.AppendAllText(
            logPath,
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}",
            new System.Text.UTF8Encoding(false));
    }
}

async Task<bool> SendAsync(ClientSession session, string message)
{
    await session.SendLock.WaitAsync();

    try
    {
        await session.Writer.WriteLineAsync(message);
        return true;
    }
    catch (Exception ex) when (
        ex is IOException ||
        ex is SocketException ||
        ex is ObjectDisposedException)
    {
        return false;
    }
    finally
    {
        session.SendLock.Release();
    }
}

async Task BroadcastAsync(string message)
{
    List<ClientSession> snapshot;

    lock (clientsLock)
    {
        snapshot = clients.Values.ToList();
    }

    foreach (var session in snapshot)
    {
        await SendAsync(session, message);
    }
}

async Task HandleClientAsync(TcpClient client)
{
    ClientSession? session = null;
    string? nick = null;
    bool registered = false;

    try
    {
        var stream = client.GetStream();
        var reader = new StreamReader(stream);
        var writer = new StreamWriter(stream) { AutoFlush = true };

        session = new ClientSession(client, reader, writer);

        // Регистрация пользователя и проверка ника.
        while (true)
        {
            nick = await reader.ReadLineAsync();

            if (nick == null)
                return;

            nick = nick.Trim();

            if (string.IsNullOrWhiteSpace(nick) || nick.Length > 20)
            {
                await SendAsync(session, "NICK_INVALID");
                continue;
            }

            lock (clientsLock)
            {
                if (!clients.ContainsKey(nick))
                {
                    clients.Add(nick, session);
                    registered = true;
                }
            }

            if (registered)
                break;

            await SendAsync(session, "NICK_TAKEN");
        }

        session.Nick = nick;

        Console.WriteLine($"{nick} подключился.");
        Log($"{nick} подключился.");

        // Сохраняем последние 10 общих сообщений.
        List<string> previousMessages;

        lock (historyLock)
        {
            previousMessages = history.ToList();
        }

        await SendAsync(session, "NICK_OK");

        await SendAsync(session, "=== Последние сообщения чата ===");

        if (previousMessages.Count == 0)
        {
            await SendAsync(session, "История пока пуста.");
        }
        else
        {
            foreach (string oldMessage in previousMessages)
            {
                await SendAsync(session, oldMessage);
            }
        }

        await BroadcastAsync($"*** {nick} вошёл в чат ***");

        string? message;

        while ((message = await reader.ReadLineAsync()) != null)
        {
            if (message == "/exit")
                break;

            // Список пользователей.
            if (message == "/list")
            {
                string users;

                lock (clientsLock)
                {
                    users = string.Join(", ", clients.Keys);
                }

                await SendAsync(
                    session,
                    $"Пользователи онлайн: {users}");

                continue;
            }

            // Личные сообщения.
            if (message.StartsWith("/w ", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = message.Split(
                    ' ',
                    3,
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 3)
                {
                    await SendAsync(
                        session,
                        "Формат: /w ник сообщение");

                    continue;
                }

                string targetNick = parts[1];
                string privateMessage = parts[2];

                ClientSession? target;

                lock (clientsLock)
                {
                    clients.TryGetValue(targetNick, out target);
                }

                if (target == null)
                {
                    await SendAsync(
                        session,
                        $"Пользователь {targetNick} не найден.");

                    continue;
                }

                bool delivered = await SendAsync(
                    target,
                    $"[ЛС от {nick}]: {privateMessage}");

                if (delivered)
                {
                    await SendAsync(
                        session,
                        $"[ЛС для {targetNick}]: {privateMessage}");

                    Log($"[ЛС] {nick} -> {targetNick}: {privateMessage}");
                }
                else
                {
                    await SendAsync(
                        session,
                        "Не удалось доставить сообщение: пользователь отключился.");
                }

                continue;
            }

            // Обычное сообщение всем пользователям.
            string publicMessage = $"{nick}: {message}";

            Console.WriteLine(publicMessage);
            Log(publicMessage);

            lock (historyLock)
            {
                history.Add(publicMessage);

                if (history.Count > 10)
                    history.RemoveAt(0);
            }

            await BroadcastAsync(publicMessage);
        }
    }
    catch (Exception ex) when (
        ex is IOException ||
        ex is SocketException ||
        ex is ObjectDisposedException)
    {
        Console.WriteLine(
            $"{nick ?? "Неизвестный пользователь"}: соединение потеряно.");
    }
    finally
    {
        if (registered && session != null && nick != null)
        {
            lock (clientsLock)
            {
                if (clients.TryGetValue(nick, out var current) &&
                    ReferenceEquals(current, session))
                {
                    clients.Remove(nick);
                }
                else
                {
                    registered = false;
                }
            }

            if (registered)
            {
                Console.WriteLine($"{nick} отключился.");
                Log($"{nick} отключился.");

                await BroadcastAsync(
                    $"*** {nick} покинул чат ***");
            }
        }

        client.Close();
    }
}

var listener = new TcpListener(IPAddress.Any, port);

try
{
    listener.Start();

    Console.WriteLine($"Сервер запущен на порту {port}.");
    Console.WriteLine($"Файл журнала: {logPath}");
    Console.WriteLine("Ожидание подключений...");

    while (true)
    {
        TcpClient client = await listener.AcceptTcpClientAsync();
        _ = HandleClientAsync(client);
    }
}
catch (SocketException ex)
{
    Console.WriteLine($"Ошибка сервера: {ex.Message}");
}
finally
{
    listener.Stop();
}

sealed class ClientSession
{
    public TcpClient Client { get; }
    public StreamReader Reader { get; }
    public StreamWriter Writer { get; }
    public SemaphoreSlim SendLock { get; } = new(1, 1);

    public string Nick { get; set; } = "";

    public ClientSession(
        TcpClient client,
        StreamReader reader,
        StreamWriter writer)
    {
        Client = client;
        Reader = reader;
        Writer = writer;
    }
}
